using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Domain.Entities
{
    public class Wallet
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string UserId { get; set; }

        public string WalletNumber { get; set; }
        public WalletType WalletType { get; set; }

        public decimal Balance { get; set; }

        public string Currency { get; set; }

        public Status Status { get; set; } // e.g., "Active", "Suspended"

        public string? WalletReference { get; set; }
        public string? AccountNumber { get; set; }
        public string? BankName { get; set; }
        public string? AccountName { get; set; }
        public string? Provider { get; set; }

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public AbokiFxUser User { get; set; }

        public ICollection<Transaction> Transactions { get; set; }
    }
}