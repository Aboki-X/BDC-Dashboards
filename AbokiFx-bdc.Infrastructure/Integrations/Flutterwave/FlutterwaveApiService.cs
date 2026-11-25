using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Infrastructure.Integrations.Flutterwave.Contracts;
using AbokiFx_bdc.Infrastructure.Integrations.Flutterwave.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AbokiFx_bdc.Infrastructure.Integrations.Flutterwave
{
    public class FlutterwaveApiService : IFlutterwaveApiService
    {
        private readonly IFlutterwaveApi _flutterwaveApi;
        private readonly ILogger<FlutterwaveApiService> _logger;
        private readonly IConfiguration _configuration;

        public FlutterwaveApiService(IFlutterwaveApi flutterwaveApi, ILogger<FlutterwaveApiService> logger, IConfiguration configuration)
        {
            _flutterwaveApi = flutterwaveApi;
            _logger = logger;
            _configuration = configuration;
            _flutterwaveApi.Authorization = $"Bearer {_configuration["FlutterwaveSettings:SecretKey"]}";
        }

        public bool ValidateWebhookSignature(string signatureHeader)
        {
            var expectedSignature = _configuration["FlutterwaveSettings:WebhookSecretHash"];
            if (string.IsNullOrEmpty(expectedSignature))
            {
                // If not configured, we allow it to pass or fail depending on security posture. Let's assume it should fail.
                _logger.LogWarning("FlutterwaveSettings:WebhookSecretHash is not configured.");
                return false;
            }

            return signatureHeader == expectedSignature;
        }

        public async Task<ResponseDto<InitializePaymentResponseDto>> InitializePayment(string email, decimal amount, string currency, string walletId, string callbackUrl)
        {
            try
            {
                var request = new InitializePaymentRequest
                {
                    TxRef = Guid.NewGuid().ToString(),
                    Amount = amount.ToString(),
                    Currency = currency,
                    RedirectUrl = callbackUrl,
                    Customer = new Customer { Email = email }
                };

                var response = await _flutterwaveApi.InitializePaymentAsync(request);

                if (response.Status == "success" && response.Data != null)
                {
                    var result = new InitializePaymentResponseDto
                    {
                        AuthorizationUrl = response.Data.Link,
                        AccessCode = "", // Flutterwave doesn't use access codes like Paystack
                        Reference = request.TxRef
                    };

                    return ResponseDto<InitializePaymentResponseDto>.Success(result, "Payment initialized");
                }

                return new ResponseDto<InitializePaymentResponseDto> { Code = 400, Message = response.Message ?? "Failed to initialize payment" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initializing Flutterwave payment");
                return new ResponseDto<InitializePaymentResponseDto> { Code = 500, Message = "An error occurred while communicating with payment gateway." };
            }
        }

        public async Task<ResponseDto<VerifyPaymentResponseDto>> VerifyPayment(string reference)
        {
            try
            {
                var response = await _flutterwaveApi.VerifyPaymentAsync(reference);

                if (response.Status == "success" && response.Data != null)
                {
                    var result = new VerifyPaymentResponseDto
                    {
                        Amount = response.Data.Amount,
                        Currency = response.Data.Currency,
                        Reference = response.Data.TxRef,
                        Status = response.Data.Status
                    };

                    return ResponseDto<VerifyPaymentResponseDto>.Success(result, "Payment verified");
                }

                return new ResponseDto<VerifyPaymentResponseDto> { Code = 400, Message = response.Message ?? "Failed to verify payment" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error verifying Flutterwave payment");
                return new ResponseDto<VerifyPaymentResponseDto> { Code = 500, Message = "An error occurred while communicating with payment gateway." };
            }
        }

        public async Task<ResponseDto<List<BankDto>>> GetBanks(string country = "NG")
        {
            try
            {
                var response = await _flutterwaveApi.GetBanksAsync(country);

                if (response.Status == "success" && response.Data != null)
                {
                    var result = response.Data.Select(b => new BankDto
                    {
                        Name = b.Name,
                        Code = b.Code
                    }).ToList();

                    return ResponseDto<List<BankDto>>.Success(result, "Banks retrieved");
                }

                return new ResponseDto<List<BankDto>> { Code = 400, Message = response.Message ?? "Failed to retrieve banks" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error retrieving banks from Flutterwave");
                return new ResponseDto<List<BankDto>> { Code = 500, Message = "An error occurred while communicating with payment gateway." };
            }
        }

        public async Task<ResponseDto<AccountValidationResponseDto>> ResolveAccount(string accountNumber, string bankCode)
        {
            try
            {
                var request = new ResolveAccountRequest
                {
                    AccountNumber = accountNumber,
                    AccountBank = bankCode
                };

                var response = await _flutterwaveApi.ResolveAccountAsync(request);

                if (response.Status == "success" && response.Data != null)
                {
                    var result = new AccountValidationResponseDto
                    {
                        AccountNumber = response.Data.AccountNumber,
                        AccountName = response.Data.AccountName,
                        BankId = 0 // Flutterwave doesn't return BankId like Paystack does
                    };

                    return ResponseDto<AccountValidationResponseDto>.Success(result, "Account resolved");
                }

                return new ResponseDto<AccountValidationResponseDto> { Code = 400, Message = response.Message ?? "Failed to resolve account" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error resolving account from Flutterwave");
                return new ResponseDto<AccountValidationResponseDto> { Code = 500, Message = "An error occurred while communicating with payment gateway." };
            }
        }

        public Task<ResponseDto<CreateTransferRecipientResponseDto>> CreateTransferRecipient(string name, string accountNumber, string bankCode, string currency = "NGN")
        {
            // Flutterwave doesn't require a separate transfer recipient creation step.
            // We just format the 'recipientCode' as accountBank|accountNumber to pass it to InitiateTransfer
            var recipientCode = $"{bankCode}|{accountNumber}";
            
            var result = new CreateTransferRecipientResponseDto
            {
                RecipientCode = recipientCode
            };

            return Task.FromResult(ResponseDto<CreateTransferRecipientResponseDto>.Success(result, "Recipient prepared"));
        }

        public async Task<ResponseDto<InitiateTransferResponseDto>> InitiateTransfer(decimal amount, string recipientCode, string reason)
        {
            try
            {
                // Extract bankCode and accountNumber from the recipientCode we created above
                var parts = recipientCode.Split('|');
                if (parts.Length != 2)
                    return new ResponseDto<InitiateTransferResponseDto> { Code = 400, Message = "Invalid recipient code format" };

                var accountBank = parts[0];
                var accountNumber = parts[1];

                var request = new InitiateTransferRequest
                {
                    AccountBank = accountBank,
                    AccountNumber = accountNumber,
                    Amount = amount,
                    Narration = reason,
                    Currency = "NGN",
                    DebitCurrency = "NGN",
                    Reference = $"trf-{Guid.NewGuid()}"
                };

                var response = await _flutterwaveApi.InitiateTransferAsync(request);

                if (response.Status == "success" && response.Data != null)
                {
                    var result = new InitiateTransferResponseDto
                    {
                        Reference = response.Data.Reference,
                        TransferCode = response.Data.Id.ToString(), // ID returned by FW
                        Status = response.Data.Status
                    };

                    return ResponseDto<InitiateTransferResponseDto>.Success(result, "Transfer initiated");
                }

                return new ResponseDto<InitiateTransferResponseDto> { Code = 400, Message = response.Message ?? "Failed to initiate transfer" };
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error initiating Flutterwave transfer");
                return new ResponseDto<InitiateTransferResponseDto> { Code = 500, Message = "An error occurred while communicating with payment gateway." };
            }
        }
    }
}
