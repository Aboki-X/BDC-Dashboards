using AbokiFx_bdc.Infrastructure.Integrations.Paystack.Models;
using RestEase;

namespace AbokiFx_bdc.Infrastructure.Integrations.Paystack.Contracts
{
    public interface IPaystackApi
    {
        [Post("transaction/initialize")]
        Task<InitializeTransactionResponse> InitializeTransaction([Body] InitializeTransactionRequest request);

        [Get("transaction/verify/{reference}")]
        Task<VerifyTransactionResponse> VerifyTransaction([Path] string reference);

        [Get("bank/resolve/{account_number}")]
        Task<ResolveAccountResponse> ResolveAccount([Path] string account_number, [Query] string bank_code);

        [Get("bank")]
        Task<BankListResponse> GetBanks([Query] string country = "NG");

        [Post("transferrecipient")]
        Task<CreateTransferRecipientResponse> CreateTransferRecipient([Body] CreateTransferRecipientRequest request);

        [Post("transfer")]
        Task<InitiateTransferResponse> InitiateTransfer([Body] InitiateTransferRequest request);
    }
}
