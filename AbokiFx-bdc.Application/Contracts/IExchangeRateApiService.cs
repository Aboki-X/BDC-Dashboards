using AbokiFx_bdc.Application.Dto;

namespace AbokiFx_bdc.Application.Contracts
{
    public interface IExchangeRateApiService
    {
        Task<ResponseDto<decimal>> GetExchangeRateAsync(string fromCurrency, string toCurrency);
    }
}
