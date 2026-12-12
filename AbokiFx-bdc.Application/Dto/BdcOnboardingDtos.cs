using AbokiFx_bdc.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace AbokiFx_bdc.Application.Dto
{
    public class UpdateBdcDraftDto
    {
        public string? CompanyName { get; set; }
        public string? PhoneNumber { get; set; }
        public string? State { get; set; }
        public string? City { get; set; }
        public string? Town { get; set; }
        public string? Address { get; set; }
        public string? Tin { get; set; }
        public string? CacRegistrationNumber { get; set; }
        public string? CbnLicenseNumber { get; set; }
    }

    public class CreateBdcBranchDto
    {
        [Required]
        public string BranchName { get; set; } = string.Empty;

        [Required]
        public string Address { get; set; } = string.Empty;

        [Required]
        public string State { get; set; } = string.Empty;

        [Required]
        public string City { get; set; } = string.Empty;

        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public bool IsHeadOffice { get; set; }
    }

    public class BdcBranchDto
    {
        public string Id { get; set; } = string.Empty;
        public string BdcCompanyId { get; set; } = string.Empty;
        public string BranchName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public bool IsHeadOffice { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class CreateBdcDirectorDto
    {
        [Required]
        public string FullName { get; set; } = string.Empty;

        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string Role { get; set; } = "Director";

        [StringLength(11, MinimumLength = 11, ErrorMessage = "BVN must be 11 digits.")]
        public string? Bvn { get; set; }

        [StringLength(11, MinimumLength = 11, ErrorMessage = "NIN must be 11 digits.")]
        public string? Nin { get; set; }
    }

    public class BdcDirectorDto
    {
        public string Id { get; set; } = string.Empty;
        public string BdcCompanyId { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string? Email { get; set; }
        public string? PhoneNumber { get; set; }
        public string Role { get; set; } = string.Empty;
        public string? MaskedBvn { get; set; }
        public string? MaskedNin { get; set; }
        public DocumentVerificationStatus VerificationStatus { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class BdcOnboardingHistoryDto
    {
        public string Id { get; set; } = string.Empty;
        public string BdcCompanyId { get; set; } = string.Empty;
        public string? ActorUserId { get; set; }
        public string FromStatus { get; set; } = string.Empty;
        public string ToStatus { get; set; } = string.Empty;
        public string Action { get; set; } = string.Empty;
        public string? Comment { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class RequestAdditionalInfoDto
    {
        [Required]
        public string Message { get; set; } = string.Empty;
    }

    public class RespondAdditionalInfoDto
    {
        [Required]
        public string ResponseMessage { get; set; } = string.Empty;
    }

    public class OperationalStatusActionDto
    {
        [Required]
        public string Reason { get; set; } = string.Empty;
    }
}
