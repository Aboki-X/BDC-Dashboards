namespace AbokiFx_bdc.Application.Dto
{
    // ─── Payment Response DTOs ───────────────────────────────────────────────────

    public class InitializePaymentResponseDto
    {
        public string AuthorizationUrl { get; set; } = string.Empty;
        public string AccessCode { get; set; } = string.Empty;
        public string Reference { get; set; } = string.Empty;
    }

    public class VerifyPaymentResponseDto
    {
        public string Reference { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string Currency { get; set; } = string.Empty;
        public string Channel { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PaidAt { get; set; }
        public string? AuthorizationCode { get; set; }
        public string? CardBrand { get; set; }
        public string? Last4 { get; set; }
    }

    public class AccountValidationResponseDto
    {
        public string AccountNumber { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public long BankId { get; set; }
    }

    public class BankDto
    {
        public int Id { get; set; }
        public string Code { get; set; } = string.Empty;
        public string Name { get; set; } = string.Empty;
        public string? Longcode { get; set; }
        public string? Gateway { get; set; }
        public bool PayWithBank { get; set; }
        public bool SupportsTransfer { get; set; }
        public bool IsDeleted { get; set; }
        public string? Country { get; set; }
        public string? Currency { get; set; }
        public string? Type { get; set; }
        public bool Active { get; set; }
    }

    public class CreateTransferRecipientResponseDto
    {
        public string RecipientCode { get; set; } = string.Empty;
        public string AccountName { get; set; } = string.Empty;
        public string AccountNumber { get; set; } = string.Empty;
        public string BankCode { get; set; } = string.Empty;
        public string? BankName { get; set; }
    }

    public class InitiateTransferResponseDto
    {
        public string Reference { get; set; } = string.Empty;
        public string Status { get; set; } = string.Empty;
        public decimal Amount { get; set; }
        public string TransferCode { get; set; } = string.Empty;
    }

    // ─── Exchange Rate DTOs ──────────────────────────────────────────────────────

    public class ExchangeRateDto
    {
        public string BaseCurrency { get; set; } = string.Empty;
        public string TargetCurrency { get; set; } = string.Empty;
        public decimal Rate { get; set; }
        public DateTime Timestamp { get; set; }
    }

    // ─── Shared BaseResponse wrapper (used by Qore services) ────────────────────

    public class BaseResponse<T>
    {
        public bool IsSuccess { get; set; }
        public string Message { get; set; } = string.Empty;
        public T? Data { get; set; }
        public int Code { get; set; }

        public BaseResponse<T> CreateResponse(string message, bool isSuccess, T? data = default, int code = 200)
        {
            Message = message;
            IsSuccess = isSuccess;
            Data = data;
            Code = code;
            return this;
        }
    }
}
