using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Infrastructure.Integrations.Paystack.Contracts;
using AbokiFx_bdc.Infrastructure.Integrations.Paystack.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Security.Cryptography;
using System.Text;
using TechArt;

namespace AbokiFx_bdc.Infrastructure.Integrations.Paystack
{
    public class PaystackApiService(
        IPaystackApi paystackApi,
        IConfiguration configuration,
        ILogger<PaystackApiService> logger) : IPaystackApiService
    {
        public async Task<ResponseDto<InitializePaymentResponseDto>> InitializePayment(
            string email, decimal amount, string currency, string walletId, string callbackUrl)
        {
            try
            {
                var reference = "".GenerateRef();
                var amountInKobo = (int)(amount * 100);

                var request = new InitializeTransactionRequest
                {
                    Amount = amountInKobo,
                    Email = email,
                    Reference = reference,
                    Currency = currency ?? "NGN",
                    CallbackUrl = callbackUrl,
                    Metadata = new Dictionary<string, string>
                    {
                        { "wallet_id", walletId }
                    }
                };

                var response = await paystackApi.InitializeTransaction(request);

                if (!response.Status || response.Data == null)
                {
                    logger.LogError("Paystack initialization failed: {Message}", response.Message);
                    return ResponseDto<InitializePaymentResponseDto>.Fail(
                        response.Message ?? "Failed to initialize payment", 502);
                }

                var result = new InitializePaymentResponseDto
                {
                    AuthorizationUrl = response.Data.AuthorizationUrl,
                    AccessCode = response.Data.AccessCode,
                    Reference = response.Data.Reference
                };

                return ResponseDto<InitializePaymentResponseDto>.Success(result, "Payment initialized successfully");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error initializing Paystack payment");
                return ResponseDto<InitializePaymentResponseDto>.Fail(
                    "An error occurred while initializing payment. Please try again later.", 500);
            }
        }

        public async Task<ResponseDto<VerifyPaymentResponseDto>> VerifyPayment(string reference)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(reference))
                    return ResponseDto<VerifyPaymentResponseDto>.Fail("Reference is required.", 400);

                var response = await paystackApi.VerifyTransaction(reference);

                if (!response.Status || response.Data == null)
                {
                    logger.LogError("Paystack verification failed: {Message}", response.Message);
                    return ResponseDto<VerifyPaymentResponseDto>.Fail(
                        response.Message ?? "Failed to verify payment", 502);
                }

                var result = new VerifyPaymentResponseDto
                {
                    Reference = response.Data.Reference,
                    Amount = response.Data.Amount / 100m, // Convert from kobo to major unit
                    Currency = response.Data.Currency,
                    Status = response.Data.Status,
                    Email = response.Data.Customer?.Email,
                    PaidAt = response.Data.PaidAt,
                    AuthorizationCode = response.Data.Authorization?.AuthorizationCode,
                    CardBrand = response.Data.Authorization?.Brand,
                    Last4 = response.Data.Authorization?.Last4
                };

