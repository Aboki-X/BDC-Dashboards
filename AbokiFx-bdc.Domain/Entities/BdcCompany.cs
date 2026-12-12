using AbokiFx_bdc.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace AbokiFx_bdc.Domain.Entities
{
    public class BdcCompany
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string CompanyName { get; set; } = string.Empty;
        public string OfficialEmail { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }

        // Location details (State in Nigeria, City, Town, Office Address)
        public string State { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? Town { get; set; }
        public string? Address { get; set; }

        // Compliance & Full Registration details
        public string? Tin { get; set; } // Tax Identification Number
        public string? CacRegistrationNumber { get; set; } // CAC RC/BN number
        public string? CbnLicenseNumber { get; set; } // CBN Licence number/reference
        public CompanyRegistrationStatus RegistrationStatus { get; set; } = CompanyRegistrationStatus.ProfileCreated;
        public OnboardingStatus OnboardingStatus { get; set; } = OnboardingStatus.Draft;
        public ApprovalStatus ApprovalStatus { get; set; } = ApprovalStatus.Pending;
        public OperationalStatus OperationalStatus { get; set; } = OperationalStatus.Inactive;
        public bool IsRegistrationCompleted { get; set; } = false;
        public DateTime? RegistrationCompletedAt { get; set; }

        [ConcurrencyCheck]
        public int Version { get; set; } = 1;

        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }

        // Navigation properties
        public ICollection<AbokiFxUser> Users { get; set; } = new List<AbokiFxUser>();
        public ICollection<BdcDocument> Documents { get; set; } = new List<BdcDocument>();
        public ICollection<BdcBranch> Branches { get; set; } = new List<BdcBranch>();
        public ICollection<BdcDirector> Directors { get; set; } = new List<BdcDirector>();
        public ICollection<BdcOnboardingHistory> OnboardingHistories { get; set; } = new List<BdcOnboardingHistory>();
        public ICollection<Wallet> Wallets { get; set; } = new List<Wallet>();
    }
}
