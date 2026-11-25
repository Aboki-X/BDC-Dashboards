using System.Text.Json.Serialization;

namespace AbokiFx_bdc.Infrastructure.Integrations.SudoAfrica.Models
{
    public class SudoBaseResponse<T>
    {
        [JsonPropertyName("statusCode")]
        public int StatusCode { get; set; }

        [JsonPropertyName("message")]
        public string Message { get; set; }

        [JsonPropertyName("data")]
        public T Data { get; set; }

        [JsonPropertyName("responseCode")]
        public string ResponseCode { get; set; }
    }

    // Customer Models
    public class SudoCreateCustomerRequest
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } = "individual"; // individual, company

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("phoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonPropertyName("emailAddress")]
        public string EmailAddress { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; } = "active";

        [JsonPropertyName("individual")]
        public SudoIndividual Individual { get; set; }

        [JsonPropertyName("billingAddress")]
        public SudoBillingAddress BillingAddress { get; set; }
    }

    public class SudoIndividual
    {
        [JsonPropertyName("firstName")]
        public string FirstName { get; set; }

        [JsonPropertyName("lastName")]
        public string LastName { get; set; }

        [JsonPropertyName("otherNames")]
        public string OtherNames { get; set; }

        [JsonPropertyName("dob")]
        public string Dob { get; set; } // YYYY/MM/DD or YYYY-MM-DD

        [JsonPropertyName("identity")]
        public SudoIdentity Identity { get; set; }
    }

    public class SudoIdentity
    {
        [JsonPropertyName("type")]
        public string Type { get; set; } // BVN, NIN, PASSPORT, etc.

        [JsonPropertyName("number")]
        public string Number { get; set; }
    }

    public class SudoBillingAddress
    {
        [JsonPropertyName("line1")]
        public string Line1 { get; set; }

        [JsonPropertyName("line2")]
        public string Line2 { get; set; }

        [JsonPropertyName("city")]
        public string City { get; set; }

        [JsonPropertyName("state")]
        public string State { get; set; }

        [JsonPropertyName("postalCode")]
        public string PostalCode { get; set; }

        [JsonPropertyName("country")]
        public string Country { get; set; } = "NG";
    }

    public class SudoCustomerResponse
    {
        [JsonPropertyName("_id")]
        public string Id { get; set; }

        [JsonPropertyName("business")]
        public string Business { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("name")]
        public string Name { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("isApproved")]
        public bool IsApproved { get; set; }

        [JsonPropertyName("phoneNumber")]
        public string PhoneNumber { get; set; }

        [JsonPropertyName("emailAddress")]
        public string EmailAddress { get; set; }

        [JsonPropertyName("individual")]
        public SudoIndividual Individual { get; set; }

        [JsonPropertyName("billingAddress")]
        public SudoBillingAddress BillingAddress { get; set; }

        [JsonPropertyName("createdAt")]
        public string CreatedAt { get; set; }
    }

    // Card Models
    public class SudoCreateCardRequest
    {
        [JsonPropertyName("customerId")]
        public string CustomerId { get; set; }

        [JsonPropertyName("fundingSourceId")]
        public string FundingSourceId { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; } = "virtual"; // virtual or physical

        [JsonPropertyName("brand")]
        public string Brand { get; set; } = "MasterCard"; // MasterCard, Visa, Verve, AfriGo

        [JsonPropertyName("currency")]
        public string Currency { get; set; } = "USD"; // USD or NGN

        [JsonPropertyName("issuerCountry")]
        public string IssuerCountry { get; set; } // USA or NGA

        [JsonPropertyName("status")]
        public string Status { get; set; } = "active";

        [JsonPropertyName("amount")]
        public decimal? Amount { get; set; }

        [JsonPropertyName("metadata")]
        public Dictionary<string, object> Metadata { get; set; }

        [JsonPropertyName("spendingControls")]
        public SudoSpendingControls SpendingControls { get; set; }
    }

    public class SudoSpendingControls
    {
        [JsonPropertyName("channels")]
        public SudoChannels Channels { get; set; }

        [JsonPropertyName("spendingLimits")]
        public List<SudoSpendingLimit> SpendingLimits { get; set; }
    }

    public class SudoChannels
    {
        [JsonPropertyName("atm")]
        public bool Atm { get; set; } = true;

        [JsonPropertyName("pos")]
        public bool Pos { get; set; } = true;

        [JsonPropertyName("web")]
        public bool Web { get; set; } = true;

        [JsonPropertyName("mobile")]
        public bool Mobile { get; set; } = true;
    }

    public class SudoSpendingLimit
    {
        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("interval")]
        public string Interval { get; set; } = "daily"; // daily, weekly, monthly, yearly
    }

    public class SudoCardResponse
    {
        [JsonPropertyName("_id")]
        public string Id { get; set; }

        [JsonPropertyName("business")]
        public string Business { get; set; }

        [JsonPropertyName("customer")]
        public object Customer { get; set; }

        [JsonPropertyName("account")]
        public string Account { get; set; }

        [JsonPropertyName("fundingSource")]
        public string FundingSource { get; set; }

        [JsonPropertyName("type")]
        public string Type { get; set; }

        [JsonPropertyName("brand")]
        public string Brand { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; }

        [JsonPropertyName("maskedPan")]
        public string MaskedPan { get; set; }

        [JsonPropertyName("expiryMonth")]
        public string ExpiryMonth { get; set; }

        [JsonPropertyName("expiryYear")]
        public string ExpiryYear { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("is2FAEnrolled")]
        public bool Is2FAEnrolled { get; set; }

        [JsonPropertyName("isDefaultPINChanged")]
        public bool IsDefaultPINChanged { get; set; }

        [JsonPropertyName("createdAt")]
        public string CreatedAt { get; set; }
    }

    public class SudoUpdateCardRequest
    {
        [JsonPropertyName("status")]
        public string Status { get; set; } // active, inactive, canceled

        [JsonPropertyName("cancellationReason")]
        public string CancellationReason { get; set; }

        [JsonPropertyName("spendingControls")]
        public SudoSpendingControls SpendingControls { get; set; }
    }

    public class SudoCardBalanceResponse
    {
        [JsonPropertyName("currentBalance")]
        public decimal CurrentBalance { get; set; }

        [JsonPropertyName("availableBalance")]
        public decimal AvailableBalance { get; set; }
    }

    public class SudoCardTokenResponse
    {
        [JsonPropertyName("token")]
        public string Token { get; set; }
    }

    // Account & Transfer Models
    public class SudoFundTransferRequest
    {
        [JsonPropertyName("debitAccountId")]
        public string DebitAccountId { get; set; }

        [JsonPropertyName("creditAccountId")]
        public string CreditAccountId { get; set; }

        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("narration")]
        public string Narration { get; set; }

        [JsonPropertyName("paymentReference")]
        public string PaymentReference { get; set; }
    }

    public class SudoFundTransferResponse
    {
        [JsonPropertyName("_id")]
        public string Id { get; set; }

        [JsonPropertyName("paymentReference")]
        public string PaymentReference { get; set; }

        [JsonPropertyName("amount")]
        public decimal Amount { get; set; }

        [JsonPropertyName("currency")]
        public string Currency { get; set; }

        [JsonPropertyName("status")]
        public string Status { get; set; }

        [JsonPropertyName("responseCode")]
        public string ResponseCode { get; set; }

        [JsonPropertyName("responseMessage")]
        public string ResponseMessage { get; set; }
    }

    public class SudoAccountBalanceResponse
    {
        [JsonPropertyName("currentBalance")]
        public decimal CurrentBalance { get; set; }

        [JsonPropertyName("availableBalance")]
        public decimal AvailableBalance { get; set; }
    }
}
