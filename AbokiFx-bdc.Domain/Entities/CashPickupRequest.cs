using AbokiFx_bdc.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace AbokiFx_bdc.Domain.Entities
{
    public class CashPickupRequest
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string BdcCompanyId { get; set; } = string.Empty;
        public BdcCompany BdcCompany { get; set; } = null!;

        public string TransactionReference { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "USD";

        // Stored as SHA-256 hash; never logged or exposed in plain text after creation
        public string CodeHash { get; set; } = string.Empty;
        public DateTime ExpiresAt { get; set; }
        public bool IsConsumed { get; set; } = false;
        public DateTime? ConsumedAt { get; set; }

        public CashPickupStatus Status { get; set; } = CashPickupStatus.Pending;
        public string? ReleaseReference { get; set; }
        public string? ReleaseIdempotencyKey { get; set; }
        public string? LedgerJournalId { get; set; }
        public string? FailureReason { get; set; }

        [ConcurrencyCheck]
        public int Version { get; set; } = 1;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<CashPickupValidationLog> ValidationLogs { get; set; } = new List<CashPickupValidationLog>();
    }
}