                return ResponseDto<VerifyPaymentResponseDto>.Success(result, "Payment verified successfully");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error verifying Paystack payment: {Reference}", reference);
                return ResponseDto<VerifyPaymentResponseDto>.Fail(
                    "An error occurred while verifying payment. Please try again later.", 500);
            }
        }

        public bool ValidateWebhookSignature(string payload, string signature)
        {
            var secretKey = configuration.GetValue<string>("PaystackSettings:SecretKey");
            if (string.IsNullOrWhiteSpace(secretKey))
            {
                logger.LogError("Paystack secret key is not configured for webhook validation.");
                return false;
            }

            var keyBytes = Encoding.UTF8.GetBytes(secretKey);
            var payloadBytes = Encoding.UTF8.GetBytes(payload);

            using var hmac = new HMACSHA512(keyBytes);
            var computedHash = hmac.ComputeHash(payloadBytes);
            var computedSignature = BitConverter.ToString(computedHash).Replace("-", "").ToLowerInvariant();

            return string.Equals(computedSignature, signature, StringComparison.OrdinalIgnoreCase);
        }

        public async Task<ResponseDto<AccountValidationResponseDto>> ResolveAccount(string accountNumber, string bankCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(accountNumber) || string.IsNullOrWhiteSpace(bankCode))
                    return ResponseDto<AccountValidationResponseDto>.Fail("Account number and bank code are required.", 400);

                var response = await paystackApi.ResolveAccount(accountNumber, bankCode);

                if (!response.Status || response.Data == null)
                {
                    logger.LogError("Paystack account resolution failed: {Message}", response.Message);
                    return ResponseDto<AccountValidationResponseDto>.Fail(
                        response.Message ?? "Failed to resolve account", 502);
                }

                var result = new AccountValidationResponseDto
                {
                    AccountNumber = response.Data.AccountNumber,
                    AccountName = response.Data.AccountName,
                    BankId = response.Data.BankId
                };

                return ResponseDto<AccountValidationResponseDto>.Success(result, "Account resolved successfully");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error resolving account - AccountNumber: {AccountNumber}, BankCode: {BankCode}",
                    accountNumber, bankCode);
                return ResponseDto<AccountValidationResponseDto>.Fail(
                    "An error occurred while resolving account. Please try again later.", 500);
            }
        }



        public async Task<ResponseDto<List<BankDto>>> GetBanks(string country = "NG")
        {
            try
            {
                if (string.IsNullOrWhiteSpace(country))
                    country = "NG";

                var response = await paystackApi.GetBanks(country);

                if (!response.Status || response.Data == null)
                {
                    logger.LogError("Paystack bank list fetch failed: {Message}", response.Message);
                    return ResponseDto<List<BankDto>>.Fail(
                        response.Message ?? "Failed to fetch banks", 502);
                }

                var banks = response.Data
                    .Where(b => !b.IsDeleted && b.Active)
                    .Select(b => new BankDto
                    {
                        Id = b.Id,
                        Name = b.Name,
                        Code = b.Code,
                        Longcode = b.Longcode,
                        Gateway = b.Gateway,
                        PayWithBank = b.PayWithBank,
                        SupportsTransfer = b.SupportsTransfer,
                        IsDeleted = b.IsDeleted,
                        Country = b.Country,
                        Currency = b.Currency,
                        Type = b.Type,
                        Active = b.Active
                    })
                    .OrderBy(b => b.Name)
                    .ToList();

                return ResponseDto<List<BankDto>>.Success(banks, $"Retrieved {banks.Count} banks successfully");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error fetching Paystack banks");
                return ResponseDto<List<BankDto>>.Fail(
                    "An error occurred while fetching banks. Please try again later.", 500);
            }
        }

        public async Task<ResponseDto<CreateTransferRecipientResponseDto>> CreateTransferRecipient(string name, string accountNumber, string bankCode, string currency = "NGN")
        {
            try
            {
                var request = new CreateTransferRecipientRequest
                {
                    Name = name,
                    AccountNumber = accountNumber,
                    BankCode = bankCode,
                    Currency = currency
                };
                
                var response = await paystackApi.CreateTransferRecipient(request);

                if (!response.Status || response.Data == null)
                {
                    logger.LogError("Paystack create transfer recipient failed: {Message}", response.Message);
                    return ResponseDto<CreateTransferRecipientResponseDto>.Fail(
                        response.Message ?? "Failed to create transfer recipient", 502);
                }

                var result = new CreateTransferRecipientResponseDto
                {
                    RecipientCode = response.Data.RecipientCode,
                    AccountNumber = response.Data.Details.AccountNumber,
                    AccountName = response.Data.Details.AccountName,
                    BankCode = response.Data.Details.BankCode,
                    BankName = response.Data.Details.BankName
                };

                return ResponseDto<CreateTransferRecipientResponseDto>.Success(result, "Transfer recipient created successfully");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating Paystack transfer recipient");
                return ResponseDto<CreateTransferRecipientResponseDto>.Fail(
                    "An error occurred while creating transfer recipient. Please try again later.", 500);
            }
        }

        public async Task<ResponseDto<InitiateTransferResponseDto>> InitiateTransfer(decimal amount, string recipientCode, string reason)
        {
            try
            {
                var amountInKobo = (int)(amount * 100);
                
                var request = new InitiateTransferRequest
                {
                    Source = "balance",
                    Amount = amountInKobo,
                    Reference = "".GenerateRef(),
                    Recipient = recipientCode,
                    Reason = reason
                };

                var response = await paystackApi.InitiateTransfer(request);

                if (!response.Status || response.Data == null)
                {
                    logger.LogError("Paystack initiate transfer failed: {Message}", response.Message);
                    return ResponseDto<InitiateTransferResponseDto>.Fail(
                        response.Message ?? "Failed to initiate transfer", 502);
                }

                var result = new InitiateTransferResponseDto
                {
                    Reference = response.Data.Reference,
                    TransferCode = response.Data.TransferCode,
                    Amount = response.Data.Amount / 100m,
                    Status = response.Data.Status
                };

                return ResponseDto<InitiateTransferResponseDto>.Success(result, "Transfer initiated successfully");
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error initiating Paystack transfer");
                return ResponseDto<InitiateTransferResponseDto>.Fail(
                    "An error occurred while initiating transfer. Please try again later.", 500);
            }
        }
    }
}
