using AbokiFx_bdc.Application.Contracts;
using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;
using Microsoft.AspNetCore.Identity;

namespace AbokiFx_bdc.Application.Services
{
    public class FxRateService : IFxRateService
    {
        private const decimal MaxSpreadPercent = 1.00m;
        private readonly IUnitOfWork _unitOfWork;
        private readonly UserManager<AbokiFxUser> _userManager;
        private readonly IAuditService _auditService;

        public FxRateService(
            IUnitOfWork unitOfWork,
            UserManager<AbokiFxUser> userManager,
            IAuditService auditService)
        {
            _unitOfWork = unitOfWork;
            _userManager = userManager;
            _auditService = auditService;
        }

        private static decimal CalculateSpreadPercentage(decimal bdcRate, decimal benchmarkRate)
        {
            return Math.Round(((bdcRate - benchmarkRate) / benchmarkRate) * 100m, 4);
        }

        public async Task<ResponseDto<BenchmarkRate>> GetCurrentBenchmarkAsync(string currencyPair = "USD/NGN")
        {
            var pair = currencyPair.ToUpperInvariant();
            var current = (await _unitOfWork.BenchmarkRates.GetAllAsync())
                .FirstOrDefault(b => b.CurrencyPair == pair && b.IsCurrent);

            if (current == null)
            {
                return ResponseDto<BenchmarkRate>.Fail(
                    $"Benchmark rate for {pair} is currently unavailable.", 503);
            }

            if (current.PublishedAt < DateTime.UtcNow.AddHours(-24))
            {
                current.Status = BenchmarkRateStatus.Stale;
            }

            return ResponseDto<BenchmarkRate>.Success(current, "Benchmark rate retrieved.");
        }

        public async Task<ResponseDto<BenchmarkRate>> SetBenchmarkRateAsync(string adminUserId, SetBenchmarkRateDto dto)
        {
            var pair = dto.CurrencyPair.ToUpperInvariant();
            var existing = (await _unitOfWork.BenchmarkRates.GetAllAsync())
                .Where(b => b.CurrencyPair == pair && b.IsCurrent)
                .ToList();

            foreach (var old in existing)
            {
                old.IsCurrent = false;
                _unitOfWork.BenchmarkRates.Update(old);
            }

            var benchmark = new BenchmarkRate
            {
                CurrencyPair = pair,
                Rate = dto.Rate,
                Source = dto.Source,
                EffectiveAt = dto.EffectiveAt ?? DateTime.UtcNow,
                PublishedAt = DateTime.UtcNow,
                Status = BenchmarkRateStatus.Active,
                IsCurrent = true,
                CreatedByUserId = adminUserId
            };

            await _unitOfWork.BenchmarkRates.AddAsync(benchmark);
            await _unitOfWork.CommitAsync();

            await _auditService.LogAsync("BenchmarkRateUpdated",
                $"Admin {adminUserId} set {pair} benchmark rate to {dto.Rate} ({dto.Source}).",
                adminUserId, null, nameof(BenchmarkRate), benchmark.Id);

            return ResponseDto<BenchmarkRate>.Success(benchmark, "Benchmark rate updated.", 201);
        }

        public async Task<ResponseDto<List<BenchmarkRate>>> GetBenchmarkHistoryAsync(string currencyPair = "USD/NGN")
        {
            var pair = currencyPair.ToUpperInvariant();
            var list = (await _unitOfWork.BenchmarkRates.GetAllAsync())
                .Where(b => b.CurrencyPair == pair)
                .OrderByDescending(b => b.PublishedAt)
                .ToList();

            return ResponseDto<List<BenchmarkRate>>.Success(list, "Benchmark history retrieved.");
        }

        public async Task<ResponseDto<RateValidationResultDto>> ValidateProposedRateAsync(string userId, ProposeFxRateDto dto)
        {
            var benchmarkRes = await GetCurrentBenchmarkAsync(dto.CurrencyPair);
            if (!benchmarkRes.IsSuccess || benchmarkRes.Data == null)
                return ResponseDto<RateValidationResultDto>.Fail(benchmarkRes.Message, benchmarkRes.Code);

            var spread = CalculateSpreadPercentage(dto.ProposedRate, benchmarkRes.Data.Rate);
            var isCompliant = Math.Abs(spread) <= MaxSpreadPercent;

            return ResponseDto<RateValidationResultDto>.Success(new RateValidationResultDto
            {
                CurrencyPair = dto.CurrencyPair.ToUpperInvariant(),
                ProposedRate = dto.ProposedRate,
                BenchmarkRate = benchmarkRes.Data.Rate,
                SpreadPercentage = spread,
                IsCompliant = isCompliant,
                ValidationMessage = isCompliant
                    ? "Proposed rate is within the 1% spread cap."
                    : $"Spread ({spread}%) exceeds the maximum permitted 1% cap."
            }, isCompliant ? "Rate is compliant." : "Rate exceeds 1% spread cap.");
        }

