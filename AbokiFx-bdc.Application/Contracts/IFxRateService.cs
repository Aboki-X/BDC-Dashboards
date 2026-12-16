using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.Domain.Entities;
using AbokiFx_bdc.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace AbokiFx_bdc.Application.Contracts
{
    public class SetBenchmarkRateDto
    {
        public string CurrencyPair { get; set; } = "USD/NGN";

        [Range(0.01, double.MaxValue, ErrorMessage = "Benchmark rate must be greater than zero.")]
        public decimal Rate { get; set; }

        public string Source { get; set; } = "CBN-NFEM";
        public DateTime? EffectiveAt { get; set; }
    }

    public class ProposeFxRateDto
    {
        public string CurrencyPair { get; set; } = "USD/NGN";

        [Range(0.01, double.MaxValue, ErrorMessage = "Proposed rate must be greater than zero.")]
        public decimal ProposedRate { get; set; }

        public string? IdempotencyKey { get; set; }
    }

    public class RateValidationResultDto
    {
        public string CurrencyPair { get; set; } = "USD/NGN";
        public decimal ProposedRate { get; set; }
        public decimal BenchmarkRate { get; set; }
        public decimal SpreadPercentage { get; set; }
        public bool IsCompliant { get; set; }
        public string? ValidationMessage { get; set; }
    }

    public class BdcFxRateDto
    {
        public string Id { get; set; } = string.Empty;
        public string BdcCompanyId { get; set; } = string.Empty;
        public string CurrencyPair { get; set; } = string.Empty;
        public decimal PublishedRate { get; set; }
        public decimal BenchmarkRateUsed { get; set; }
        public decimal SpreadPercentage { get; set; }
        public RateComplianceStatus ComplianceStatus { get; set; }
        public string PublishedByUserId { get; set; } = string.Empty;
        public DateTime PublishedAt { get; set; }
    }

    public class AdminRateInterventionDto
    {
        [Required]
        public string Reason { get; set; } = string.Empty;
        public RateComplianceStatus? NewComplianceStatus { get; set; }
    }

    public interface IFxRateService
    {
        // Benchmark
        Task<ResponseDto<BenchmarkRate>> GetCurrentBenchmarkAsync(string currencyPair = "USD/NGN");
        Task<ResponseDto<BenchmarkRate>> SetBenchmarkRateAsync(string adminUserId, SetBenchmarkRateDto dto);
        Task<ResponseDto<List<BenchmarkRate>>> GetBenchmarkHistoryAsync(string currencyPair = "USD/NGN");

        // BDC Operations
        Task<ResponseDto<RateValidationResultDto>> ValidateProposedRateAsync(string userId, ProposeFxRateDto dto);
        Task<ResponseDto<BdcFxRateDto>> PublishRateAsync(string userId, ProposeFxRateDto dto);
        Task<ResponseDto<BdcFxRateDto>> GetOwnCurrentRateAsync(string userId, string currencyPair = "USD/NGN");
        Task<ResponseDto<List<BdcFxRateHistory>>> GetOwnRateHistoryAsync(string userId, string currencyPair = "USD/NGN");

        // Admin Oversight
        Task<ResponseDto<List<BdcFxRateDto>>> GetGlobalRatesAsync(string? bdcCompanyId = null, RateComplianceStatus? complianceStatus = null);
        Task<ResponseDto<List<BdcFxRateDto>>> GetComplianceViolationsAsync();
        Task<ResponseDto<List<BdcFxRateHistory>>> GetBdcRateHistoryAsync(string bdcCompanyId, string currencyPair = "USD/NGN");
        Task<ResponseDto<BdcFxRateDto>> InterveneOnRateAsync(string rateId, string adminUserId, AdminRateInterventionDto dto);
    }
}
