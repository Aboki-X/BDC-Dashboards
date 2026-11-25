using AbokiFx_bdc.Domain.Entities;

namespace AbokiFx_bdc.Domain.Contracts
{
    public interface ICurrencyRepository : IGenericRepository<Currency>
    {
        Task<Currency> GetByShortDescriptionAsync(string shortDesc);
        Task AddCurrencyAsync(Currency currency);
        Task UpdateAsync(Currency currency);
        Task<bool> DeleteCurrencyAsync(string currencyId);

        Task<Currency> GetByIdAsync(string currencyId);
        Task<List<Currency>> GetAllCurrenciesAsync();
    }
}
