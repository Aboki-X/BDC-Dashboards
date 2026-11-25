using System;
using System.Collections.Generic;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Infrastructure.Integrations.Monnify.Contracts;
using AbokiFx_bdc.Infrastructure.Integrations.Monnify.Models;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using TechArt;

namespace AbokiFx_bdc.Infrastructure.Integrations.Monnify
{
    public class MonnifyApiService(IMonnifyApi monnifyApi, IConfiguration configuration, ILogger<MonnifyApiService> logger) : IMonnifyApiService
    {
        // ─── Create NGN Wallet ───────────────────────────────────────────────────

        public async Task<ResponseDto<WalletResponseDto>> CreateNgnWalletAsync(string walletReference,string customerName,string customerEmail,string bvn = null,string bvnDateOfBirth = null)
        {
            try
            {
                var request = new MonnifyCreateWalletRequest
                {
                    WalletReference = walletReference,
                    WalletName      = customerName,
                    CustomerEmail   = customerEmail,
                    CustomerName    = customerName,
                    BvnDetails      = string.IsNullOrWhiteSpace(bvn)
                        ? null
                        : new MonnifyBvnDetails { Bvn = bvn, BvnDateOfBirth = bvnDateOfBirth }
                };

                var response = await monnifyApi.CreateWalletAsync(request);

                if (response?.RequestSuccessful == true && response.ResponseBody != null)
                {
                    var body   = response.ResponseBody;
                    var result = new WalletResponseDto
                    {
                        WalletReference = body.WalletReference,
                        AccountNumber   = body.AccountNumber,
                        AccountName     = body.AccountName,
                        BankName        = body.BankName,
                        Provider        = "Monnify"
                    };
                    return ResponseDto<WalletResponseDto>.Success(result, "NGN wallet created successfully via Monnify");
                }

                logger.LogError("Monnify create wallet failed: {Message}", response?.ResponseMessage);
                return ResponseDto<WalletResponseDto>.Fail(response?.ResponseMessage ?? "Failed to create Monnify wallet", 502);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating Monnify wallet");
                return ResponseDto<WalletResponseDto>.Fail("An error occurred while creating the Monnify wallet.", 500);
            }
        }

        // ─── Account Name Enquiry ────────────────────────────────────────────────

        public async Task<ResponseDto<AccountValidationResponseDto>> ResolveAccountAsync(string accountNumber, string bankCode)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(accountNumber) || string.IsNullOrWhiteSpace(bankCode))
                    return ResponseDto<AccountValidationResponseDto>.Fail("Account number and bank code are required.", 400);

                var response = await monnifyApi.ValidateAccountAsync(accountNumber, bankCode);

                if (response?.RequestSuccessful == true && response.ResponseBody != null)
                {
                    var body   = response.ResponseBody;
                    var result = new AccountValidationResponseDto
                    {
                        AccountNumber = body.AccountNumber,
                        AccountName   = body.AccountName,
                        BankId        = 0
                    };
                    return ResponseDto<AccountValidationResponseDto>.Success(result, "Account resolved successfully");
                }

