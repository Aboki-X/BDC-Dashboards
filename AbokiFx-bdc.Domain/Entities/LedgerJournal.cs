using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Domain.Entities
{
    public class LedgerJournal
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string? BdcCompanyId { get; set; }
        public BdcCompany? BdcCompany { get; set; }

        public string Reference { get; set; } = string.Empty;
        public string IdempotencyKey { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Currency { get; set; } = "NGN";
        public JournalStatus Status { get; set; } = JournalStatus.Posted;
        public string? ReversalOfJournalId { get; set; }
        public string? PostedByUserId { get; set; }
        public DateTime PostedAt { get; set; } = DateTime.UtcNow;

        public ICollection<LedgerEntry> Entries { get; set; } = new List<LedgerEntry>();
    }
}
