using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Infrastructure.Integrations.SudoAfrica.Models;

namespace AbokiFx_bdc.Infrastructure.Integrations.SudoAfrica.Contracts
{
    public interface ISudoAfricaApiService
    {
        // Customer
        Task<ResponseDto<SudoCustomerResponseDto>> CreateCustomerAsync(SudoCreateCustomerDto request);
        Task<ResponseDto<SudoCustomerResponseDto>> GetCustomerByIdAsync(string id);
        Task<ResponseDto<List<SudoCustomerResponseDto>>> GetCustomersAsync(int page = 1, int limit = 20);

        // Cards
        Task<ResponseDto<SudoCardResponseDto>> CreateCardAsync(SudoCreateCardDto request);
        Task<ResponseDto<SudoCardResponseDto>> GetCardByIdAsync(string cardId);
        Task<ResponseDto<List<SudoCardResponseDto>>> GetCustomerCardsAsync(string customerId);
        Task<ResponseDto<SudoCardBalanceResponseDto>> GetCardBalanceAsync(string cardId);
        Task<ResponseDto<SudoCardResponseDto>> UpdateCardStatusAsync(string cardId, string status, string? cancellationReason = null);
        Task<ResponseDto<SudoCardTokenResponseDto>> GenerateCardTokenAsync(string cardId);

        // Transfers
        Task<ResponseDto<SudoFundTransferResponseDto>> TransferFundsAsync(SudoFundTransferDto request);
    }
}
