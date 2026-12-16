namespace AbokiFx_bdc.Domain.Enums
{
    public enum LedgerAccountType
    {
        Asset = 1,
        Liability = 2,
        Equity = 3,
        Revenue = 4,
        Expense = 5
    }

    public enum LedgerEntryType
    {
        Debit = 1,
        Credit = 2
    }

    public enum JournalStatus
    {
        Posted = 1,
        Reversed = 2
    }
}
