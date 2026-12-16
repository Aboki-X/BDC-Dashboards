using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Serilog;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class UnitOfWork : IUnitOfWork
    {
        private readonly AbokiFxContext _context;
        private readonly ILogger _logger;

        public UnitOfWork(AbokiFxContext context)
        {
            _context = context;
            _logger = Log.ForContext<UnitOfWork>();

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
            BdcDocuments = new BdcDocumentRepository(_context);
            BdcBranches = new GenericRepository<BdcBranch>(_context);
            BdcDirectors = new GenericRepository<BdcDirector>(_context);
            BdcOnboardingHistories = new GenericRepository<BdcOnboardingHistory>(_context);
            MasterUsdFloats = new GenericRepository<MasterUsdFloat>(_context);
            BdcUsdAllocations = new GenericRepository<BdcUsdAllocation>(_context);
            BdcUsdAllocationHistories = new GenericRepository<BdcUsdAllocationHistory>(_context);
            LedgerAccounts = new GenericRepository<LedgerAccount>(_context);
            LedgerJournals = new GenericRepository<LedgerJournal>(_context);
            LedgerEntries = new GenericRepository<LedgerEntry>(_context);
            BenchmarkRates = new GenericRepository<BenchmarkRate>(_context);
            BdcFxRates = new GenericRepository<BdcFxRate>(_context);
            BdcFxRateHistories = new GenericRepository<BdcFxRateHistory>(_context);
            CashPickupRequests = new GenericRepository<CashPickupRequest>(_context);
            CashPickupValidationLogs = new GenericRepository<CashPickupValidationLog>(_context);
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
        public IBdcDocumentRepository BdcDocuments { get; }
        public IGenericRepository<BdcBranch> BdcBranches { get; }
        public IGenericRepository<BdcDirector> BdcDirectors { get; }
        public IGenericRepository<BdcOnboardingHistory> BdcOnboardingHistories { get; }
        public IGenericRepository<MasterUsdFloat> MasterUsdFloats { get; }
        public IGenericRepository<BdcUsdAllocation> BdcUsdAllocations { get; }
        public IGenericRepository<BdcUsdAllocationHistory> BdcUsdAllocationHistories { get; }
        public IGenericRepository<LedgerAccount> LedgerAccounts { get; }
        public IGenericRepository<LedgerJournal> LedgerJournals { get; }
        public IGenericRepository<LedgerEntry> LedgerEntries { get; }
        public IGenericRepository<BenchmarkRate> BenchmarkRates { get; }
        public IGenericRepository<BdcFxRate> BdcFxRates { get; }
        public IGenericRepository<BdcFxRateHistory> BdcFxRateHistories { get; }
        public IGenericRepository<CashPickupRequest> CashPickupRequests { get; }
        public IGenericRepository<CashPickupValidationLog> CashPickupValidationLogs { get; }
        public INigeriaLocationRepository NigeriaLocations { get; }

        public async Task<int> CommitAsync()
        {
            try
            {
                _logger.Information("Committing transaction changes to database");
                var result = await _context.SaveChangesAsync();
                _logger.Information("Successfully committed {Count} change(s) to database", result);
                return result;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Failed to commit database transaction");
                throw;
            }
        }

        public void Dispose()
        {
            try
            {
                _context.Dispose();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error occurred while disposing DbContext");
            }
        }
    }
}
