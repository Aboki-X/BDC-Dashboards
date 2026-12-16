using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Domain.Entities
{
    public class Wallet
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        // Optional User ID if wallet is owned by an individual user
        public string? UserId { get; set; }
        public AbokiFxUser? User { get; set; }

        // Optional Company ID if wallet is owned by a BDC company (company wallet, not tied to user)
        public string? BdcCompanyId { get; set; }
        public BdcCompany? BdcCompany { get; set; }

        public string WalletNumber { get; set; } = string.Empty;
        public WalletType WalletType { get; set; } = WalletType.Both;

        public decimal Balance { get; set; } = 0m;
        public decimal ProviderReportedBalance { get; set; } = 0m;

        public string Currency { get; set; } = "NGN";

        public Status Status { get; set; } = Status.Active; // e.g., "Active", "Suspended"

        public string? WalletReference { get; set; }
        public string? AccountNumber { get; set; }
        public string? BankName { get; set; }
        public string? AccountName { get; set; }
        public string? Provider { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}