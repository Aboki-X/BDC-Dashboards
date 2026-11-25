using AbokiFx_bdc.Domain.Entities;

namespace AbokiFx_bdc.Domain.Contracts
{
    public interface ICurrencyPairRepository : IGenericRepository<CurrencyPair>
    {
        Task AddCurrencyPairAsync(CurrencyPair currencyPair);
        Task UpdateRateAsync(string currencyPairId, decimal rate);
        Task<bool> DeleteCurrencyPairAsync(string currencyPairId);
        Task<CurrencyPair?> GetPairAsync(string fromCurrencyId, string toCurrencyId);
        Task<List<CurrencyPair>> GetAllCurrencyPairsAsync();  
    }
}
