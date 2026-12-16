using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Entities;
using System.ComponentModel.DataAnnotations;

namespace AbokiFx_bdc.Application.Contracts
{
    public class AllocateUsdLiquidityDto
    {
        [Required]
        public string BdcCompanyId { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal AmountUsd { get; set; }

        [Required]
        public string IdempotencyKey { get; set; } = string.Empty;

        public string? Notes { get; set; }
    }

    public class FundMasterFloatDto
    {
        [Range(0.01, double.MaxValue, ErrorMessage = "Amount must be greater than zero.")]
        public decimal AmountUsd { get; set; }

        [Required]
        public string IdempotencyKey { get; set; } = string.Empty;

        public string? Notes { get; set; }
    }

    public class BdcBalancesDto
    {
        public string BdcCompanyId { get; set; } = string.Empty;
        public string? NgnAccountNumber { get; set; }
        public decimal NgnProviderReportedBalance { get; set; }
        public decimal NgnLedgerBalance { get; set; }
        public decimal UsdAllocatedBalance { get; set; }
        public decimal UsdAvailableBalance { get; set; }
        public decimal UsdUtilisedBalance { get; set; }
    }

    public interface IFinancialAccountService
    {
        Task<ResponseDto<Wallet>> ProvisionOrGetNgnCollectionAccountAsync(string userId);
        Task<ResponseDto<Wallet>> GetOwnNgnCollectionAccountAsync(string userId);
        Task<ResponseDto<BdcUsdAllocation>> GetOwnUsdAllocationAsync(string userId);
        Task<ResponseDto<BdcBalancesDto>> GetOwnBalancesAsync(string userId);
        Task<ResponseDto<List<LedgerJournal>>> GetOwnFinancialActivityAsync(string userId, int page = 1, int pageSize = 20);

        // Admin operations
        Task<ResponseDto<MasterUsdFloat>> GetMasterUsdFloatAsync();
        Task<ResponseDto<MasterUsdFloat>> FundMasterUsdFloatAsync(string adminUserId, FundMasterFloatDto dto);
        Task<ResponseDto<List<BdcUsdAllocation>>> GetAllAllocationsAsync();
        Task<ResponseDto<BdcUsdAllocation>> AllocateUsdLiquidityAsync(string adminUserId, AllocateUsdLiquidityDto dto);
        Task<ResponseDto<List<BdcUsdAllocationHistory>>> GetAllocationHistoryAsync(string? bdcCompanyId = null);
    }
}