        public async Task<ResponseDto<BdcFxRateDto>> PublishRateAsync(string userId, ProposeFxRateDto dto)
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || string.IsNullOrEmpty(user.BdcCompanyId))
                return ResponseDto<BdcFxRateDto>.Fail("User is not associated with a BDC company.", 400);

            var company = await _unitOfWork.BdcCompanies.GetByIdAsync(user.BdcCompanyId);
            if (company == null)
                return ResponseDto<BdcFxRateDto>.Fail("BDC company not found.", 404);

            if (company.ApprovalStatus != ApprovalStatus.Approved || company.OperationalStatus != OperationalStatus.Active)
                return ResponseDto<BdcFxRateDto>.Fail("Only approved and active BDCs can publish operational rates.", 403);

            var idempKey = string.IsNullOrWhiteSpace(dto.IdempotencyKey) ? Guid.NewGuid().ToString() : dto.IdempotencyKey;
            var existingIdemp = (await _unitOfWork.BdcFxRates.GetAllAsync())
                .FirstOrDefault(r => r.IdempotencyKey == idempKey && r.BdcCompanyId == company.Id);
            if (existingIdemp != null)
                return ResponseDto<BdcFxRateDto>.Success(MapRate(existingIdemp), "Idempotent rate already published.");

            var benchmarkRes = await GetCurrentBenchmarkAsync(dto.CurrencyPair);
            if (!benchmarkRes.IsSuccess || benchmarkRes.Data == null)
                return ResponseDto<BdcFxRateDto>.Fail(benchmarkRes.Message, benchmarkRes.Code);

            var benchmarkRate = benchmarkRes.Data.Rate;
            var spread = CalculateSpreadPercentage(dto.ProposedRate, benchmarkRate);
            if (Math.Abs(spread) > MaxSpreadPercent)
            {
                return ResponseDto<BdcFxRateDto>.Fail(
                    $"Spread ({spread}%) exceeds the maximum permitted 1% cap.", 400);
            }

            var pair = dto.CurrencyPair.ToUpperInvariant();
            var currentRate = (await _unitOfWork.BdcFxRates.GetAllAsync())
                .FirstOrDefault(r => r.BdcCompanyId == company.Id && r.CurrencyPair == pair);

            decimal? previousRate = currentRate?.PublishedRate;
            var now = DateTime.UtcNow;

            if (currentRate == null)
            {
                currentRate = new BdcFxRate
                {
                    BdcCompanyId = company.Id,
                    CurrencyPair = pair,
                    PublishedRate = dto.ProposedRate,
                    BenchmarkRateUsed = benchmarkRate,
                    SpreadPercentage = spread,
                    ComplianceStatus = RateComplianceStatus.Compliant,
                    PublishedByUserId = userId,
                    PublishedAt = now,
                    IdempotencyKey = idempKey
                };
                await _unitOfWork.BdcFxRates.AddAsync(currentRate);
            }
            else
            {
                currentRate.PublishedRate = dto.ProposedRate;
                currentRate.BenchmarkRateUsed = benchmarkRate;
                currentRate.SpreadPercentage = spread;
                currentRate.ComplianceStatus = RateComplianceStatus.Compliant;
                currentRate.PublishedByUserId = userId;
                currentRate.PublishedAt = now;
                currentRate.IdempotencyKey = idempKey;
                _unitOfWork.BdcFxRates.Update(currentRate);
            }

            await _unitOfWork.BdcFxRateHistories.AddAsync(new BdcFxRateHistory
            {
                BdcCompanyId = company.Id,
                CurrencyPair = pair,
                PreviousRate = previousRate,
                NewRate = dto.ProposedRate,
                BenchmarkRateUsed = benchmarkRate,
                SpreadPercentage = spread,
                Status = RateComplianceStatus.Compliant,
                PublishedByUserId = userId,
                PublishedAt = now
            });

            await _unitOfWork.CommitAsync();

            await _auditService.LogAsync("BdcFxRatePublished",
                $"BDC {company.CompanyName} published {pair} rate {dto.ProposedRate} (spread {spread}%).",
                userId, company.Id, nameof(BdcFxRate), currentRate.Id);

