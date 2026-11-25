using System.Text.Json.Serialization;

namespace AbokiFx_bdc.Infrastructure.Integrations.Paystack.Models
{
    public class InitiateTransferRequest
    {
        [JsonPropertyName("source")]
        public string Source { get; set; } = "balance";

        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("reference")]
        public string Reference { get; set; }

        [JsonPropertyName("recipient")]
        public string Recipient { get; set; }

        [JsonPropertyName("reason")]
        public string Reason { get; set; }
    }
}
