using System.Text.Json.Serialization;

namespace AbokiFx_bdc.Infrastructure.Integrations.Monnify.Models
{
    public class MonnifyBaseResponse<T>
    {
        [JsonPropertyName("requestSuccessful")]
        public bool RequestSuccessful { get; set; }

        [JsonPropertyName("responseMessage")]
        public string ResponseMessage { get; set; }

        [JsonPropertyName("responseCode")]
        public string ResponseCode { get; set; }

        [JsonPropertyName("responseBody")]
        public T ResponseBody { get; set; }
    }

    // Auth / Login
    public class MonnifyLoginResponseBody
    {
        [JsonPropertyName("accessToken")]
        public string AccessToken { get; set; }

        [JsonPropertyName("expiresIn")]
        public int ExpiresIn { get; set; }
    }

    // Create Wallet
    public class MonnifyCreateWalletRequest
    {
        [JsonPropertyName("walletReference")]
        public string WalletReference { get; set; }

        [JsonPropertyName("walletName")]
        public string WalletName { get; set; }

        [JsonPropertyName("customerEmail")]
        public string CustomerEmail { get; set; }

        [JsonPropertyName("customerName")]
        public string CustomerName { get; set; }

        [JsonPropertyName("bvnDetails")]
        public MonnifyBvnDetails BvnDetails { get; set; }
    }

    public class MonnifyBvnDetails
    {
        [JsonPropertyName("bvn")]
        public string Bvn { get; set; }

        [JsonPropertyName("bvnDateOfBirth")]
        public string BvnDateOfBirth { get; set; }
    }

    public class MonnifyWalletResponseBody
    {
        [JsonPropertyName("walletReference")]
        public string WalletReference { get; set; }

        [JsonPropertyName("walletName")]
        public string WalletName { get; set; }

        [JsonPropertyName("customerEmail")]
        public string CustomerEmail { get; set; }

        [JsonPropertyName("customerName")]
        public string CustomerName { get; set; }

        [JsonPropertyName("accountNumber")]
        public string AccountNumber { get; set; }

        [JsonPropertyName("accountName")]
        public string AccountName { get; set; }

        [JsonPropertyName("bankName")]
        public string BankName { get; set; }

        [JsonPropertyName("bankCode")]
        public string BankCode { get; set; }

        [JsonPropertyName("createdOn")]
        public string CreatedOn { get; set; }
    }

    // Account Validation (Name Enquiry)
    public class MonnifyAccountValidationResponseBody
    {
        [JsonPropertyName("accountNumber")]
        public string AccountNumber { get; set; }

        [JsonPropertyName("accountName")]
        public string AccountName { get; set; }

        [JsonPropertyName("bankCode")]
        public string BankCode { get; set; }
    }

    // Bank List
    public class MonnifyBankResponseBody
    {
        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("ussdCode")]
        public string UssdCode { get; set; }

        [JsonPropertyName("baseUssdCode")]
        public string BaseUssdCode { get; set; }

        [JsonPropertyName("transferUssdTypeCode")]
        public string TransferUssdTypeCode { get; set; }
    }

    // Single Transfer (Disbursement)
    public class MonnifyDisbursementRequest
    {
        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("reference")]
        public string Reference { get; set; }

        [JsonPropertyName("narration")]
        public string Narration { get; set; }

        [JsonPropertyName("destinationBankCode")]
        public string DestinationBankCode { get; set; }

        [JsonPropertyName("destinationAccountNumber")]
        public string DestinationAccountNumber { get; set; }

        [JsonPropertyName("destinationAccountName")]
        public string DestinationAccountName { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; } = "NGN";

        [JsonPropertyName("sourceAccountNumber")]
        public string SourceAccountNumber { get; set; }

        [JsonPropertyName("async")]
        public bool Async { get; set; } = false;
    }

    public class MonnifyDisbursementResponseBody
    {
        [JsonPropertyName("reference")]
        public string Reference { get; set; }

        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("destinationAccountName")]
        public string DestinationAccountName { get; set; }

        [JsonPropertyName("destinationAccountNumber")]
        public string DestinationAccountNumber { get; set; }

        [JsonPropertyName("destinationBankCode")]
        public string DestinationBankCode { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("fee")]
        public decimal Fee { get; set; }

        [JsonPropertyName("narration")]
        public string Narration { get; set; }

        [JsonPropertyName("transactionReference")]
        public string TransactionReference { get; set; }

        [JsonPropertyName("dateCreated")]
        public string DateCreated { get; set; }
    }

    // Init Transaction (Payment / Funding)
    public class MonnifyInitTransactionRequest
    {
        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("customerName")]
        public string CustomerName { get; set; }

        [JsonPropertyName("customerEmail")]
        public string CustomerEmail { get; set; }

        [JsonPropertyName("paymentReference")]
        public string PaymentReference { get; set; }

        [JsonPropertyName("paymentDescription")]
        public string PaymentDescription { get; set; }

        [JsonPropertyName("currencyCode")]
        public string CurrencyCode { get; set; } = "NGN";

        [JsonPropertyName("contractCode")]
        public string ContractCode { get; set; }

        [JsonPropertyName("redirectUrl")]
        public string RedirectUrl { get; set; }

        [JsonPropertyName("paymentMethods")]
        public List<string> PaymentMethods { get; set; } = new List<string> { "CARD", "ACCOUNT_TRANSFER" };

        [JsonPropertyName("metadata")]
        public Dictionary<string, string> Metadata { get; set; }
    }

    public class MonnifyInitTransactionResponseBody
    {
        [JsonPropertyName("transactionReference")]
        public string TransactionReference { get; set; }

        [JsonPropertyName("paymentReference")]
        public string PaymentReference { get; set; }

        [JsonPropertyName("checkoutUrl")]
        public string CheckoutUrl { get; set; }

        [JsonPropertyName("enabledPaymentMethods")]
        public List<string> EnabledPaymentMethods { get; set; }
    }

    // Verify / Query Transaction
    public class MonnifyVerifyResponseBody
    {
        [JsonPropertyName("transactionReference")]
        public string TransactionReference { get; set; }

        [JsonPropertyName("paymentReference")]
        public string PaymentReference { get; set; }

        [JsonPropertyName("amountPaid")]
        public decimal AmountPaid { get; set; }

        [JsonPropertyName("totalPayable")]
        public decimal TotalPayable { get; set; }

        [JsonPropertyName("settledAmount")]
        public decimal SettledAmount { get; set; }

        [JsonPropertyName("paymentStatus")]
        public string PaymentStatus { get; set; }

        [JsonPropertyName("paymentDescription")]
        public string PaymentDescription { get; set; }

        [JsonPropertyName("currencyCode")]
        public string CurrencyCode { get; set; }

        [JsonPropertyName("paidOn")]
        public string PaidOn { get; set; }

        [JsonPropertyName("customer")]
        public MonnifyCustomerDetails Customer { get; set; }
    }

    public class MonnifyCustomerDetails
    {
        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    public class MonnifyPaymentSource
    {
        [JsonPropertyName("accountName")]
        public string AccountName { get; set; }

        [JsonPropertyName("accountNumber")]
        public string AccountNumber { get; set; }

        [JsonPropertyName("bankCode")]
        public string BankCode { get; set; }

        [JsonPropertyName("amountPaid")]
        public decimal AmountPaid { get; set; }
    }
}
