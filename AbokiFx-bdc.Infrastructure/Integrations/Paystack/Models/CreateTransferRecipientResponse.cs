using System.Text.Json.Serialization;

namespace AbokiFx_bdc.Infrastructure.Integrations.Paystack.Models
{
    public class CreateTransferRecipientResponse
    {
        [JsonPropertyName("status")]
        public bool Status { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("data")]
        public TransferRecipientData Data { get; set; }
    }

    public class TransferRecipientData
    {
        [JsonPropertyName("recipient_code")]
        public string RecipientCode { get; set; }
        
        [JsonPropertyName("details")]
        public TransferRecipientDetails Details { get; set; }
        
        [JsonPropertyName("type")]
        public string Type { get; set; }
    }

    public class TransferRecipientDetails
    {
        [JsonPropertyName("account_number")]
        public string AccountNumber { get; set; }

        [JsonPropertyName("account_name")]
        public string AccountName { get; set; }

        [JsonPropertyName("bank_code")]
        public string BankCode { get; set; }

        [JsonPropertyName("bank_name")]
        public string BankName { get; set; }
    }
}
