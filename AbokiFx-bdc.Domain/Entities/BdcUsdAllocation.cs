using System.ComponentModel.DataAnnotations;

namespace AbokiFx_bdc.Domain.Entities
{
    public class BdcUsdAllocation
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string BdcCompanyId { get; set; } = string.Empty;
        public BdcCompany BdcCompany { get; set; } = null!;

        public decimal AllocatedUsd { get; set; } = 0m;
        public decimal AvailableUsd { get; set; } = 0m;
        public decimal UtilisedUsd { get; set; } = 0m;

        [ConcurrencyCheck]
        public int Version { get; set; } = 1;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
