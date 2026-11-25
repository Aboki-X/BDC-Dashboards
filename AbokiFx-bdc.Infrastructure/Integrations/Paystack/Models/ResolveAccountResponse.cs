using System.Text.Json.Serialization;

namespace AbokiFx_bdc.Infrastructure.Integrations.Paystack.Models
{
    public class ResolveAccountResponse
    {
        [JsonPropertyName("status")]
        public bool Status { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("data")]
        public ResolveAccountData Data { get; set; }
    }

    public class ResolveAccountData
    {
        [JsonPropertyName("account_number")]
        public string AccountNumber { get; set; }

        [JsonPropertyName("account_name")]
        public string AccountName { get; set; }

        [JsonPropertyName("bank_id")]
        public long BankId { get; set; }
    }
}
