using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Domain.Entities
{
    public class BdcOnboardingHistory
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string BdcCompanyId { get; set; } = string.Empty;
        public BdcCompany BdcCompany { get; set; } = null!;

        public string? ActorUserId { get; set; }
        public OnboardingStatus FromStatus { get; set; }
        public OnboardingStatus ToStatus { get; set; }
        public string Action { get; set; } = string.Empty;
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
