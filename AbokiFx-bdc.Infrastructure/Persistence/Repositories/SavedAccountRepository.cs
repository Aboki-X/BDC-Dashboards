using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class SavedAccountRepository : GenericRepository<SavedAccount>, ISavedAccountRepository
    {
        public SavedAccountRepository(AbokiFxContext context) : base(context) { }

        public async Task<SavedAccount?> GetByAccountNumberAndBankCodeAsync(string accountNumber, string bankCode, string userId)
        {
            try
            {
                _logger.Information("Fetching saved account: Account={AccountNumber}, BankCode={BankCode}, User={UserId}",
                    accountNumber, bankCode, userId);
                return await _dbSet.FirstOrDefaultAsync(s => s.AccountNumber == accountNumber && s.BankCode == bankCode && s.UserId == userId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching saved account for user: {UserId}, Account: {AccountNumber}", userId, accountNumber);
                throw;
            }
        }

        public async Task<SavedAccount?> GetByUserIdAsync(string userId)
        {
            try
            {
                _logger.Information("Fetching saved account for user: {UserId}", userId);
                return await _dbSet.FirstOrDefaultAsync(s => s.UserId == userId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching saved account for user: {UserId}", userId);
                throw;
            }
        }

        public async Task<bool> ExistsAsync(string userId)
        {
            try
            {
                _logger.Information("Checking if saved account exists for user: {UserId}", userId);
                return await _dbSet.AnyAsync(s => s.UserId == userId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error checking if saved account exists for user: {UserId}", userId);
                throw;
            }
        }
    }
}
