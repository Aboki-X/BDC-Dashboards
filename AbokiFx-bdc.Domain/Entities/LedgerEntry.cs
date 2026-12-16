using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Domain.Entities
{
    public class LedgerEntry
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string JournalId { get; set; } = string.Empty;
        public LedgerJournal Journal { get; set; } = null!;

        public string LedgerAccountId { get; set; } = string.Empty;
        public LedgerAccount LedgerAccount { get; set; } = null!;

        public LedgerEntryType EntryType { get; set; }
        public decimal Amount { get; set; }
        public string Currency { get; set; } = "NGN";
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
