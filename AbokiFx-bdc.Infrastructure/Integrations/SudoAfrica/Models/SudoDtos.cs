using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Infrastructure.Integrations.SudoAfrica.Models
{
    public class SudoCustomerResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string? Business { get; set; }
        public string? Type { get; set; }
        public string Name { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public bool IsApproved { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class SudoCreateCustomerDto
    {
        public SudoCustomerType Type { get; set; }
        public string Name { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string EmailAddress { get; set; } = string.Empty;
        public Status Status { get; set; }
        public SudoIndividualDto? Individual { get; set; }
        public SudoBillingAddressDto? BillingAddress { get; set; }
    }

    public class SudoIndividualDto
    {
        public string FirstName { get; set; } = string.Empty;
        public string LastName { get; set; } = string.Empty;
        public string? OtherNames { get; set; }
        public string? Dob { get; set; }
        public SudoIdentityDto? Identity { get; set; }
    }

    public class SudoIdentityDto
    {
        public string Type { get; set; } = string.Empty;
        public string Number { get; set; } = string.Empty;
    }

    public class SudoBillingAddressDto
    {
        public string? Line1 { get; set; }
        public string? Line2 { get; set; }
        public string? City { get; set; }
        public string? State { get; set; }
        public string? PostalCode { get; set; }
        public string? Country { get; set; }
    }

    public class SudoCardResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string? Business { get; set; }
        public string? Customer { get; set; }
        public string? CustomerId { get; set; }
        public string? Account { get; set; }
        public string? FundingSource { get; set; }
        public string Brand { get; set; } = string.Empty;
        public string Type { get; set; } = string.Empty;
        public string Currency { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public string MaskedPan { get; set; } = string.Empty;
        public string ExpiryMonth { get; set; } = string.Empty;
        public string ExpiryYear { get; set; } = string.Empty;
        public bool Is2FAEnrolled { get; set; }
        public bool IsDefaultPINChanged { get; set; }
        public string? CreatedAt { get; set; }
    }

    public class SudoCreateCardDto
    {
        public string CustomerId { get; set; } = string.Empty;
        public string? FundingSourceId { get; set; }
        public string? Brand { get; set; }
        public string? Type { get; set; }
        public string Currency { get; set; } = "NGN";
        public string? IssuerCountry { get; set; }
        public Status Status { get; set; }
        public decimal Amount { get; set; }
        public Dictionary<string, object>? Metadata { get; set; }
    }

    public class SudoUpdateCardDto
    {
        public string Status { get; set; } = string.Empty;
    }

    public class SudoCardBalanceResponseDto
    {
        public decimal CurrentBalance { get; set; }
        public decimal AvailableBalance { get; set; }
        public decimal Balance { get; set; }
        public string Currency { get; set; } = string.Empty;
    }

    public class SudoCardTokenResponseDto
    {
        public string Token { get; set; } = string.Empty;
    }

    public class SudoFundTransferDto
    {
        public string DebitAccountId { get; set; } = string.Empty;
        public string CreditAccountId { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string PaymentReference { get; set; } = string.Empty;
        public string Narration { get; set; } = string.Empty;
    }

    public class SudoFundTransferResponseDto
    {
        public string Id { get; set; } = string.Empty;
        public string PaymentReference { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string Message { get; set; } = string.Empty;
        public string? ResponseCode { get; set; }
        public string? ResponseMessage { get; set; }
    }

    public class SudoAccountBalanceResponseDto
    {
        public decimal CurrentBalance { get; set; }
        public decimal AvailableBalance { get; set; }
    }
}
