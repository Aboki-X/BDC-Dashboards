using AbokiFx_bdc.Domain.Entities;

namespace AbokiFx_bdc.Domain.Contracts
{
    public interface IUnitOfWork : IDisposable
    {
        IWalletRepository Wallets { get; }
        ITransactionRepository Transactions { get; }
        ICurrencyRepository Currencies { get; }
        ICurrencyPairRepository CurrencyPairs { get; }
        IPaystackApiLogRepository PaystackApiLogs { get; }
        IQoreApiLogRepository QoreApiLogs { get; }
        ISavedAccountRepository SavedAccounts { get; }
        IUserActivityLogRepository UserActivityLogs { get; }
        ICardRepository Cards { get; }
        IBdcCompanyRepository BdcCompanies { get; }
        IBdcDocumentRepository BdcDocuments { get; }
        IGenericRepository<BdcBranch> BdcBranches { get; }
        IGenericRepository<BdcDirector> BdcDirectors { get; }
        IGenericRepository<BdcOnboardingHistory> BdcOnboardingHistories { get; }
        IGenericRepository<MasterUsdFloat> MasterUsdFloats { get; }
        IGenericRepository<BdcUsdAllocation> BdcUsdAllocations { get; }
        IGenericRepository<BdcUsdAllocationHistory> BdcUsdAllocationHistories { get; }
        IGenericRepository<LedgerAccount> LedgerAccounts { get; }
        IGenericRepository<LedgerJournal> LedgerJournals { get; }
        IGenericRepository<LedgerEntry> LedgerEntries { get; }
        IGenericRepository<BenchmarkRate> BenchmarkRates { get; }
        IGenericRepository<BdcFxRate> BdcFxRates { get; }
        IGenericRepository<BdcFxRateHistory> BdcFxRateHistories { get; }
        IGenericRepository<CashPickupRequest> CashPickupRequests { get; }
        IGenericRepository<CashPickupValidationLog> CashPickupValidationLogs { get; }
        INigeriaLocationRepository NigeriaLocations { get; }
        Task<int> CommitAsync();
    }
}
