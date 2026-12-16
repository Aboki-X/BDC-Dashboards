using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Domain.Entities
{
    public class Transaction
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string WalletId { get; set; } = string.Empty;
        public string UserId { get; set; } = string.Empty;
        public string? BdcCompanyId { get; set; }
        public decimal Amount { get; set; }
        public decimal? UsdAmount { get; set; }
        public decimal? AppliedFxRate { get; set; }
        public string Currency { get; set; } = string.Empty;
        public TransactionType Type { get; set; }
        public Status Status { get; set; }
        public string Reference { get; set; } = string.Empty;
        public string? OperationalReference { get; set; }
        public string? Narration { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public Wallet Wallet { get; set; } = null!;
        public AbokiFxUser User { get; set; } = null!;
    }
}
