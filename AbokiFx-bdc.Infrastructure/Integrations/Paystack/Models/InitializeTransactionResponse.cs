using System.Text.Json.Serialization;

namespace AbokiFx_bdc.Infrastructure.Integrations.Paystack.Models
{
    public class InitializeTransactionResponse
    {
        [JsonPropertyName("status")]
        public bool Status { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("data")]
        public InitializeTransactionData Data { get; set; }
    }

    public class InitializeTransactionData
    {
        [JsonPropertyName("authorization_url")]
        public string AuthorizationUrl { get; set; }

        [JsonPropertyName("access_code")]
        public string AccessCode { get; set; }

        [JsonPropertyName("reference")]
        public string Reference { get; set; }
    }
}
