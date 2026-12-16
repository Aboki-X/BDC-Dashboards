using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Domain.Entities
{
    public class BenchmarkRate
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string CurrencyPair { get; set; } = "USD/NGN";
        public decimal Rate { get; set; }
        public string Source { get; set; } = "CBN-NFEM";
        public DateTime EffectiveAt { get; set; } = DateTime.UtcNow;
        public DateTime PublishedAt { get; set; } = DateTime.UtcNow;
        public BenchmarkRateStatus Status { get; set; } = BenchmarkRateStatus.Active;
        public bool IsCurrent { get; set; } = true;
        public string? CreatedByUserId { get; set; }
    }
}
