using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Infrastructure.Persistence.DataContext;
using Microsoft.EntityFrameworkCore;
using Serilog;

namespace AbokiFx_bdc.Infrastructure.Persistence.Repositories
{
    public class CurrencyPairRepository : GenericRepository<CurrencyPair>, ICurrencyPairRepository
    {
        public CurrencyPairRepository(AbokiFxContext context) : base(context) { }

        public async Task AddCurrencyPairAsync(CurrencyPair currencyPair)
        {
            try
            {
                _logger.Information("Adding currency pair: From {FromCurrencyId} to {ToCurrencyId} with rate {Rate}",
                    currencyPair.FromCurrencyId, currencyPair.ToCurrencyId, currencyPair.Rate);
                await _dbSet.AddAsync(currencyPair);
                _logger.Information("Currency pair queued for addition: {PairId}", currencyPair.Id);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error adding currency pair From {FromCurrencyId} to {ToCurrencyId}",
                    currencyPair.FromCurrencyId, currencyPair.ToCurrencyId);
                throw;
            }
        }

        public async Task UpdateRateAsync(string currencyPairId, decimal rate)
        {
            try
            {
                _logger.Information("Updating rate for currency pair: {CurrencyPairId} to {Rate}", currencyPairId, rate);
                var pair = await _dbSet.FindAsync(currencyPairId);
                if (pair != null)
                {
                    pair.Rate = rate;
                    pair.UpdatedAt = DateTime.UtcNow;
                    _dbSet.Update(pair);
                    _logger.Information("Currency pair rate updated successfully: {CurrencyPairId}", currencyPairId);
                }
                else
                {
                    _logger.Warning("Currency pair not found for rate update: {CurrencyPairId}", currencyPairId);
                }
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error updating rate for currency pair: {CurrencyPairId}", currencyPairId);
                throw;
            }
        }

        public async Task<bool> DeleteCurrencyPairAsync(string currencyPairId)
        {
            try
            {
                _logger.Information("Deleting currency pair with ID: {CurrencyPairId}", currencyPairId);
                var pair = await _dbSet.FindAsync(currencyPairId);
                if (pair == null)
                {
                    _logger.Warning("Currency pair with ID: {CurrencyPairId} not found for deletion", currencyPairId);
                    return false;
                }

                _dbSet.Remove(pair);
                _logger.Information("Currency pair {CurrencyPairId} deleted successfully", currencyPairId);
                return true;
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error deleting currency pair: {CurrencyPairId}", currencyPairId);
                throw;
            }
        }

        public async Task<CurrencyPair?> GetPairAsync(string fromCurrencyId, string toCurrencyId)
        {
            try
            {
                _logger.Information("Fetching currency pair from {FromCurrencyId} to {ToCurrencyId}", fromCurrencyId, toCurrencyId);
                return await _dbSet.FirstOrDefaultAsync(p => p.FromCurrencyId == fromCurrencyId && p.ToCurrencyId == toCurrencyId);
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching currency pair from {FromCurrencyId} to {ToCurrencyId}", fromCurrencyId, toCurrencyId);
                throw;
            }
        }

        public async Task<List<CurrencyPair>> GetAllCurrencyPairsAsync()
        {
            try
            {
                _logger.Information("Fetching all currency pairs");
                return await _dbSet.ToListAsync();
            }
            catch (Exception ex)
            {
                _logger.Error(ex, "Error fetching all currency pairs");
                throw;
            }
        }
    }
}
