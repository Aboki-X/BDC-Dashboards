using AbokiFx_bdc.Infrastructure.Integrations.SudoAfrica.Models;
using RestEase;

namespace AbokiFx_bdc.Infrastructure.Integrations.SudoAfrica.Contracts
{
    public interface ISudoAfricaApi
    {
        [Post("customers")]
        Task<SudoBaseResponse<SudoCustomerResponse>> CreateCustomerAsync([Body] SudoCreateCustomerRequest request);

        [Get("customers")]
        Task<SudoBaseResponse<List<SudoCustomerResponse>>> GetCustomersAsync([Query("page")] int page = 1, [Query("limit")] int limit = 20);

        [Get("customers/{id}")]
        Task<SudoBaseResponse<SudoCustomerResponse>> GetCustomerByIdAsync([Path("id")] string id);

        [Put("customers/{id}")]
        Task<SudoBaseResponse<SudoCustomerResponse>> UpdateCustomerAsync([Path("id")] string id, [Body] SudoCreateCustomerRequest request);

        [Post("cards")]
        Task<SudoBaseResponse<SudoCardResponse>> CreateCardAsync([Body] SudoCreateCardRequest request);

        [Get("cards")]
        Task<SudoBaseResponse<List<SudoCardResponse>>> GetCardsAsync([Query("page")] int page = 1, [Query("limit")] int limit = 20);

        [Get("cards/{id}")]
        Task<SudoBaseResponse<SudoCardResponse>> GetCardByIdAsync([Path("id")] string id);

        [Get("cards/customer/{customerId}")]
        Task<SudoBaseResponse<List<SudoCardResponse>>> GetCustomerCardsAsync([Path("customerId")] string customerId);

        [Get("cards/{id}/balance")]
        Task<SudoBaseResponse<SudoCardBalanceResponse>> GetCardBalanceAsync([Path("id")] string id);

        [Put("cards/{id}")]
        Task<SudoBaseResponse<SudoCardResponse>> UpdateCardAsync([Path("id")] string id, [Body] SudoUpdateCardRequest request);

        [Get("cards/{id}/token")]
        Task<SudoBaseResponse<SudoCardTokenResponse>> GenerateCardTokenAsync([Path("id")] string id);

        [Post("accounts/transfer")]
        Task<SudoBaseResponse<SudoFundTransferResponse>> TransferFundsAsync([Body] SudoFundTransferRequest request);

        [Get("accounts/{id}/balance")]
        Task<SudoBaseResponse<SudoAccountBalanceResponse>> GetAccountBalanceAsync([Path("id")] string id);
    }
}