                logger.LogError("Monnify account validation failed: {Message}", response?.ResponseMessage);
                return ResponseDto<AccountValidationResponseDto>.Fail(response?.ResponseMessage ?? "Failed to resolve account", 502);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error resolving account via Monnify");
                return ResponseDto<AccountValidationResponseDto>.Fail("An error occurred while resolving the account.", 500);
            }
        }

        // ─── Get Banks ───────────────────────────────────────────────────────────

        public async Task<ResponseDto<List<BankDto>>> GetBanksAsync()
        {
            try
            {
                var response = await monnifyApi.GetBanksAsync();

                if (response?.RequestSuccessful == true && response.ResponseBody != null)
                {
                    var banks = new List<BankDto>();
                    foreach (var b in response.ResponseBody)
                        banks.Add(new BankDto { Name = b.Name, Code = b.Code });

                    return ResponseDto<List<BankDto>>.Success(banks, $"Retrieved {banks.Count} banks");
                }

                logger.LogError("Monnify bank list fetch failed: {Message}", response?.ResponseMessage);
                return ResponseDto<List<BankDto>>.Fail(response?.ResponseMessage ?? "Failed to fetch banks", 502);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error fetching bank list from Monnify");
                return ResponseDto<List<BankDto>>.Fail("An error occurred while fetching banks.", 500);
            }
        }

        // ─── Initialize Payment ──────────────────────────────────────────────────

        public async Task<ResponseDto<InitializePaymentResponseDto>> InitializePaymentAsync(
            string email,
            string customerName,
            decimal amount,
            string walletId,
            string paymentReference,
            string callbackUrl,
            string contractCode)
        {
            try
            {
                var reference = string.IsNullOrWhiteSpace(paymentReference)
                    ? "".GenerateRef()
                    : paymentReference;

                var request = new MonnifyInitTransactionRequest
                {
                    Amount             = amount,
                    CustomerName       = customerName,
                    CustomerEmail      = email,
                    PaymentReference   = reference,
                    PaymentDescription = $"Wallet funding for {walletId}",
                    CurrencyCode       = "NGN",
                    ContractCode       = contractCode,
                    RedirectUrl        = callbackUrl,
                    Metadata           = new System.Collections.Generic.Dictionary<string, string>
                    {
                        { "wallet_id", walletId }
                    }
                };

                var response = await monnifyApi.InitializeTransactionAsync(request);

                if (response?.RequestSuccessful == true && response.ResponseBody != null)
                {
                    var body   = response.ResponseBody;
                    var result = new InitializePaymentResponseDto
                    {
                        AuthorizationUrl = body.CheckoutUrl,
                        AccessCode       = body.TransactionReference,
                        Reference        = body.PaymentReference
                    };
                    return ResponseDto<InitializePaymentResponseDto>.Success(result, "Payment initialized successfully");
                }

                logger.LogError("Monnify initialize transaction failed: {Message}", response?.ResponseMessage);
                return ResponseDto<InitializePaymentResponseDto>.Fail(response?.ResponseMessage ?? "Failed to initialize payment", 502);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error initializing Monnify payment");
                return ResponseDto<InitializePaymentResponseDto>.Fail("An error occurred while initializing payment.", 500);
            }
        }

        // ─── Verify Payment ──────────────────────────────────────────────────────

        public async Task<ResponseDto<VerifyPaymentResponseDto>> VerifyPaymentAsync(string transactionReference)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(transactionReference))
                    return ResponseDto<VerifyPaymentResponseDto>.Fail("Transaction reference is required.", 400);

                var response = await monnifyApi.VerifyTransactionAsync(transactionReference);

                if (response?.RequestSuccessful == true && response.ResponseBody != null)
                    return ResponseDto<VerifyPaymentResponseDto>.Success(
                        MapVerifyBody(response.ResponseBody), "Payment verified");

                logger.LogError("Monnify verify transaction failed: {Message}", response?.ResponseMessage);
                return ResponseDto<VerifyPaymentResponseDto>.Fail(response?.ResponseMessage ?? "Failed to verify payment", 502);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error verifying Monnify payment: {Reference}", transactionReference);
                return ResponseDto<VerifyPaymentResponseDto>.Fail("An error occurred while verifying payment.", 500);
            }
        }

        public async Task<ResponseDto<VerifyPaymentResponseDto>> QueryPaymentByReferenceAsync(string paymentReference)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(paymentReference))
                    return ResponseDto<VerifyPaymentResponseDto>.Fail("Payment reference is required.", 400);

                var response = await monnifyApi.QueryTransactionAsync(paymentReference);

                if (response?.RequestSuccessful == true && response.ResponseBody != null)
                    return ResponseDto<VerifyPaymentResponseDto>.Success(
                        MapVerifyBody(response.ResponseBody), "Payment queried successfully");

                logger.LogError("Monnify query transaction failed: {Message}", response?.ResponseMessage);
                return ResponseDto<VerifyPaymentResponseDto>.Fail(response?.ResponseMessage ?? "Failed to query payment", 502);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error querying Monnify payment: {Reference}", paymentReference);
                return ResponseDto<VerifyPaymentResponseDto>.Fail("An error occurred while querying payment.", 500);
            }
        }

        // ─── Initiate Transfer (Disbursement) ────────────────────────────────────

        public async Task<ResponseDto<InitiateTransferResponseDto>> InitiateTransferAsync(
            decimal amount,
            string destinationAccountNumber,
            string destinationBankCode,
            string destinationAccountName,
            string narration,
            string reference,
            string sourceAccountNumber = null)
        {
            try
            {
                var merchantAccountNumber = sourceAccountNumber
                    ?? configuration["MonnifySettings:SourceAccountNumber"];

                if (string.IsNullOrWhiteSpace(merchantAccountNumber))
                {
                    logger.LogError("Monnify source account number is not configured.");
                    return ResponseDto<InitiateTransferResponseDto>.Fail("Source account number is not configured.", 500);
                }

                var request = new MonnifyDisbursementRequest
                {
                    Amount                    = amount,
                    Reference                 = string.IsNullOrWhiteSpace(reference) ? "".GenerateRef() : reference,
                    Narration                 = narration,
                    DestinationBankCode       = destinationBankCode,
                    DestinationAccountNumber  = destinationAccountNumber,
                    DestinationAccountName    = destinationAccountName,
                    Currency                  = "NGN",
                    SourceAccountNumber       = merchantAccountNumber,
                    Async                     = false
                };

                var response = await monnifyApi.InitiateTransferAsync(request);

                if (response?.RequestSuccessful == true && response.ResponseBody != null)
                {
                    var body   = response.ResponseBody;
                    var result = new InitiateTransferResponseDto
                    {
                        Reference    = body.Reference,
                        TransferCode = body.TransactionReference ?? body.Reference,
                        Amount       = body.Amount,
                        Status       = body.Status
                    };
                    return ResponseDto<InitiateTransferResponseDto>.Success(result, "Transfer initiated successfully");
                }

                logger.LogError("Monnify initiate transfer failed: {Message}", response?.ResponseMessage);
                return ResponseDto<InitiateTransferResponseDto>.Fail(response?.ResponseMessage ?? "Failed to initiate transfer", 502);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error initiating Monnify transfer");
                return ResponseDto<InitiateTransferResponseDto>.Fail("An error occurred while initiating transfer.", 500);
            }
        }

        // ─── Webhook Signature Validation ────────────────────────────────────────

        public bool ValidateWebhookSignature(string requestBody, string monnifySignatureHeader)
        {
            var clientSecret = configuration["MonnifySettings:SecretKey"];
            if (string.IsNullOrWhiteSpace(clientSecret))
            {
                logger.LogError("Monnify SecretKey is not configured for webhook validation.");
                return false;
            }

            try
            {
                var keyBytes     = Encoding.UTF8.GetBytes(clientSecret);
                var payloadBytes = Encoding.UTF8.GetBytes(requestBody);

                using var hmac            = new HMACSHA512(keyBytes);
                var computedHash          = hmac.ComputeHash(payloadBytes);
                var computedSignature     = BitConverter.ToString(computedHash).Replace("-", "").ToLowerInvariant();

                return string.Equals(computedSignature, monnifySignatureHeader?.ToLowerInvariant(), StringComparison.Ordinal);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error validating Monnify webhook signature.");
                return false;
            }
        }

        // ─── Private Helpers ─────────────────────────────────────────────────────

        private static VerifyPaymentResponseDto MapVerifyBody(MonnifyVerifyResponseBody body)
            => new()
            {
                Reference  = body.PaymentReference,
                Amount     = body.AmountPaid,
                Currency   = body.CurrencyCode ?? "NGN",
                Status     = body.PaymentStatus?.ToLowerInvariant(),
                Email      = body.Customer?.Email,
                PaidAt     = body.PaidOn
            };
    }
}
