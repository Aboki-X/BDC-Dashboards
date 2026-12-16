using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace AbokiFx_bdc.Application.Contracts
{
    public class TransactionQueryFilter
    {
        public string? Reference { get; set; }
        public Status? Status { get; set; }
        public TransactionType? Type { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int Page { get; set; } = 1;
        public int PageSize { get; set; } = 20;
    }

    public class TransactionDto
    {
        public string Id { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty;
        public string? BdcCompanyId { get; set; }
        public TransactionType Type { get; set; }
        public decimal Amount { get; set; }
        public decimal? UsdAmount { get; set; }
        public decimal? AppliedFxRate { get; set; }
        public string Currency { get; set; } = string.Empty;
        public Status Status { get; set; }
        public string? OperationalReference { get; set; }
        public string? Narration { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateCashPickupDto
    {
        [Required]
        public string TransactionReference { get; set; } = string.Empty;

        [Range(0.01, double.MaxValue)]
        public decimal Amount { get; set; }

        public string Currency { get; set; } = "USD";
        public int ExpiryMinutes { get; set; } = 60;
    }

    public class CashPickupCreatedDto
    {
        public string Id { get; set; } = string.Empty;
        public string BdcCompanyId { get; set; } = string.Empty;
        public string TransactionReference { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string PickupCode { get; set; } = string.Empty; // Returned once at creation
        public DateTime ExpiresAt { get; set; }
        public CashPickupStatus Status { get; set; }
    }

    public class CashPickupDto
    {
        public string Id { get; set; } = string.Empty;
        public string BdcCompanyId { get; set; } = string.Empty;
        public string TransactionReference { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public bool IsConsumed { get; set; }
        public CashPickupStatus Status { get; set; }
        public string? ReleaseReference { get; set; }
        public string? LedgerJournalId { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class ValidateAndReleasePickupDto
    {
        [Required]
        public string PickupCode { get; set; } = string.Empty;

        [Required]
        public string IdempotencyKey { get; set; } = string.Empty;
    }

    public interface ISalesAndPickupService
    {
        // BDC Transactions
        Task<ResponseDto<List<TransactionDto>>> GetOwnTransactionsAsync(string userId, TransactionQueryFilter filter);
        Task<ResponseDto<TransactionDto>> GetOwnTransactionByIdAsync(string userId, string transactionId);

        // BDC Cash Pick-up
        Task<ResponseDto<CashPickupCreatedDto>> CreatePickupRequestAsync(string userId, CreateCashPickupDto dto);
        Task<ResponseDto<List<CashPickupDto>>> GetOwnPickupsAsync(string userId);
        Task<ResponseDto<CashPickupDto>> ValidateAndReleaseAsync(string userId, string pickupId, ValidateAndReleasePickupDto dto);

        // Admin Oversight
        Task<ResponseDto<List<TransactionDto>>> GetGlobalTransactionsAsync(string? bdcCompanyId, TransactionQueryFilter filter);
        Task<ResponseDto<List<CashPickupDto>>> GetGlobalPickupsAsync(string? bdcCompanyId = null, CashPickupStatus? status = null);
    }
}
