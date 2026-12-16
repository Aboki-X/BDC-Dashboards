using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace AbokiFx_bdc.Application.Services
{
    public class FinancialAccountService : IFinancialAccountService
    {
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AbokiFxUser> _userManager;
        private readonly IAnchorApiService _anchorApiService;
        private readonly ILedgerService _ledgerService;
        private readonly IAuditService _auditService;

        public FinancialAccountService(
            IUnitOfWork unitOfWork,
            UserManager<AbokiFxUser> userManager,
            IAnchorApiService anchorApiService,
            ILedgerService ledgerService,
            IAuditService auditService)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _anchorApiService = anchorApiService;
            _ledgerService = ledgerService;
            _auditService = auditService;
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

        public async Task<ResponseDto<Wallet>> ProvisionOrGetNgnCollectionAccountAsync(string userId)
        {
            var (company, error) = await GetTenantCompanyAsync<Wallet>(userId);
            if (error != null) return error;

            if (company!.ApprovalStatus != ApprovalStatus.Approved || company.OperationalStatus != OperationalStatus.Active)
                return ResponseDto<Wallet>.Fail("Only approved and active BDCs can provision an NGN collection account.", 403);

            var existing = (await _unitOfWork.Wallets.GetAllAsync())
                .FirstOrDefault(w => w.BdcCompanyId == company.Id && w.Currency == "NGN");
            if (existing != null)
                return ResponseDto<Wallet>.Success(existing, "NGN collection account retrieved.");

            var anchorRes = await _anchorApiService.ProvisionNgnCollectionAccountAsync(
                company.Id, company.CompanyName, company.OfficialEmail);
            if (!anchorRes.IsSuccess || anchorRes.Data == null)
                return ResponseDto<Wallet>.Fail(anchorRes.Message ?? "Provider failed to provision account.", anchorRes.Code);

            var wallet = new Wallet
            {
                BdcCompanyId = company.Id,
                WalletNumber = anchorRes.Data.AccountNumber,
                AccountNumber = anchorRes.Data.AccountNumber,
                AccountName = anchorRes.Data.AccountName,
                BankName = anchorRes.Data.BankName,
                WalletReference = anchorRes.Data.ProviderReference,
                Provider = anchorRes.Data.IsSandbox ? "Anchor-Sandbox" : "Anchor",
                Currency = "NGN",
                WalletType = WalletType.Both,
                Balance = 0m,
                ProviderReportedBalance = anchorRes.Data.ReportedBalance,
                Status = Status.Active
            };

            await _unitOfWork.Wallets.AddAsync(wallet);
            await _unitOfWork.CommitAsync();

            await _auditService.LogAsync("NgnCollectionAccountProvisioned",
                $"NGN collection account {wallet.AccountNumber} provisioned.", userId, company.Id, nameof(Wallet), wallet.Id);

            return ResponseDto<Wallet>.Success(wallet, "NGN collection account provisioned.", 201);
        }

        public async Task<ResponseDto<Wallet>> GetOwnNgnCollectionAccountAsync(string userId)
        {
            var (company, error) = await GetTenantCompanyAsync<Wallet>(userId);
            if (error != null) return error;

            var wallet = (await _unitOfWork.Wallets.GetAllAsync())
                .FirstOrDefault(w => w.BdcCompanyId == company!.Id && w.Currency == "NGN");
            if (wallet == null)
                return ResponseDto<Wallet>.Fail("NGN collection account not provisioned.", 404);

            return ResponseDto<Wallet>.Success(wallet, "NGN collection account retrieved.");
        }

        public async Task<ResponseDto<BdcUsdAllocation>> GetOwnUsdAllocationAsync(string userId)
        {
            var (company, error) = await GetTenantCompanyAsync<BdcUsdAllocation>(userId);
            if (error != null) return error;

            var alloc = (await _unitOfWork.BdcUsdAllocations.GetAllAsync())
                .FirstOrDefault(a => a.BdcCompanyId == company!.Id);
            if (alloc == null)
            {
                alloc = new BdcUsdAllocation { BdcCompanyId = company!.Id };
            }

            return ResponseDto<BdcUsdAllocation>.Success(alloc, "USD allocation retrieved.");
        }

        public async Task<ResponseDto<BdcBalancesDto>> GetOwnBalancesAsync(string userId)
        {
            var (company, error) = await GetTenantCompanyAsync<BdcBalancesDto>(userId);
            if (error != null) return error;

            var wallet = (await _unitOfWork.Wallets.GetAllAsync())
                .FirstOrDefault(w => w.BdcCompanyId == company!.Id && w.Currency == "NGN");
            var alloc = (await _unitOfWork.BdcUsdAllocations.GetAllAsync())
                .FirstOrDefault(a => a.BdcCompanyId == company!.Id);
            var ngnLedger = (await _unitOfWork.LedgerAccounts.GetAllAsync())
                .Where(a => a.BdcCompanyId == company!.Id && a.Currency == "NGN")
                .Sum(a => a.Balance);

            return ResponseDto<BdcBalancesDto>.Success(new BdcBalancesDto
            {
                BdcCompanyId = company!.Id,
                NgnAccountNumber = wallet?.AccountNumber,
                NgnProviderReportedBalance = wallet?.ProviderReportedBalance ?? 0m,
                NgnLedgerBalance = ngnLedger,
                UsdAllocatedBalance = alloc?.AllocatedUsd ?? 0m,
                UsdAvailableBalance = alloc?.AvailableUsd ?? 0m,
                UsdUtilisedBalance = alloc?.UtilisedUsd ?? 0m
            }, "Balances retrieved.");
        }

        public async Task<ResponseDto<List<LedgerJournal>>> GetOwnFinancialActivityAsync(string userId, int page = 1, int pageSize = 20)
        {
            var (company, error) = await GetTenantCompanyAsync<List<LedgerJournal>>(userId);
            if (error != null) return error;

            return await _ledgerService.GetJournalsAsync(company!.Id, page, pageSize);
        }

        public async Task<ResponseDto<MasterUsdFloat>> GetMasterUsdFloatAsync()
        {
            var master = (await _unitOfWork.MasterUsdFloats.GetAllAsync()).FirstOrDefault();
            if (master == null)
            {
                master = new MasterUsdFloat();
                await _unitOfWork.MasterUsdFloats.AddAsync(master);
                await _unitOfWork.CommitAsync();
            }
            return ResponseDto<MasterUsdFloat>.Success(master, "Master USD float retrieved.");
        }

        public async Task<ResponseDto<MasterUsdFloat>> FundMasterUsdFloatAsync(string adminUserId, FundMasterFloatDto dto)
        {
            var master = (await _unitOfWork.MasterUsdFloats.GetAllAsync()).FirstOrDefault();
            if (master == null)
            {
                master = new MasterUsdFloat();
                await _unitOfWork.MasterUsdFloats.AddAsync(master);
            }

            var masterAsset = await _ledgerService.GetOrCreateAccountAsync("PLATFORM-USD-FLOAT-ASSET", "Master USD Float Asset", LedgerAccountType.Asset, "USD");
            var masterEquity = await _ledgerService.GetOrCreateAccountAsync("PLATFORM-USD-FLOAT-SOURCE", "Master USD Float Source", LedgerAccountType.Liability, "USD");

            var journalRes = await _ledgerService.PostJournalAsync(new PostJournalRequest
            {
                Reference = $"MFLT-{Guid.NewGuid():N}"[..16],
                IdempotencyKey = dto.IdempotencyKey,
                Description = $"Master USD float funded: {dto.Notes}",
                Currency = "USD",
                PostedByUserId = adminUserId,
                Lines = new List<LedgerPostingLine>
                {
                    new() { LedgerAccountId = masterAsset.Id, EntryType = LedgerEntryType.Debit, Amount = dto.AmountUsd },
                    new() { LedgerAccountId = masterEquity.Id, EntryType = LedgerEntryType.Credit, Amount = dto.AmountUsd }
                }
            });

            if (!journalRes.IsSuccess)
                return ResponseDto<MasterUsdFloat>.Fail(journalRes.Message, journalRes.Code);

            if (journalRes.Code == 201)
            {
                master.TotalFloatUsd += dto.AmountUsd;
                master.AvailableFloatUsd += dto.AmountUsd;
                master.Version++;
                master.UpdatedAt = DateTime.UtcNow;
                _unitOfWork.MasterUsdFloats.Update(master);
                await _unitOfWork.CommitAsync();

                await _auditService.LogAsync("MasterUsdFloatFunded",
                    $"Master USD float funded with {dto.AmountUsd} USD.", adminUserId, null, nameof(MasterUsdFloat), master.Id);
            }

            return ResponseDto<MasterUsdFloat>.Success(master, "Master USD float funded.");
        }

        public async Task<ResponseDto<List<BdcUsdAllocation>>> GetAllAllocationsAsync()
        {
            var list = (await _unitOfWork.BdcUsdAllocations.GetAllAsync()).ToList();
            return ResponseDto<List<BdcUsdAllocation>>.Success(list, "BDC allocations retrieved.");
        }

        public async Task<ResponseDto<BdcUsdAllocation>> AllocateUsdLiquidityAsync(string adminUserId, AllocateUsdLiquidityDto dto)
        {
            var existingHist = (await _unitOfWork.BdcUsdAllocationHistories.GetAllAsync())
                .FirstOrDefault(h => h.IdempotencyKey == dto.IdempotencyKey);
            if (existingHist != null)
            {
                var existingAlloc = (await _unitOfWork.BdcUsdAllocations.GetAllAsync())
                    .First(a => a.BdcCompanyId == dto.BdcCompanyId);
                return ResponseDto<BdcUsdAllocation>.Success(existingAlloc, "Idempotent allocation already processed.");
            }

            var company = await _unitOfWork.BdcCompanies.GetByIdAsync(dto.BdcCompanyId);
            if (company == null)
                return ResponseDto<BdcUsdAllocation>.Fail("BDC company not found.", 404);

            var master = (await _unitOfWork.MasterUsdFloats.GetAllAsync()).FirstOrDefault();
            if (master == null || master.AvailableFloatUsd < dto.AmountUsd)
                return ResponseDto<BdcUsdAllocation>.Fail("Insufficient available master USD float.", 400);

            var masterAsset = await _ledgerService.GetOrCreateAccountAsync("PLATFORM-USD-FLOAT-ASSET", "Master USD Float Asset", LedgerAccountType.Asset, "USD");
            var bdcUsdLiability = await _ledgerService.GetOrCreateAccountAsync($"BDC-{company.Id}-USD-ALLOC", $"{company.CompanyName} USD Allocation", LedgerAccountType.Liability, "USD", company.Id);

            var journalRes = await _ledgerService.PostJournalAsync(new PostJournalRequest
            {
                BdcCompanyId = company.Id,
                Reference = $"ALLOC-{Guid.NewGuid():N}"[..16],
                IdempotencyKey = $"JRN-{dto.IdempotencyKey}",
                Description = $"USD liquidity allocation of {dto.AmountUsd} USD to {company.CompanyName}",
                Currency = "USD",
                PostedByUserId = adminUserId,
                Lines = new List<LedgerPostingLine>
                {
                    new() { LedgerAccountId = bdcUsdLiability.Id, EntryType = LedgerEntryType.Debit, Amount = dto.AmountUsd },
                    new() { LedgerAccountId = masterAsset.Id, EntryType = LedgerEntryType.Credit, Amount = dto.AmountUsd }
                }
            });

            if (!journalRes.IsSuccess)
                return ResponseDto<BdcUsdAllocation>.Fail(journalRes.Message, journalRes.Code);

            master.AllocatedFloatUsd += dto.AmountUsd;
            master.AvailableFloatUsd -= dto.AmountUsd;
            master.Version++;
            master.UpdatedAt = DateTime.UtcNow;
            _unitOfWork.MasterUsdFloats.Update(master);

            var alloc = (await _unitOfWork.BdcUsdAllocations.GetAllAsync())
                .FirstOrDefault(a => a.BdcCompanyId == company.Id);
            if (alloc == null)
            {
                alloc = new BdcUsdAllocation
                {
                    BdcCompanyId = company.Id,
                    AllocatedUsd = dto.AmountUsd,
                    AvailableUsd = dto.AmountUsd
                };
                await _unitOfWork.BdcUsdAllocations.AddAsync(alloc);
            }
            else
            {
                alloc.AllocatedUsd += dto.AmountUsd;
                alloc.AvailableUsd += dto.AmountUsd;
                alloc.Version++;
                alloc.UpdatedAt = DateTime.UtcNow;
                _unitOfWork.BdcUsdAllocations.Update(alloc);
            }

            await _unitOfWork.BdcUsdAllocationHistories.AddAsync(new BdcUsdAllocationHistory
            {
                BdcCompanyId = company.Id,
                AdminUserId = adminUserId,
                AmountUsd = dto.AmountUsd,
                Reference = journalRes.Data!.Reference,
                IdempotencyKey = dto.IdempotencyKey,
                Action = "Allocate",
                Notes = dto.Notes
            });

            await _unitOfWork.CommitAsync();

            await _auditService.LogAsync("BdcUsdLiquidityAllocated",
                $"Allocated {dto.AmountUsd} USD to {company.CompanyName}.", adminUserId, company.Id, nameof(BdcUsdAllocation), alloc.Id);

            return ResponseDto<BdcUsdAllocation>.Success(alloc, "USD liquidity allocated successfully.", 201);
        }

        public async Task<ResponseDto<List<BdcUsdAllocationHistory>>> GetAllocationHistoryAsync(string? bdcCompanyId = null)
        {
            var query = (await _unitOfWork.BdcUsdAllocationHistories.GetAllAsync()).AsEnumerable();
            if (!string.IsNullOrEmpty(bdcCompanyId))
                query = query.Where(h => h.BdcCompanyId == bdcCompanyId);

            return ResponseDto<List<BdcUsdAllocationHistory>>.Success(
                query.OrderByDescending(h => h.CreatedAt).ToList(), "Allocation history retrieved.");
        }
    }
}
