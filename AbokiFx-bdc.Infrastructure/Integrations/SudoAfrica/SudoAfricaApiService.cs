using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Infrastructure.Integrations.SudoAfrica.Contracts;
using AbokiFx_bdc.Infrastructure.Integrations.SudoAfrica.Models;
using Microsoft.Extensions.Logging;
using TechArt;

namespace AbokiFx_bdc.Infrastructure.Integrations.SudoAfrica
{
    public class SudoAfricaApiService(ISudoAfricaApi sudoAfricaApi, ILogger<SudoAfricaApiService> logger) : ISudoAfricaApiService
    {
        // ─── Customer Operations ────────────────────────────────────────────────

        public async Task<ResponseDto<SudoCustomerResponseDto>> CreateCustomerAsync(SudoCreateCustomerDto request)
        {
            try
            {
                if (request == null)
                    return ResponseDto<SudoCustomerResponseDto>.Fail("Customer request is required.", 400);

                var apiRequest = new SudoCreateCustomerRequest
                {
                    Type = request.Type.GetDescription(),
                    Name = request.Name,
                    PhoneNumber = request.PhoneNumber,
                    EmailAddress = request.EmailAddress,
                    Status = request.Status.GetDescription(),
                    Individual = request.Individual == null ? null : new SudoIndividual
                    {
                        FirstName = request.Individual.FirstName,
                        LastName = request.Individual.LastName,
                        OtherNames = request.Individual.OtherNames,
                        Dob = request.Individual.Dob,
                        Identity = request.Individual.Identity == null ? null : new SudoIdentity
                        {
                            Type = request.Individual.Identity.Type,
                            Number = request.Individual.Identity.Number
                        }
                    },
                    BillingAddress = request.BillingAddress == null ? null : new SudoBillingAddress
                    {
                        Line1 = request.BillingAddress.Line1,
                        Line2 = request.BillingAddress.Line2,
                        City = request.BillingAddress.City,
                        State = request.BillingAddress.State,
                        PostalCode = request.BillingAddress.PostalCode,
                        Country = request.BillingAddress.Country ?? "NG"
                    }
                };

                var response = await sudoAfricaApi.CreateCustomerAsync(apiRequest);

                if (response != null && (response.StatusCode == 200 || response.StatusCode == 201) && response.Data != null)
                {
                    var data = response.Data;
                    var result = new SudoCustomerResponseDto
                    {
                        Id = data.Id,
                        Business = data.Business,
                        Type = data.Type,
                        Name = data.Name,
                        Status = data.Status,
                        IsApproved = data.IsApproved,
                        PhoneNumber = data.PhoneNumber,
                        EmailAddress = data.EmailAddress
                    };
                    return ResponseDto<SudoCustomerResponseDto>.Success(result, response.Message ?? "Customer created successfully on SudoAfrica");
                }

                logger.LogError("SudoAfrica create customer failed: {StatusCode} - {Message}", response?.StatusCode, response?.Message);
                return ResponseDto<SudoCustomerResponseDto>.Fail(response?.Message ?? "Failed to create SudoAfrica customer", response?.StatusCode != 0 ? response.StatusCode : 502);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating customer on SudoAfrica");
                return ResponseDto<SudoCustomerResponseDto>.Fail("An error occurred while creating customer on SudoAfrica.", 500);
            }
        }

        public async Task<ResponseDto<SudoCustomerResponseDto>> GetCustomerByIdAsync(string id)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(id))
                    return ResponseDto<SudoCustomerResponseDto>.Fail("Customer ID is required.", 400);

                var response = await sudoAfricaApi.GetCustomerByIdAsync(id);

                if (response != null && response.StatusCode == 200 && response.Data != null)
                {
                    var data = response.Data;
                    var result = new SudoCustomerResponseDto
                    {
                        Id = data.Id,
                        Business = data.Business,
                        Type = data.Type,
                        Name = data.Name,
                        Status = data.Status,
                        IsApproved = data.IsApproved,
                        PhoneNumber = data.PhoneNumber,
                        EmailAddress = data.EmailAddress
                    };
                    return ResponseDto<SudoCustomerResponseDto>.Success(result, "Customer retrieved successfully");
                }

