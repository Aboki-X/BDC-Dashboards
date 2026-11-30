using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class WalletRepository : GenericRepository<Wallet>, IWalletRepository
    {
        public WalletRepository(AbokiFxContext context) : base(context) { }

        public async Task<Wallet?> GetByWalletNumberAsync(string walletNumber)
        {
            try
            {
                _logger.Information("Fetching wallet by wallet number: {WalletNumber}", walletNumber);
                return await _dbSet.FirstOrDefaultAsync(w => w.WalletNumber == walletNumber);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching wallet by wallet number: {WalletNumber}", walletNumber);
                throw;
            }
        }

        public async Task<IEnumerable<Wallet>> GetByWalletIdAsync(string walletId)
        {
            try
            {
                _logger.Information("Fetching wallets by wallet ID: {WalletId}", walletId);
                return await _dbSet.Where(w => w.Id == walletId).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching wallets by wallet ID: {WalletId}", walletId);
                throw;
            }
        }

        public async Task<IEnumerable<Wallet>> GetByWalletUserIdAsync(string userId)
        {
            try
            {
                _logger.Information("Fetching wallets for user: {UserId}", userId);
                return await _dbSet.Where(w => w.UserId == userId).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching wallets for user: {UserId}", userId);
                throw;
            }
        }

        public async Task<IEnumerable<Wallet>> GetByCompanyIdAsync(string companyId)
        {
            try
            {
                _logger.Information("Fetching wallets for company: {CompanyId}", companyId);
                return await _dbSet.Where(w => w.BdcCompanyId == companyId).ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching wallets for company: {CompanyId}", companyId);
                throw;
            }
        }

        public async Task<Wallet?> GetCompanyWalletByCurrencyAsync(string companyId, string currency)
        {
            try
            {
                _logger.Information("Fetching company wallet for company: {CompanyId}, currency: {Currency}", companyId, currency);
                return await _dbSet.FirstOrDefaultAsync(w => w.BdcCompanyId == companyId && w.Currency == currency);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching company wallet for company: {CompanyId}, currency: {Currency}", companyId, currency);
                throw;
            }
        }

        public async Task UpdateWalletBalance(string walletId, decimal balance)
        {
            try
            {
                _logger.Information("Updating wallet balance. WalletId: {WalletId}, New Balance: {Balance}", walletId, balance);
                var wallet = await _dbSet.FindAsync(walletId);
                if (wallet != null)
                {
                    wallet.Balance = balance;
                    _dbSet.Update(wallet);
                    _logger.Information("Wallet balance updated successfully. WalletId: {WalletId}", walletId);
                }
                else
                {
                    _logger.Warning("Wallet not found for balance update. WalletId: {WalletId}", walletId);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error updating wallet balance for wallet: {WalletId}", walletId);
                throw;
            }
        }

        public async Task UpdateWalletStatus(string walletId, Status status)
        {
            try
            {
                _logger.Information("Updating wallet status. WalletId: {WalletId}, Status: {Status}", walletId, status);
                var wallet = await _dbSet.FindAsync(walletId);
                if (wallet != null)
                {
                    wallet.Status = status;
                    _dbSet.Update(wallet);
                    _logger.Information("Wallet status updated successfully. WalletId: {WalletId}", walletId);
                }
                else
                {
                    _logger.Warning("Wallet not found for status update. WalletId: {WalletId}", walletId);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error updating wallet status for wallet: {WalletId}", walletId);
                throw;
            }
        }

        public async Task AddWallet(Wallet wallet)
        {
            try
            {
                _logger.Information("Adding new wallet: {WalletNumber}, Currency: {Currency}, Company: {CompanyId}, User: {UserId}",
                    wallet.WalletNumber, wallet.Currency, wallet.BdcCompanyId, wallet.UserId);
                await _dbSet.AddAsync(wallet);
                _logger.Information("Successfully queued wallet {WalletNumber} for addition", wallet.WalletNumber);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error adding wallet {WalletNumber}", wallet.WalletNumber);
                throw;
            }
        }
    }
}
