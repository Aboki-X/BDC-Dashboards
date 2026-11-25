using AbokiFx_bdc.Domain.Enums;

namespace AbokiFx_bdc.Domain.Entities
{
    public class VerificationCode
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Email { get; set; } = string.Empty;
        public string Code { get; set; } = string.Empty;
        public VerificationPurpose Purpose { get; set; } = VerificationPurpose.BdcRegistration;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime ExpiresAt { get; set; }
        public bool IsUsed { get; set; } = false;
        public DateTime? UsedAt { get; set; }

        public bool IsValid(string inputCode)
        {
            return !IsUsed &&
                   string.Equals(Code?.Trim(), inputCode?.Trim(), StringComparison.OrdinalIgnoreCase) &&
                   DateTime.UtcNow <= ExpiresAt;
        }
    }
}
