using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Infrastructure.Integrations.ExchangeRate.Contracts;
using Microsoft.Extensions.Logging;

namespace AbokiFx_bdc.Infrastructure.Integrations.ExchangeRate
{
    public class ExchangeRateApiService(IExchangeRateApi exchangeRateApi, ILogger<ExchangeRateApiService> logger) : IExchangeRateApiService
    {
        public async Task<ResponseDto<decimal>> GetExchangeRateAsync(string fromCurrency, string toCurrency)
        {
            try
            {
                var response = await exchangeRateApi.GetLatestRatesAsync(fromCurrency);
                
                if (response == null || response.Result != "success" || response.Rates == null)
                {
                    logger.LogError("Failed to fetch exchange rates from API.");
                    return ResponseDto<decimal>.Fail("Failed to fetch exchange rates from API", 502);
                }

                if (!response.Rates.ContainsKey(toCurrency))
                {
                    logger.LogError("Target currency {ToCurrency} not found in exchange rates.", toCurrency);
                    return ResponseDto<decimal>.Fail($"Currency {toCurrency} is not supported by the API", 400);
                }

                decimal rate = response.Rates[toCurrency];
                return ResponseDto<decimal>.Success(rate, "Rate retrieved successfully");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error fetching live exchange rate for {FromCurrency} to {ToCurrency}", fromCurrency, toCurrency);
                return ResponseDto<decimal>.Fail("An error occurred while fetching exchange rate", 500);
            }
        }
    }
}
