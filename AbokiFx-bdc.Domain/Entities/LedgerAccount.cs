using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Domain.Entities
{
    public class LedgerAccount
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string? BdcCompanyId { get; set; }
        public BdcCompany? BdcCompany { get; set; }

        public string AccountCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public LedgerAccountType AccountType { get; set; }
        public string Currency { get; set; } = "NGN";
        public decimal Balance { get; set; } = 0m;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        public ICollection<LedgerEntry> Entries { get; set; } = new List<LedgerEntry>();
    }
}
