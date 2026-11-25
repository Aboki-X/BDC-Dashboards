using System.Text.Json.Serialization;

namespace AbokiFx_bdc.Infrastructure.Integrations.Flutterwave.Models
{
    public class FlutterwaveBaseResponse
    {
        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }
    }

    // Initialize Payment
    public class InitializePaymentRequest
    {
        [JsonPropertyName("tx_ref")]
        public string TxRef { get; set; }

        [JsonPropertyName("amount")]
        public string Amount { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; }

        [JsonPropertyName("redirect_url")]
        public string RedirectUrl { get; set; }

        [JsonPropertyName("customer")]
        public Customer Customer { get; set; }
    }

    public class Customer
    {
        [JsonPropertyName("email")]
        public string Email { get; set; }
    }

    public class InitializePaymentResponse : FlutterwaveBaseResponse
    {
        [JsonPropertyName("data")]
        public InitializePaymentData Data { get; set; }
    }

    public class InitializePaymentData
    {
        [JsonPropertyName("link")]
        public string Link { get; set; }
    }

    // Verify Payment
    public class VerifyPaymentResponse : FlutterwaveBaseResponse
    {
        [JsonPropertyName("data")]
        public VerifyPaymentData Data { get; set; }
    }

    public class VerifyPaymentData
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("tx_ref")]
        public string TxRef { get; set; }

        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("customer")]
        public Customer Customer { get; set; }
    }

    // Banks
    public class BankListResponse : FlutterwaveBaseResponse
    {
        [JsonPropertyName("data")]
        public List<BankData> Data { get; set; }
    }

    public class BankData
    {
        [JsonPropertyName("id")]
        public int Id { get; set; }

        [JsonPropertyName("code")]
        public string Code { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }
    }

    // Resolve Account
    public class ResolveAccountRequest
    {
        [JsonPropertyName("account_number")]
        public string AccountNumber { get; set; }

        [JsonPropertyName("account_bank")]
        public string AccountBank { get; set; }
    }

    public class ResolveAccountResponse : FlutterwaveBaseResponse
    {
        [JsonPropertyName("data")]
        public ResolveAccountData Data { get; set; }
    }

    public class ResolveAccountData
    {
        [JsonPropertyName("account_number")]
        public string AccountNumber { get; set; }

        [JsonPropertyName("account_name")]
        public string AccountName { get; set; }
    }

    // Transfers
    public class InitiateTransferRequest
    {
        [JsonPropertyName("account_bank")]
        public string AccountBank { get; set; }

        [JsonPropertyName("account_number")]
        public string AccountNumber { get; set; }

        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("narration")]
        public string Narration { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; }

        [JsonPropertyName("reference")]
        public string Reference { get; set; }

        [JsonPropertyName("debit_currency")]
        public string DebitCurrency { get; set; }
    }

    public class InitiateTransferResponse : FlutterwaveBaseResponse
    {
        [JsonPropertyName("data")]
        public InitiateTransferData Data { get; set; }
    }

    public class InitiateTransferData
    {
        [JsonPropertyName("id")]
        public long Id { get; set; }

        [JsonPropertyName("reference")]
        public string Reference { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }
    }
}
