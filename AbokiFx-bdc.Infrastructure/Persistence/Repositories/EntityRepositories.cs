using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class WalletRepository : GenericRepository<Wallet>, IWalletRepository
    {
        public WalletRepository(AbokiFxContext context) : base(context) { }

        public async Task<Wallet> GetByWalletNumberAsync(string walletNumber)
        {
            return await _dbSet.FirstOrDefaultAsync(w => w.WalletNumber == walletNumber);
        }

        public async Task<IEnumerable<Wallet>> GetByWalletIdAsync(string walletId)
        {
            return await _dbSet.Where(w => w.Id == walletId).ToListAsync();
        }

        public async Task<IEnumerable<Wallet>> GetByWalletUserIdAsync(string userId)
        {
            return await _dbSet.Where(w => w.UserId == userId).ToListAsync();
        }

        public async Task UpdateWalletBalance(string walletId, decimal balance)
        {
            var wallet = await _dbSet.FindAsync(walletId);
            if (wallet != null)
            {
                wallet.Balance = balance;
                _dbSet.Update(wallet);
            }
        }

        public async Task UpdateWalletStatus(string walletId, Status status)
        {
            var wallet = await _dbSet.FindAsync(walletId);
            if (wallet != null)
            {
                wallet.Status = status;
                _dbSet.Update(wallet);
            }
        }

        public async Task AddWallet(Wallet wallet)
        {
            await _dbSet.AddAsync(wallet);
        }
    }

    public class CardRepository : GenericRepository<Card>, ICardRepository
    {
        public CardRepository(AbokiFxContext context) : base(context) { }

        public async Task<Card> GetByCardIdAsync(string id) => await _dbSet.FindAsync(id);
        public async Task<Card> GetBySudoCardIdAsync(string sudoCardId) => await _dbSet.FirstOrDefaultAsync(c => c.SudoCardId == sudoCardId);
        public async Task<Card> GetByWalletIdAsync(string walletId) => await _dbSet.FirstOrDefaultAsync(c => c.WalletId == walletId);
        public async Task<IEnumerable<Card>> GetByUserIdAsync(string userId) => await _dbSet.Where(c => c.UserId == userId).ToListAsync();
        public async Task AddCardAsync(Card card) => await _dbSet.AddAsync(card);
    }

    public class CurrencyRepository : GenericRepository<Currency>, ICurrencyRepository
    {
        public CurrencyRepository(AbokiFxContext context) : base(context) { }

        public async Task<Currency> GetByShortDescriptionAsync(string shortDesc) =>
            await _dbSet.FirstOrDefaultAsync(c => c.ShortDescription.ToLower() == shortDesc.ToLower());
        public async Task AddCurrencyAsync(Currency currency) => await _dbSet.AddAsync(currency);
        public async Task UpdateAsync(Currency currency) => _dbSet.Update(currency);
        public async Task<bool> DeleteCurrencyAsync(string currencyId)
        {
            var curr = await _dbSet.FindAsync(currencyId);
            if (curr == null) return false;
            _dbSet.Remove(curr);
            return true;
        }
        public async Task<List<Currency>> GetAllCurrenciesAsync() => await _dbSet.ToListAsync();
    }

    public class CurrencyPairRepository : GenericRepository<CurrencyPair>, ICurrencyPairRepository
    {
        public CurrencyPairRepository(AbokiFxContext context) : base(context) { }

        public async Task AddCurrencyPairAsync(CurrencyPair currencyPair) => await _dbSet.AddAsync(currencyPair);
        public async Task UpdateRateAsync(string currencyPairId, decimal rate)
        {
            var pair = await _dbSet.FindAsync(currencyPairId);
            if (pair != null)
            {
                pair.Rate = rate;
                pair.UpdatedAt = DateTime.UtcNow;
                _dbSet.Update(pair);
            }
        }
        public async Task<bool> DeleteCurrencyPairAsync(string currencyPairId)
        {
            var pair = await _dbSet.FindAsync(currencyPairId);
            if (pair == null) return false;
            _dbSet.Remove(pair);
            return true;
        }
        public async Task<CurrencyPair?> GetPairAsync(string fromCurrencyId, string toCurrencyId) =>
            await _dbSet.FirstOrDefaultAsync(p => p.FromCurrencyId == fromCurrencyId && p.ToCurrencyId == toCurrencyId);
        public async Task<List<CurrencyPair>> GetAllCurrencyPairsAsync() => await _dbSet.ToListAsync();
    }

    public class SavedAccountRepository : GenericRepository<SavedAccount>, ISavedAccountRepository
    {
        public SavedAccountRepository(AbokiFxContext context) : base(context) { }

        public async Task<SavedAccount> GetByAccountNumberAndBankCodeAsync(string accountNumber, string bankCode, string userId) =>
            await _dbSet.FirstOrDefaultAsync(s => s.AccountNumber == accountNumber && s.BankCode == bankCode && s.UserId == userId);
        public async Task<SavedAccount> GetByUserIdAsync(string userId) =>
            await _dbSet.FirstOrDefaultAsync(s => s.UserId == userId);
        public async Task<bool> ExistsAsync(string userId) =>
            await _dbSet.AnyAsync(s => s.UserId == userId);
    }

    public class TransactionRepository : GenericRepository<Transaction>, ITransactionRepository
    {
        public TransactionRepository(AbokiFxContext context) : base(context) { }

        public Task<IQueryable<Transaction>> GetAllTransactionsAsync() =>
            Task.FromResult(_dbSet.AsQueryable());
        public Task<IQueryable<Transaction>> GetUserTransactionsAsync(string userId) =>
            Task.FromResult(_dbSet.Where(t => t.UserId == userId).AsQueryable());
        public async Task<Transaction> GetByReferenceAsync(string reference) =>
            await _dbSet.FirstOrDefaultAsync(t => t.Reference == reference);
    }

    public class PaystackApiLogRepository : GenericRepository<PaystackApiLog>, IPaystackApiLogRepository
    {
        public PaystackApiLogRepository(AbokiFxContext context) : base(context) { }

        public async Task<List<PaystackApiLog>> GetLogsByEndpointAsync(string endpoint) =>
            await _dbSet.Where(l => l.Endpoint == endpoint).ToListAsync();

        public async Task<List<PaystackApiLog>> GetLogsByDateRangeAsync(DateTime startDate, DateTime endDate) =>
            await _dbSet.Where(l => l.CreatedAt >= startDate && l.CreatedAt <= endDate).ToListAsync();

        public async Task<List<PaystackApiLog>> GetFailedLogsAsync() =>
            await _dbSet.Where(l => l.IsSuccess == false).ToListAsync();

        public async Task<PaystackApiLog> GetByCorrelationIdAsync(string correlationId) =>
            await _dbSet.FirstOrDefaultAsync(l => l.CorrelationId == correlationId);
    }

    public class QoreApiLogRepository : GenericRepository<QoreApiLog>, IQoreApiLogRepository
    {
        public QoreApiLogRepository(AbokiFxContext context) : base(context) { }

        public async Task<List<QoreApiLog>> GetLogsByEndpointAsync(string endpoint) =>
            await _dbSet.Where(l => l.Endpoint == endpoint).ToListAsync();

        public async Task<List<QoreApiLog>> GetLogsByDateRangeAsync(DateTime startDate, DateTime endDate) =>
            await _dbSet.Where(l => l.CreatedAt >= startDate && l.CreatedAt <= endDate).ToListAsync();

        public async Task<List<QoreApiLog>> GetFailedLogsAsync() =>
            await _dbSet.Where(l => l.IsSuccess == false).ToListAsync();

        public async Task<QoreApiLog> GetByCorrelationIdAsync(string correlationId) =>
            await _dbSet.FirstOrDefaultAsync(l => l.CorrelationId == correlationId);
    }

    public class UserActivityLogRepository : GenericRepository<UserActivityLog>, IUserActivityLogRepository
    {
        public UserActivityLogRepository(AbokiFxContext context) : base(context) { }
    }
}
