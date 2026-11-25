using AbokiFx_bdc.Application.Dto;

namespace AbokiFx_bdc.Application.Contracts
{
    public class WalletResponseDto
    {
        public string AccountNumber { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public string BankName { get; set; } = string.Empty;
        public string WalletReference { get; set; } = string.Empty;
        public string Currency { get; set; } = "NGN";
        public string? Provider { get; set; }
    }

    public interface IMonnifyApiService
    {
        Task<ResponseDto<WalletResponseDto>> CreateNgnWalletAsync(string walletReference, string customerName, string customerEmail, string? bvn = null, string? bvnDateOfBirth = null);
        Task<ResponseDto<AccountValidationResponseDto>> ResolveAccountAsync(string accountNumber, string bankCode);
        Task<ResponseDto<List<BankDto>>> GetBanksAsync();
        Task<ResponseDto<InitializePaymentResponseDto>> InitializePaymentAsync(string email, string customerName, decimal amount, string walletId, string paymentReference, string callbackUrl, string contractCode);
        Task<ResponseDto<VerifyPaymentResponseDto>> VerifyPaymentAsync(string transactionReference);
        Task<ResponseDto<VerifyPaymentResponseDto>> QueryPaymentByReferenceAsync(string paymentReference);
        Task<ResponseDto<InitiateTransferResponseDto>> InitiateTransferAsync(decimal amount, string destinationAccountNumber, string destinationBankCode, string destinationAccountName, string narration, string reference, string? sourceAccountNumber = null);
        bool ValidateWebhookSignature(string requestBody, string monnifySignatureHeader);
    }
}