                logger.LogError("SudoAfrica get customer failed: {StatusCode} - {Message}", response?.StatusCode, response?.Message);
                return ResponseDto<SudoCustomerResponseDto>.Fail(response?.Message ?? "Customer not found on SudoAfrica", response?.StatusCode != 0 ? response.StatusCode : 404);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting customer from SudoAfrica with ID {Id}", id);
                return ResponseDto<SudoCustomerResponseDto>.Fail("An error occurred while retrieving customer from SudoAfrica.", 500);
            }
        }

        public async Task<ResponseDto<List<SudoCustomerResponseDto>>> GetCustomersAsync(int page = 1, int limit = 20)
        {
            try
            {
                var response = await sudoAfricaApi.GetCustomersAsync(page, limit);

                if (response != null && response.StatusCode == 200 && response.Data != null)
                {
                    var list = response.Data.Select(d => new SudoCustomerResponseDto
                    {
                        Id = d.Id,
                        Business = d.Business,
                        Type = d.Type,
                        Name = d.Name,
                        Status = d.Status,
                        IsApproved = d.IsApproved,
                        PhoneNumber = d.PhoneNumber,
                        EmailAddress = d.EmailAddress
                    }).ToList();

                    return ResponseDto<List<SudoCustomerResponseDto>>.Success(list, "Customers retrieved successfully");
                }

                return ResponseDto<List<SudoCustomerResponseDto>>.Fail(response?.Message ?? "Failed to retrieve customers", 502);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting customers list from SudoAfrica");
                return ResponseDto<List<SudoCustomerResponseDto>>.Fail("An error occurred while retrieving customers.", 500);
            }
        }

        // ─── Card Operations ───────────────────────────────────────────────────

        public async Task<ResponseDto<SudoCardResponseDto>> CreateCardAsync(SudoCreateCardDto request)
        {
            try
            {
                if (request == null)
                    return ResponseDto<SudoCardResponseDto>.Fail("Card request is required.", 400);

                var apiRequest = new SudoCreateCardRequest
                {
                    CustomerId = request.CustomerId,
                    FundingSourceId = request.FundingSourceId,
                    Type = request.Type ?? "virtual",
                    Brand = request.Brand ?? "MasterCard",
                    Currency = request.Currency ?? "USD",
                    IssuerCountry = request.IssuerCountry ?? (request.Currency == "USD" ? "USA" : "NGA"),
                    Status = request.Status.GetDescription(),
                    Amount = request.Amount,
                    Metadata = request.Metadata,
                    SpendingControls = new SudoSpendingControls
                    {
                        Channels = new SudoChannels
                        {
                            Atm = true,
                            Pos = true,
                            Web = true,
                            Mobile = true
                        }
                    }
                };

                var response = await sudoAfricaApi.CreateCardAsync(apiRequest);

                if (response != null && (response.StatusCode == 200 || response.StatusCode == 201) && response.Data != null)
                {
                    var data = response.Data;
                    var result = MapToCardDto(data);
                    return ResponseDto<SudoCardResponseDto>.Success(result, response.Message ?? "Card created successfully on SudoAfrica");
                }

                logger.LogError("SudoAfrica create card failed: {StatusCode} - {Message}", response?.StatusCode, response?.Message);
                return ResponseDto<SudoCardResponseDto>.Fail(response?.Message ?? "Failed to create card on SudoAfrica", response?.StatusCode != 0 ? response.StatusCode : 502);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error creating card on SudoAfrica");
                return ResponseDto<SudoCardResponseDto>.Fail("An error occurred while creating card on SudoAfrica.", 500);
            }
        }

        public async Task<ResponseDto<SudoCardResponseDto>> GetCardByIdAsync(string cardId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cardId))
                    return ResponseDto<SudoCardResponseDto>.Fail("Card ID is required.", 400);

                var response = await sudoAfricaApi.GetCardByIdAsync(cardId);

                if (response != null && response.StatusCode == 200 && response.Data != null)
                {
                    return ResponseDto<SudoCardResponseDto>.Success(MapToCardDto(response.Data), "Card retrieved successfully");
                }

                logger.LogError("SudoAfrica get card failed: {StatusCode} - {Message}", response?.StatusCode, response?.Message);
                return ResponseDto<SudoCardResponseDto>.Fail(response?.Message ?? "Card not found on SudoAfrica", response?.StatusCode != 0 ? response.StatusCode : 404);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error getting card from SudoAfrica with ID {CardId}", cardId);
                return ResponseDto<SudoCardResponseDto>.Fail("An error occurred while retrieving card from SudoAfrica.", 500);
            }
        }

        public async Task<ResponseDto<List<SudoCardResponseDto>>> GetCustomerCardsAsync(string customerId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(customerId))
                    return ResponseDto<List<SudoCardResponseDto>>.Fail("Customer ID is required.", 400);

                var response = await sudoAfricaApi.GetCustomerCardsAsync(customerId);

                if (response != null && response.StatusCode == 200 && response.Data != null)
                {
                    var list = response.Data.Select(MapToCardDto).ToList();
                    return ResponseDto<List<SudoCardResponseDto>>.Success(list, "Customer cards retrieved successfully");
                }

                return ResponseDto<List<SudoCardResponseDto>>.Fail(response?.Message ?? "Failed to retrieve cards for customer", 502);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving cards for customer {CustomerId}", customerId);
                return ResponseDto<List<SudoCardResponseDto>>.Fail("An error occurred while retrieving customer cards.", 500);
            }
        }

        public async Task<ResponseDto<SudoCardBalanceResponseDto>> GetCardBalanceAsync(string cardId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cardId))
                    return ResponseDto<SudoCardBalanceResponseDto>.Fail("Card ID is required.", 400);

                var response = await sudoAfricaApi.GetCardBalanceAsync(cardId);

                if (response != null && response.StatusCode == 200 && response.Data != null)
                {
                    var result = new SudoCardBalanceResponseDto
                    {
                        CurrentBalance = response.Data.CurrentBalance,
                        AvailableBalance = response.Data.AvailableBalance
                    };
                    return ResponseDto<SudoCardBalanceResponseDto>.Success(result, "Card balance retrieved successfully");
                }

                logger.LogError("SudoAfrica get card balance failed: {StatusCode} - {Message}", response?.StatusCode, response?.Message);
                return ResponseDto<SudoCardBalanceResponseDto>.Fail(response?.Message ?? "Failed to get card balance", response?.StatusCode != 0 ? response.StatusCode : 502);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error retrieving card balance for {CardId}", cardId);
                return ResponseDto<SudoCardBalanceResponseDto>.Fail("An error occurred while retrieving card balance.", 500);
            }
        }

        public async Task<ResponseDto<SudoCardResponseDto>> UpdateCardStatusAsync(string cardId, string status, string cancellationReason = null)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cardId))
                    return ResponseDto<SudoCardResponseDto>.Fail("Card ID is required.", 400);

                if (string.IsNullOrWhiteSpace(status))
                    return ResponseDto<SudoCardResponseDto>.Fail("Status is required.", 400);

                var request = new SudoUpdateCardRequest
                {
                    Status = status.ToLowerInvariant(),
                    CancellationReason = cancellationReason
                };

                var response = await sudoAfricaApi.UpdateCardAsync(cardId, request);

                if (response != null && response.StatusCode == 200 && response.Data != null)
                {
                    return ResponseDto<SudoCardResponseDto>.Success(MapToCardDto(response.Data), "Card updated successfully");
                }

                logger.LogError("SudoAfrica update card failed: {StatusCode} - {Message}", response?.StatusCode, response?.Message);
                return ResponseDto<SudoCardResponseDto>.Fail(response?.Message ?? "Failed to update card status", response?.StatusCode != 0 ? response.StatusCode : 502);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error updating card {CardId}", cardId);
                return ResponseDto<SudoCardResponseDto>.Fail("An error occurred while updating card.", 500);
            }
        }

        public async Task<ResponseDto<SudoCardTokenResponseDto>> GenerateCardTokenAsync(string cardId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(cardId))
                    return ResponseDto<SudoCardTokenResponseDto>.Fail("Card ID is required.", 400);

                var response = await sudoAfricaApi.GenerateCardTokenAsync(cardId);

                if (response != null && response.StatusCode == 200 && response.Data != null)
                {
                    return ResponseDto<SudoCardTokenResponseDto>.Success(new SudoCardTokenResponseDto
                    {
                        Token = response.Data.Token
                    }, "Card token generated successfully");
                }

                logger.LogError("SudoAfrica generate card token failed: {StatusCode} - {Message}", response?.StatusCode, response?.Message);
                return ResponseDto<SudoCardTokenResponseDto>.Fail(response?.Message ?? "Failed to generate card token", response?.StatusCode != 0 ? response.StatusCode : 502);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error generating card token for {CardId}", cardId);
                return ResponseDto<SudoCardTokenResponseDto>.Fail("An error occurred while generating card token.", 500);
            }
        }

        // ─── Transfer Operations ───────────────────────────────────────────────

        public async Task<ResponseDto<SudoFundTransferResponseDto>> TransferFundsAsync(SudoFundTransferDto request)
        {
            try
            {
                if (request == null)
                    return ResponseDto<SudoFundTransferResponseDto>.Fail("Transfer request is required.", 400);

                var apiRequest = new SudoFundTransferRequest
                {
                    DebitAccountId = request.DebitAccountId,
                    CreditAccountId = request.CreditAccountId,
                    Amount = request.Amount,
                    Narration = request.Narration,
                    PaymentReference = request.PaymentReference
                };

                var response = await sudoAfricaApi.TransferFundsAsync(apiRequest);

                if (response != null && response.StatusCode == 200 && response.Data != null)
                {
                    var data = response.Data;
                    var result = new SudoFundTransferResponseDto
                    {
                        Id = data.Id,
                        PaymentReference = data.PaymentReference,
                        Amount = data.Amount,
                        Currency = data.Currency,
                        Status = data.Status,
                        ResponseCode = data.ResponseCode,
                        ResponseMessage = data.ResponseMessage
                    };
                    return ResponseDto<SudoFundTransferResponseDto>.Success(result, response.Message ?? "Transfer completed successfully");
                }

                logger.LogError("SudoAfrica transfer failed: {StatusCode} - {Message}", response?.StatusCode, response?.Message);
                return ResponseDto<SudoFundTransferResponseDto>.Fail(response?.Message ?? "Failed to process transfer", response?.StatusCode != 0 ? response.StatusCode : 502);
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Error processing fund transfer on SudoAfrica");
                return ResponseDto<SudoFundTransferResponseDto>.Fail("An error occurred while transferring funds.", 500);
            }
        }

        // ─── Helper Mapping ───────────────────────────────────────────────────

        private static SudoCardResponseDto MapToCardDto(SudoCardResponse data) => new()
        {
            Id = data.Id,
            Business = data.Business,
            Customer = data.Customer?.ToString(),
            Account = data.Account,
            FundingSource = data.FundingSource,
            Type = data.Type,
            Brand = data.Brand,
            Currency = data.Currency,
            MaskedPan = data.MaskedPan,
            ExpiryMonth = data.ExpiryMonth,
            ExpiryYear = data.ExpiryYear,
            Status = data.Status,
            Is2FAEnrolled = data.Is2FAEnrolled,
            IsDefaultPINChanged = data.IsDefaultPINChanged,
            CreatedAt = data.CreatedAt
        };
    }
}
