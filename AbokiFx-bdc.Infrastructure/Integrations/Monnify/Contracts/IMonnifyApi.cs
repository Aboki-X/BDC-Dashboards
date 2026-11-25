using System.Collections.Generic;
using System.Threading.Tasks;
using AbokiFx_bdc.Infrastructure.Integrations.Monnify.Models;
using RestEase;

namespace AbokiFx_bdc.Infrastructure.Integrations.Monnify.Contracts
{
    public interface IMonnifyApi
    {
        [Post("api/v1/auth/login")]
        Task<MonnifyBaseResponse<MonnifyLoginResponseBody>> LoginAsync([Header("Authorization")] string basicAuth);

        [Post("api/v1/disbursements/wallet")]
        Task<MonnifyBaseResponse<MonnifyWalletResponseBody>> CreateWalletAsync([Body] MonnifyCreateWalletRequest request);

        [Get("api/v1/disbursements/account/validate")]
        Task<MonnifyBaseResponse<MonnifyAccountValidationResponseBody>> ValidateAccountAsync([Query("accountNumber")] string accountNumber, [Query("bankCode")] string bankCode);

        [Get("api/v1/banks")]
        Task<MonnifyBaseResponse<List<MonnifyBankResponseBody>>> GetBanksAsync();

        [Post("api/v2/disbursements/single")]
        Task<MonnifyBaseResponse<MonnifyDisbursementResponseBody>> InitiateTransferAsync([Body] MonnifyDisbursementRequest request);

        [Post("api/v1/merchant/transactions/init-transaction")]
        Task<MonnifyBaseResponse<MonnifyInitTransactionResponseBody>> InitializeTransactionAsync([Body] MonnifyInitTransactionRequest request);

        [Get("api/v2/transactions/{transactionReference}")]
        Task<MonnifyBaseResponse<MonnifyVerifyResponseBody>> VerifyTransactionAsync([Path] string transactionReference);

        [Get("api/v2/merchant/transactions/query")]
        Task<MonnifyBaseResponse<MonnifyVerifyResponseBody>> QueryTransactionAsync([Query("paymentReference")] string paymentReference);
    }
}
