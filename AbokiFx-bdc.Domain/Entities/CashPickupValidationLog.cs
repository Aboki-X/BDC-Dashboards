namespace AbokiFx_bdc.Domain.Entities
{
    public class CashPickupValidationLog
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string CashPickupRequestId { get; set; } = string.Empty;
        public CashPickupRequest CashPickupRequest { get; set; } = null!;

        public string BdcCompanyId { get; set; } = string.Empty;
        public string ActorUserId { get; set; } = string.Empty;
        public bool IsSuccess { get; set; }
        public string Outcome { get; set; } = string.Empty;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
