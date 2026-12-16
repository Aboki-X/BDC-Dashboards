using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Domain.Entities
{
    public class BdcFxRateHistory
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string BdcCompanyId { get; set; } = string.Empty;
        public BdcCompany BdcCompany { get; set; } = null!;

        public string CurrencyPair { get; set; } = "USD/NGN";
        public decimal? PreviousRate { get; set; }
        public decimal NewRate { get; set; }
        public decimal BenchmarkRateUsed { get; set; }
        public decimal SpreadPercentage { get; set; }
        public RateComplianceStatus Status { get; set; } = RateComplianceStatus.Compliant;
        public string PublishedByUserId { get; set; } = string.Empty;
        public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
        public string? Notes { get; set; }
    }
}
