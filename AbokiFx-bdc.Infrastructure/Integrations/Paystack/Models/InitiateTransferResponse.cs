using System.Text.Json.Serialization;

namespace AbokiFx_bdc.Infrastructure.Integrations.Paystack.Models
{
    public class InitiateTransferResponse
    {
        [JsonPropertyName("status")]
        public bool Status { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("data")]
        public InitiateTransferData Data { get; set; }
    }

    public class InitiateTransferData
    {
        [JsonPropertyName("reference")]
        public string Reference { get; set; }

        [JsonPropertyName("transfer_code")]
        public string TransferCode { get; set; }

        [JsonPropertyName("id")]
        public long Id { get; set; }
        
        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }
    }
}