            return ResponseDto<BdcFxRateDto>.Success(MapRate(currentRate), "FX rate published successfully.", 201);
        }

        public async Task<ResponseDto<BdcFxRateDto>> GetOwnCurrentRateAsync(string userId, string currencyPair = "USD/NGN")
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || string.IsNullOrEmpty(user.BdcCompanyId))
                return ResponseDto<BdcFxRateDto>.Fail("User is not associated with a BDC company.", 400);

            var pair = currencyPair.ToUpperInvariant();
            var rate = (await _unitOfWork.BdcFxRates.GetAllAsync())
                .FirstOrDefault(r => r.BdcCompanyId == user.BdcCompanyId && r.CurrencyPair == pair);

            if (rate == null)
                return ResponseDto<BdcFxRateDto>.Fail("No published rate found.", 404);

            return ResponseDto<BdcFxRateDto>.Success(MapRate(rate), "Current rate retrieved.");
        }

        public async Task<ResponseDto<List<BdcFxRateHistory>>> GetOwnRateHistoryAsync(string userId, string currencyPair = "USD/NGN")
        {
            var user = await _userManager.FindByIdAsync(userId);
            if (user == null || string.IsNullOrEmpty(user.BdcCompanyId))
                return ResponseDto<List<BdcFxRateHistory>>.Fail("User is not associated with a BDC company.", 400);

            return await GetBdcRateHistoryAsync(user.BdcCompanyId, currencyPair);
        }

        public async Task<ResponseDto<List<BdcFxRateDto>>> GetGlobalRatesAsync(string? bdcCompanyId = null, RateComplianceStatus? complianceStatus = null)
        {
            var query = (await _unitOfWork.BdcFxRates.GetAllAsync()).AsEnumerable();
            if (!string.IsNullOrEmpty(bdcCompanyId))
                query = query.Where(r => r.BdcCompanyId == bdcCompanyId);
            if (complianceStatus.HasValue)
                query = query.Where(r => r.ComplianceStatus == complianceStatus.Value);

            return ResponseDto<List<BdcFxRateDto>>.Success(
                query.Select(MapRate).OrderByDescending(r => r.PublishedAt).ToList(),
                "Global BDC rates retrieved.");
        }

        public async Task<ResponseDto<List<BdcFxRateDto>>> GetComplianceViolationsAsync()
        {
            var violations = (await _unitOfWork.BdcFxRates.GetAllAsync())
                .Where(r => r.ComplianceStatus == RateComplianceStatus.NonCompliant || Math.Abs(r.SpreadPercentage) > MaxSpreadPercent)
                .Select(MapRate)
                .ToList();

            return ResponseDto<List<BdcFxRateDto>>.Success(violations, "Compliance violations retrieved.");
        }

        public async Task<ResponseDto<List<BdcFxRateHistory>>> GetBdcRateHistoryAsync(string bdcCompanyId, string currencyPair = "USD/NGN")
        {
            var pair = currencyPair.ToUpperInvariant();
            var list = (await _unitOfWork.BdcFxRateHistories.GetAllAsync())
                .Where(h => h.BdcCompanyId == bdcCompanyId && h.CurrencyPair == pair)
                .OrderByDescending(h => h.PublishedAt)
                .ToList();

            return ResponseDto<List<BdcFxRateHistory>>.Success(list, "Rate history retrieved.");
        }

        public async Task<ResponseDto<BdcFxRateDto>> InterveneOnRateAsync(string rateId, string adminUserId, AdminRateInterventionDto dto)
        {
            var rate = await _unitOfWork.BdcFxRates.GetByIdAsync(rateId);
            if (rate == null)
                return ResponseDto<BdcFxRateDto>.Fail("Rate record not found.", 404);

            if (dto.NewComplianceStatus.HasValue)
                rate.ComplianceStatus = dto.NewComplianceStatus.Value;

            _unitOfWork.BdcFxRates.Update(rate);
            await _unitOfWork.BdcFxRateHistories.AddAsync(new BdcFxRateHistory
            {
                BdcCompanyId = rate.BdcCompanyId,
                CurrencyPair = rate.CurrencyPair,
                PreviousRate = rate.PublishedRate,
                NewRate = rate.PublishedRate,
                BenchmarkRateUsed = rate.BenchmarkRateUsed,
                SpreadPercentage = rate.SpreadPercentage,
                Status = rate.ComplianceStatus,
                PublishedByUserId = adminUserId,
                PublishedAt = DateTime.UtcNow,
                Notes = $"Admin intervention: {dto.Reason}"
            });
            await _unitOfWork.CommitAsync();

            await _auditService.LogAsync("AdminFxRateIntervention",
                $"Admin {adminUserId} intervened on rate {rateId}: {dto.Reason}",
                adminUserId, rate.BdcCompanyId, nameof(BdcFxRate), rate.Id);

            return ResponseDto<BdcFxRateDto>.Success(MapRate(rate), "Administrative intervention recorded.");
        }

        private static BdcFxRateDto MapRate(BdcFxRate r) => new()
        {
            Id = r.Id,
            BdcCompanyId = r.BdcCompanyId,
            CurrencyPair = r.CurrencyPair,
            PublishedRate = r.PublishedRate,
            BenchmarkRateUsed = r.BenchmarkRateUsed,
            SpreadPercentage = r.SpreadPercentage,
            ComplianceStatus = r.ComplianceStatus,
            PublishedByUserId = r.PublishedByUserId,
            PublishedAt = r.PublishedAt
        };
    }
}
