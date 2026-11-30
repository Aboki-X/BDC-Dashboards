using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class CurrencyRepository : GenericRepository<Currency>, ICurrencyRepository
    {
        public CurrencyRepository(AbokiFxContext context) : base(context) { }

        public async Task<Currency?> GetByShortDescriptionAsync(string shortDesc)
        {
            try
            {
                _logger.Information("Fetching currency by short description: {ShortDesc}", shortDesc);
                return await _dbSet.FirstOrDefaultAsync(c => c.ShortDescription.ToLower() == shortDesc.ToLower());
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching currency by short description: {ShortDesc}", shortDesc);
                throw;
            }
        }

        public async Task AddCurrencyAsync(Currency currency)
        {
            try
            {
                _logger.Information("Adding currency: {ShortDesc}", currency.ShortDescription);
                await _dbSet.AddAsync(currency);
                _logger.Information("Currency {ShortDesc} queued for addition successfully", currency.ShortDescription);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error adding currency: {ShortDesc}", currency.ShortDescription);
                throw;
            }
        }

        public async Task UpdateAsync(Currency currency)
        {
            try
            {
                _logger.Information("Updating currency: {ShortDesc}", currency.ShortDescription);
                _dbSet.Update(currency);
                _logger.Information("Currency {ShortDesc} updated successfully", currency.ShortDescription);
                await Task.CompletedTask;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error updating currency: {ShortDesc}", currency.ShortDescription);
                throw;
            }
        }

        public async Task<bool> DeleteCurrencyAsync(string currencyId)
        {
            try
            {
                _logger.Information("Deleting currency with ID: {CurrencyId}", currencyId);
                var curr = await _dbSet.FindAsync(currencyId);
                if (curr == null)
                {
                    _logger.Warning("Currency with ID: {CurrencyId} not found for deletion", currencyId);
                    return false;
                }

                _dbSet.Remove(curr);
                _logger.Information("Currency with ID: {CurrencyId} removed successfully", currencyId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error deleting currency with ID: {CurrencyId}", currencyId);
                throw;
            }
        }

        public async Task<List<Currency>> GetAllCurrenciesAsync()
        {
            try
            {
                _logger.Information("Fetching all currencies");
                return await _dbSet.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching all currencies");
                throw;
            }
        }
    }
}
