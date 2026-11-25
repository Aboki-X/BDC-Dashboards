using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AbokiFxContext _context;

        public UnitOfWork(AbokiFxContext context)
        {
            _context = context;
            Wallets = new WalletRepository(_context);
            Transactions = new TransactionRepository(_context);
            Currencies = new CurrencyRepository(_context);
            CurrencyPairs = new CurrencyPairRepository(_context);
            PaystackApiLogs = new PaystackApiLogRepository(_context);
            QoreApiLogs = new QoreApiLogRepository(_context);
            SavedAccounts = new SavedAccountRepository(_context);
            UserActivityLogs = new UserActivityLogRepository(_context);
            Cards = new CardRepository(_context);
            BdcCompanies = new BdcCompanyRepository(_context);
            VerificationCodes = new VerificationCodeRepository(_context);
            BdcDocuments = new BdcDocumentRepository(_context);
            NigeriaLocations = new NigeriaLocationRepository(_context);
        }

        public IWalletRepository Wallets { get; }
        public ITransactionRepository Transactions { get; }
        public ICurrencyRepository Currencies { get; }
        public ICurrencyPairRepository CurrencyPairs { get; }
        public IPaystackApiLogRepository PaystackApiLogs { get; }
        public IQoreApiLogRepository QoreApiLogs { get; }
        public ISavedAccountRepository SavedAccounts { get; }
        public IUserActivityLogRepository UserActivityLogs { get; }
        public ICardRepository Cards { get; }
        public IBdcCompanyRepository BdcCompanies { get; }
        public IVerificationCodeRepository VerificationCodes { get; }
        public IBdcDocumentRepository BdcDocuments { get; }
        public INigeriaLocationRepository NigeriaLocations { get; }

        public async Task<int> CommitAsync()
        {
            return await _context.SaveChangesAsync();
        }

        public void Dispose()
        {
            _context.Dispose();
        }
    }
}
