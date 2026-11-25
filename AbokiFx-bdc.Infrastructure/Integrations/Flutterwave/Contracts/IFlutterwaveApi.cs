using RestEase;
using AbokiFx_bdc.Infrastructure.Integrations.Flutterwave.Models;

namespace AbokiFx_bdc.Infrastructure.Integrations.Flutterwave.Contracts
{
    public interface IFlutterwaveApi
    {
        [Header("Authorization")]
        string Authorization { get; set; }

        [Post("payments")]
        Task<InitializePaymentResponse> InitializePaymentAsync([Body] InitializePaymentRequest request);

        [Get("transactions/{id}/verify")]
        Task<VerifyPaymentResponse> VerifyPaymentAsync([Path] string id);

        [Get("banks/{country}")]
        Task<BankListResponse> GetBanksAsync([Path] string country);

        [Post("accounts/resolve")]
        Task<ResolveAccountResponse> ResolveAccountAsync([Body] ResolveAccountRequest request);

        [Post("transfers")]
        Task<InitiateTransferResponse> InitiateTransferAsync([Body] InitiateTransferRequest request);
    }
}
