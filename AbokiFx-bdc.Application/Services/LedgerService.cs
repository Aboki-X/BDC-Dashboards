using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Application.Services
{
    public class LedgerService : ILedgerService
    {
        private readonly IUnitOfWork _unitOfWork;

        public LedgerService(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        public async Task<LedgerAccount> GetOrCreateAccountAsync(
            string accountCode, string accountName, LedgerAccountType type, string currency, string? bdcCompanyId = null)
        {
            var existing = (await _unitOfWork.LedgerAccounts.GetAllAsync())
                .FirstOrDefault(a => a.AccountCode == accountCode);
            if (existing != null) return existing;

            var account = new LedgerAccount
            {
                AccountCode = accountCode,
                AccountName = accountName,
                AccountType = type,
                Currency = currency.ToUpperInvariant(),
                BdcCompanyId = bdcCompanyId
            };
            await _unitOfWork.LedgerAccounts.AddAsync(account);
            await _unitOfWork.CommitAsync();
            return account;
        }

        public async Task<ResponseDto<LedgerJournal>> PostJournalAsync(PostJournalRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.IdempotencyKey))
                return ResponseDto<LedgerJournal>.Fail("IdempotencyKey is required.", 400);

            if (request.Lines == null || request.Lines.Count < 2)
                return ResponseDto<LedgerJournal>.Fail("A journal must contain at least two entries.", 400);

            if (request.Lines.Any(l => l.Amount <= 0))
                return ResponseDto<LedgerJournal>.Fail("All journal entry amounts must be greater than zero.", 400);

            var existing = (await _unitOfWork.LedgerJournals.GetAllAsync())
                .FirstOrDefault(j => j.IdempotencyKey == request.IdempotencyKey);
            if (existing != null)
                return ResponseDto<LedgerJournal>.Success(existing, "Idempotent journal already posted.");

            var totalDebits = request.Lines.Where(l => l.EntryType == LedgerEntryType.Debit).Sum(l => l.Amount);
            var totalCredits = request.Lines.Where(l => l.EntryType == LedgerEntryType.Credit).Sum(l => l.Amount);

            if (totalDebits != totalCredits)
                return ResponseDto<LedgerJournal>.Fail(
                    $"Unbalanced journal: total debits ({totalDebits}) must equal total credits ({totalCredits}).", 400);

            var currency = request.Currency.ToUpperInvariant();
            var journal = new LedgerJournal
            {
                BdcCompanyId = request.BdcCompanyId,
                Reference = string.IsNullOrWhiteSpace(request.Reference) ? $"JRN-{Guid.NewGuid():N}"[..16] : request.Reference,
                IdempotencyKey = request.IdempotencyKey,
                Description = request.Description,
                Currency = currency,
                Status = JournalStatus.Posted,
                PostedByUserId = request.PostedByUserId,
                PostedAt = DateTime.UtcNow
            };

            foreach (var line in request.Lines)
            {
                var account = await _unitOfWork.LedgerAccounts.GetByIdAsync(line.LedgerAccountId);
                if (account == null)
                    return ResponseDto<LedgerJournal>.Fail($"Ledger account '{line.LedgerAccountId}' not found.", 404);

                if (!string.Equals(account.Currency, currency, StringComparison.OrdinalIgnoreCase))
                    return ResponseDto<LedgerJournal>.Fail($"Currency mismatch on account '{account.AccountCode}'.", 400);

                var delta = line.EntryType == LedgerEntryType.Debit ? line.Amount : -line.Amount;
                account.Balance += delta;
                account.UpdatedAt = DateTime.UtcNow;
                _unitOfWork.LedgerAccounts.Update(account);

                journal.Entries.Add(new LedgerEntry
                {
                    JournalId = journal.Id,
                    LedgerAccountId = account.Id,
                    EntryType = line.EntryType,
                    Amount = line.Amount,
                    Currency = currency
                });
            }

            await _unitOfWork.LedgerJournals.AddAsync(journal);
            await _unitOfWork.CommitAsync();

            return ResponseDto<LedgerJournal>.Success(journal, "Journal posted successfully.", 201);
        }

        public async Task<ResponseDto<LedgerJournal>> ReverseJournalAsync(
            string journalId, string actorUserId, string reason, string idempotencyKey)
        {
            var original = await _unitOfWork.LedgerJournals.GetByIdAsync(journalId);
            if (original == null)
                return ResponseDto<LedgerJournal>.Fail("Journal not found.", 404);

            if (original.Status == JournalStatus.Reversed)
                return ResponseDto<LedgerJournal>.Fail("Journal is already reversed.", 400);

            var entries = (await _unitOfWork.LedgerEntries.GetAllAsync())
                .Where(e => e.JournalId == journalId).ToList();

            var reversalLines = entries.Select(e => new LedgerPostingLine
            {
                LedgerAccountId = e.LedgerAccountId,
                EntryType = e.EntryType == LedgerEntryType.Debit ? LedgerEntryType.Credit : LedgerEntryType.Debit,
                Amount = e.Amount
            }).ToList();

            var reversalRes = await PostJournalAsync(new PostJournalRequest
            {
                BdcCompanyId = original.BdcCompanyId,
                Reference = $"REV-{original.Reference}",
                IdempotencyKey = idempotencyKey,
                Description = $"Reversal of {original.Reference}: {reason}",
                Currency = original.Currency,
                PostedByUserId = actorUserId,
                Lines = reversalLines
            });

            if (!reversalRes.IsSuccess) return reversalRes;

            reversalRes.Data!.ReversalOfJournalId = original.Id;
            original.Status = JournalStatus.Reversed;
            _unitOfWork.LedgerJournals.Update(original);
            await _unitOfWork.CommitAsync();

            return reversalRes;
        }

        public async Task<ResponseDto<List<LedgerJournal>>> GetJournalsAsync(string? bdcCompanyId = null, int page = 1, int pageSize = 20)
        {
            if (page < 1) page = 1;
            if (pageSize < 1 || pageSize > 100) pageSize = 20;

            var query = (await _unitOfWork.LedgerJournals.GetAllAsync()).AsEnumerable();
            if (!string.IsNullOrEmpty(bdcCompanyId))
                query = query.Where(j => j.BdcCompanyId == bdcCompanyId);

            var list = query.OrderByDescending(j => j.PostedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .ToList();

            return ResponseDto<List<LedgerJournal>>.Success(list, "Journals retrieved successfully.");
        }
    }
}
