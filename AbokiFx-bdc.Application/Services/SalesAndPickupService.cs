using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;
using Microsoft.AspNetCore.Identity;
using System.Security.Cryptography;
using System.Text;

namespace AbokiFx_bdc.Application.Services
{
    public class SalesAndPickupService : ISalesAndPickupService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AbokiFxUser> _userManager;
        private readonly ILedgerService _ledgerService;
        private readonly IAuditService _auditService;

        public SalesAndPickupService(
            IUnitOfWork unitOfWork,
            UserManager<AbokiFxUser> userManager,
            ILedgerService ledgerService,
            IAuditService auditService)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _ledgerService = ledgerService;
            _auditService = auditService;
        }

        private static string GenerateSecureCode()
        {
            return Convert.ToHexString(RandomNumberGenerator.GetBytes(6));
        }

        private static string HashCode(string code)
        {
            return Convert.ToBase64String(SHA256.HashData(Encoding.UTF8.GetBytes(code.Trim().ToUpperInvariant())));
        }

        private async Task<(BdcCompany? company, ResponseDto<T>? error)> GetTenantCompanyAsync<T>(string userId)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || string.IsNullOrEmpty(user.BdcCompanyId))
                return (null, ResponseDto<T>.Fail("User is not associated with a BDC company.", 400));

            var company = await _unitOfWork.BdcCompanies.GetByIdAsync(user.BdcCompanyId);
            if (company == null)
                return (null, ResponseDto<T>.Fail("BDC company not found.", 404));

            return (company, null);
        }

        public async Task<ResponseDto<List<TransactionDto>>> GetOwnTransactionsAsync(string userId, TransactionQueryFilter filter)
        {
            var (company, error) = await GetTenantCompanyAsync<List<TransactionDto>>(userId);
            if (error != null) return error;

            return await GetGlobalTransactionsAsync(company!.Id, filter);
        }

        public async Task<ResponseDto<TransactionDto>> GetOwnTransactionByIdAsync(string userId, string transactionId)
        {
            var (company, error) = await GetTenantCompanyAsync<TransactionDto>(userId);
            if (error != null) return error;

            var tx = await _unitOfWork.Transactions.GetByIdAsync(transactionId);
            if (tx == null || tx.BdcCompanyId != company!.Id)
                return ResponseDto<TransactionDto>.Fail("Transaction not found.", 404);

            return ResponseDto<TransactionDto>.Success(MapTx(tx), "Transaction retrieved.");
        }

        public async Task<ResponseDto<CashPickupCreatedDto>> CreatePickupRequestAsync(string userId, CreateCashPickupDto dto)
        {
            var (company, error) = await GetTenantCompanyAsync<CashPickupCreatedDto>(userId);
            if (error != null) return error;

            if (company!.ApprovalStatus != ApprovalStatus.Approved || company.OperationalStatus != OperationalStatus.Active)
                return ResponseDto<CashPickupCreatedDto>.Fail("Only approved and active BDCs can create cash pick-up requests.", 403);

            var plainCode = GenerateSecureCode();
            var pickup = new CashPickupRequest
            {
                BdcCompanyId = company.Id,
                TransactionReference = dto.TransactionReference.Trim(),
                Amount = dto.Amount,
                Currency = dto.Currency.ToUpperInvariant(),
                CodeHash = HashCode(plainCode),
                ExpiresAt = DateTime.UtcNow.AddMinutes(Math.Clamp(dto.ExpiryMinutes, 5, 1440)),
                Status = CashPickupStatus.Pending
            };

            await _unitOfWork.CashPickupRequests.AddAsync(pickup);
            await _unitOfWork.CommitAsync();

            await _auditService.LogAsync("CashPickupRequestCreated",
                $"Cash pick-up request created for {pickup.Amount} {pickup.Currency} (Ref: {pickup.TransactionReference}).",
                userId, company.Id, nameof(CashPickupRequest), pickup.Id);

            return ResponseDto<CashPickupCreatedDto>.Success(new CashPickupCreatedDto
            {
                Id = pickup.Id,
                BdcCompanyId = pickup.BdcCompanyId,
                TransactionReference = pickup.TransactionReference,
                Amount = pickup.Amount,
                Currency = pickup.Currency,
                PickupCode = plainCode,
                ExpiresAt = pickup.ExpiresAt,
                Status = pickup.Status
            }, "Cash pick-up request created.", 201);
        }

        public async Task<ResponseDto<List<CashPickupDto>>> GetOwnPickupsAsync(string userId)
        {
            var (company, error) = await GetTenantCompanyAsync<List<CashPickupDto>>(userId);
            if (error != null) return error;

            return await GetGlobalPickupsAsync(company!.Id);
        }

        public async Task<ResponseDto<CashPickupDto>> ValidateAndReleaseAsync(string userId, string pickupId, ValidateAndReleasePickupDto dto)
        {
            var (company, error) = await GetTenantCompanyAsync<CashPickupDto>(userId);
            if (error != null) return error;

            var pickup = await _unitOfWork.CashPickupRequests.GetByIdAsync(pickupId);
            if (pickup == null || pickup.BdcCompanyId != company!.Id)
                return ResponseDto<CashPickupDto>.Fail("Cash pick-up request not found.", 404);

            if (pickup.Status == CashPickupStatus.Released && pickup.ReleaseIdempotencyKey == dto.IdempotencyKey)
                return ResponseDto<CashPickupDto>.Success(MapPickup(pickup), "Idempotent release already completed.");

            if (pickup.IsConsumed || pickup.Status != CashPickupStatus.Pending)
            {
                await RecordValidationAsync(pickup.Id, company.Id, userId, false, "AlreadyConsumedOrIneligible");
                return ResponseDto<CashPickupDto>.Fail("Pick-up request has already been consumed or is not eligible.", 400);
            }

            if (pickup.ExpiresAt <= DateTime.UtcNow)
            {
                pickup.Status = CashPickupStatus.Expired;
                _unitOfWork.CashPickupRequests.Update(pickup);
                await RecordValidationAsync(pickup.Id, company.Id, userId, false, "Expired");
                await _unitOfWork.CommitAsync();
                return ResponseDto<CashPickupDto>.Fail("Pick-up code has expired.", 400);
            }

            if (HashCode(dto.PickupCode) != pickup.CodeHash)
            {
                await RecordValidationAsync(pickup.Id, company.Id, userId, false, "InvalidCode");
                await _unitOfWork.CommitAsync();
                return ResponseDto<CashPickupDto>.Fail("Invalid pick-up code.", 400);
            }

            var bdcCashAcc = await _ledgerService.GetOrCreateAccountAsync(
                $"BDC-{company.Id}-CASH-{pickup.Currency}", $"{company.CompanyName} Cash {pickup.Currency}",
                LedgerAccountType.Asset, pickup.Currency, company.Id);
            var bdcReleaseAcc = await _ledgerService.GetOrCreateAccountAsync(
                $"BDC-{company.Id}-RELEASE-{pickup.Currency}", $"{company.CompanyName} Release {pickup.Currency}",
                LedgerAccountType.Liability, pickup.Currency, company.Id);

            var journalRes = await _ledgerService.PostJournalAsync(new PostJournalRequest
            {
                BdcCompanyId = company.Id,
                Reference = $"PKP-{pickup.TransactionReference}",
                IdempotencyKey = $"JRN-{dto.IdempotencyKey}",
                Description = $"Cash pick-up release for {pickup.TransactionReference}",
                Currency = pickup.Currency,
                PostedByUserId = userId,
                Lines = new List<LedgerPostingLine>
                {
                    new() { LedgerAccountId = bdcReleaseAcc.Id, EntryType = LedgerEntryType.Debit, Amount = pickup.Amount },
                    new() { LedgerAccountId = bdcCashAcc.Id, EntryType = LedgerEntryType.Credit, Amount = pickup.Amount }
                }
            });

            if (!journalRes.IsSuccess)
            {
                pickup.Status = CashPickupStatus.Failed;
                pickup.FailureReason = journalRes.Message;
                _unitOfWork.CashPickupRequests.Update(pickup);
                await RecordValidationAsync(pickup.Id, company.Id, userId, false, "LedgerPostingFailed");
                await _unitOfWork.CommitAsync();
                return ResponseDto<CashPickupDto>.Fail(journalRes.Message, journalRes.Code);
            }

            pickup.IsConsumed = true;
            pickup.ConsumedAt = DateTime.UtcNow;
            pickup.Status = CashPickupStatus.Released;
            pickup.ReleaseReference = $"REL-{Guid.NewGuid():N}"[..16];
            pickup.ReleaseIdempotencyKey = dto.IdempotencyKey;
            pickup.LedgerJournalId = journalRes.Data!.Id;
            pickup.Version++;
            pickup.UpdatedAt = DateTime.UtcNow;

            _unitOfWork.CashPickupRequests.Update(pickup);
            await RecordValidationAsync(pickup.Id, company.Id, userId, true, "ValidatedAndReleased");
            await _unitOfWork.CommitAsync();

            await _auditService.LogAsync("CashPickupReleased",
                $"Cash pick-up {pickup.Id} validated and released (ReleaseRef: {pickup.ReleaseReference}).",
                userId, company.Id, nameof(CashPickupRequest), pickup.Id);

            return ResponseDto<CashPickupDto>.Success(MapPickup(pickup), "Cash pick-up validated and released.");
        }

        public async Task<ResponseDto<List<TransactionDto>>> GetGlobalTransactionsAsync(string? bdcCompanyId, TransactionQueryFilter filter)
        {
            var page = filter.Page < 1 ? 1 : filter.Page;
            var pageSize = filter.PageSize is < 1 or > 100 ? 20 : filter.PageSize;

            var query = (await _unitOfWork.Transactions.GetAllAsync()).AsEnumerable();
            if (!string.IsNullOrEmpty(bdcCompanyId))
                query = query.Where(t => t.BdcCompanyId == bdcCompanyId);
            if (!string.IsNullOrWhiteSpace(filter.Reference))
                query = query.Where(t => t.Reference.Contains(filter.Reference, StringComparison.OrdinalIgnoreCase));
            if (filter.Status.HasValue)
                query = query.Where(t => t.Status == filter.Status.Value);
            if (filter.Type.HasValue)
                query = query.Where(t => t.Type == filter.Type.Value);
            if (filter.FromDate.HasValue)
                query = query.Where(t => t.CreatedAt >= filter.FromDate.Value);
            if (filter.ToDate.HasValue)
                query = query.Where(t => t.CreatedAt <= filter.ToDate.Value);

            var list = query.OrderByDescending(t => t.CreatedAt)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(MapTx)
                .ToList();

            return ResponseDto<List<TransactionDto>>.Success(list, "Transactions retrieved.");
        }

        public async Task<ResponseDto<List<CashPickupDto>>> GetGlobalPickupsAsync(string? bdcCompanyId = null, CashPickupStatus? status = null)
        {
            var query = (await _unitOfWork.CashPickupRequests.GetAllAsync()).AsEnumerable();
            if (!string.IsNullOrEmpty(bdcCompanyId))
                query = query.Where(p => p.BdcCompanyId == bdcCompanyId);
            if (status.HasValue)
                query = query.Where(p => p.Status == status.Value);

            return ResponseDto<List<CashPickupDto>>.Success(
                query.OrderByDescending(p => p.CreatedAt).Select(MapPickup).ToList(),
                "Cash pick-up requests retrieved.");
        }

        private async Task RecordValidationAsync(string pickupId, string companyId, string userId, bool success, string outcome)
        {
            await _unitOfWork.CashPickupValidationLogs.AddAsync(new CashPickupValidationLog
            {
                CashPickupRequestId = pickupId,
                BdcCompanyId = companyId,
                ActorUserId = userId,
                IsSuccess = success,
                Outcome = outcome
            });
        }

        private static TransactionDto MapTx(Transaction t) => new()
        {
            Id = t.Id,
            Reference = t.Reference,
            BdcCompanyId = t.BdcCompanyId,
            Type = t.Type,
            Amount = t.Amount,
            UsdAmount = t.UsdAmount,
            AppliedFxRate = t.AppliedFxRate,
            Currency = t.Currency,
            Status = t.Status,
            OperationalReference = t.OperationalReference,
            Narration = t.Narration,
            CreatedAt = t.CreatedAt
        };

        private static CashPickupDto MapPickup(CashPickupRequest p) => new()
        {
            Id = p.Id,
            BdcCompanyId = p.BdcCompanyId,
            TransactionReference = p.TransactionReference,
            Amount = p.Amount,
            Currency = p.Currency,
            ExpiresAt = p.ExpiresAt,
            IsConsumed = p.IsConsumed,
            Status = p.Status,
            ReleaseReference = p.ReleaseReference,
            LedgerJournalId = p.LedgerJournalId,
            CreatedAt = p.CreatedAt
        };
    }
}
