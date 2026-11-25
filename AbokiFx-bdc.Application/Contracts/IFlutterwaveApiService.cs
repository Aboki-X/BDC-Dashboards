using AbokiFx_bdc.Application.Dto;

namespace AbokiFx_bdc.Application.Contracts
{
    public interface IFlutterwaveApiService
    {
        bool ValidateWebhookSignature(string signatureHeader);
        Task<ResponseDto<InitializePaymentResponseDto>> InitializePayment(string email, decimal amount, string currency, string walletId, string callbackUrl);
        Task<ResponseDto<VerifyPaymentResponseDto>> VerifyPayment(string reference);
        Task<ResponseDto<List<BankDto>>> GetBanks(string country = "NG");
        Task<ResponseDto<AccountValidationResponseDto>> ResolveAccount(string accountNumber, string bankCode);
        Task<ResponseDto<CreateTransferRecipientResponseDto>> CreateTransferRecipient(string name, string accountNumber, string bankCode, string currency = "NGN");
        Task<ResponseDto<InitiateTransferResponseDto>> InitiateTransfer(decimal amount, string recipientCode, string reason);
    }
}
