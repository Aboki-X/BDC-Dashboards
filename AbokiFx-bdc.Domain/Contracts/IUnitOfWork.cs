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
        IVerificationCodeRepository VerificationCodes { get; }
        IBdcDocumentRepository BdcDocuments { get; }
        INigeriaLocationRepository NigeriaLocations { get; }
        Task<int> CommitAsync();
    }
}
