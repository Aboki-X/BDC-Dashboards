using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Application.Contracts
{
    public class LedgerPostingLine
    {
        public string LedgerAccountId { get; set; } = string.Empty;
        public LedgerEntryType EntryType { get; set; }
        public decimal Amount { get; set; }
    }

    public class PostJournalRequest
    {
        public string? BdcCompanyId { get; set; }
        public string Reference { get; set; } = string.Empty;
        public string IdempotencyKey { get; set; } = string.Empty;
        public string Description { get; set; } = string.Empty;
        public string Currency { get; set; } = "NGN";
        public string? PostedByUserId { get; set; }
        public List<LedgerPostingLine> Lines { get; set; } = new();
    }

    public interface ILedgerService
    {
        Task<LedgerAccount> GetOrCreateAccountAsync(string accountCode, string accountName, LedgerAccountType type, string currency, string? bdcCompanyId = null);
        Task<ResponseDto<LedgerJournal>> PostJournalAsync(PostJournalRequest request);
        Task<ResponseDto<LedgerJournal>> ReverseJournalAsync(string journalId, string actorUserId, string reason, string idempotencyKey);
        Task<ResponseDto<List<LedgerJournal>>> GetJournalsAsync(string? bdcCompanyId = null, int page = 1, int pageSize = 20);
    }
}
