using AbokiFx_bdc.Infrastructure.Integrations.ExchangeRate.Models;
using RestEase;

namespace AbokiFx_bdc.Infrastructure.Integrations.ExchangeRate.Contracts
{
    public interface IExchangeRateApi
    {
        [Get("{baseCurrency}")]
        Task<ExchangeRateApiResponse> GetLatestRatesAsync([Path] string baseCurrency);
    }
}
