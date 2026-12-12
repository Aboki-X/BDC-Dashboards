using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Domain.Entities
{
    public class BdcDirector
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string BdcCompanyId { get; set; } = string.Empty;
        public BdcCompany BdcCompany { get; set; } = null!;

        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string Role { get; set; } = "Director";

        // Sensitive identity values: stored protected, never exposed in full via API or logs
        public string? BvnProtected { get; set; }
        public string? BvnLast4 { get; set; }
        public string? NinProtected { get; set; }
        public string? NinLast4 { get; set; }

        public DocumentVerificationStatus VerificationStatus { get; set; } = DocumentVerificationStatus.Pending;
        public DateTime? VerifiedAt { get; set; }
        public string? VerifiedByUserId { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
