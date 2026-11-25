using System.Text.Json.Serialization;

namespace AbokiFx_bdc.Infrastructure.Integrations.Paystack.Models
{
    public class CreateTransferRecipientRequest
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "nuban";

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("account_number")]
        public string AccountNumber { get; set; }

        [JsonPropertyName("bank_code")]
        public string BankCode { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; } = "NGN";
    }
}
