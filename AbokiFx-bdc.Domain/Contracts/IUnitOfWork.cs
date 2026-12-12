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
        INigeriaLocationRepository NigeriaLocations { get; }
        Task<int> CommitAsync();
    }
}
