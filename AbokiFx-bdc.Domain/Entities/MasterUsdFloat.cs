using System.ComponentModel.DataAnnotations;

namespace AbokiFx_bdc.Domain.Entities
{
    public class MasterUsdFloat
    {
        public string Id { get; set; } = "MASTER_USD_FLOAT";
        public decimal TotalFloatUsd { get; set; } = 0m;
        public decimal AllocatedFloatUsd { get; set; } = 0m;
        public decimal AvailableFloatUsd { get; set; } = 0m;
        public decimal UtilisedFloatUsd { get; set; } = 0m;

        [ConcurrencyCheck]
        public int Version { get; set; } = 1;

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
