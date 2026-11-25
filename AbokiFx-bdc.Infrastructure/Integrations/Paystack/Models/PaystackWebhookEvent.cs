using System.Text.Json.Serialization;

namespace AbokiFx_bdc.Infrastructure.Integrations.Paystack.Models
{
    public class PaystackWebhookEvent
    {
        [JsonPropertyName("event")]
        public string Event { get; set; }

        [JsonPropertyName("data")]
        public PaystackWebhookData Data { get; set; }
    }

    public class PaystackWebhookData
    {
        [JsonPropertyName("reference")]
        public string Reference { get; set; }

        [JsonPropertyName("amount")]
        public int Amount { get; set; } // in kobo

        [JsonPropertyName("currency")]
        public string Currency { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("gateway_response")]
        public string GatewayResponse { get; set; }

        [JsonPropertyName("channel")]
        public string Channel { get; set; }

        [JsonPropertyName("metadata")]
        public PaystackMetadata Metadata { get; set; }

        [JsonPropertyName("customer")]
        public PaystackCustomer Customer { get; set; }
    }

    public class PaystackMetadata
    {
        [JsonPropertyName("wallet_id")]
        public string WalletId { get; set; }
    }

    public class PaystackCustomer
    {
        [JsonPropertyName("email")]
        public string Email { get; set; }

        [JsonPropertyName("customer_code")]
        public string CustomerCode { get; set; }
    }
}
