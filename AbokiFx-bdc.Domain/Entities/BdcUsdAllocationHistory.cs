namespace AbokiFx_bdc.Domain.Entities
{
    public class BdcUsdAllocationHistory
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string BdcCompanyId { get; set; } = string.Empty;
        public BdcCompany BdcCompany { get; set; } = null!;

        public string AdminUserId { get; set; } = string.Empty;
        public decimal AmountUsd { get; set; }
        public string Reference { get; set; } = string.Empty;
        public string IdempotencyKey { get; set; } = string.Empty;
        public string Action { get; set; } = "Allocate"; // Allocate, Release, Utilise
        public string? Notes { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
