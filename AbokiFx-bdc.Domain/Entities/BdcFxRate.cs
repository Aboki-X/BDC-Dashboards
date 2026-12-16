using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Domain.Entities
{
    public class BdcFxRate
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string BdcCompanyId { get; set; } = string.Empty;
        public BdcCompany BdcCompany { get; set; } = null!;

        public string CurrencyPair { get; set; } = "USD/NGN";
        public decimal PublishedRate { get; set; }
        public decimal BenchmarkRateUsed { get; set; }
        public decimal SpreadPercentage { get; set; }
        public RateComplianceStatus ComplianceStatus { get; set; } = RateComplianceStatus.Compliant;
        public string PublishedByUserId { get; set; } = string.Empty;
        public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
        public string IdempotencyKey { get; set; } = string.Empty;
    }
}
