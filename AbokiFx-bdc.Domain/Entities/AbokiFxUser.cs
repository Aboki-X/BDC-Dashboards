using Microsoft.AspNetCore.Identity;

namespace AbokiFx_bdc.Domain.Entities
{
    public class AbokiFxUser : IdentityUser
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? MiddleName { get; set; }

        // Multitenancy relationship to BDC Company
        public string? BdcCompanyId { get; set; }
        public BdcCompany? BdcCompany { get; set; }

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        // Navigation properties
        public ICollection<Wallet> Wallets { get; set; } = new List<Wallet>();
        public ICollection<UserActivityLog> ActivityLogs { get; set; } = new List<UserActivityLog>();
        public ICollection<Card> Cards { get; set; } = new List<Card>();
        public ICollection<SavedAccount> SavedAccounts { get; set; } = new List<SavedAccount>();
        public ICollection<Transaction> Transactions { get; set; } = new List<Transaction>();
    }
}
