using AbokiFx_bdc.Domain.Enums;
using System.ComponentModel.DataAnnotations;

namespace AbokiFx_bdc.Application.Dto
{
    public class BdcCompanySummaryDto
    {
        public string Id { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string OfficialEmail { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string RegistrationStatus { get; set; } = string.Empty;
        public bool IsRegistrationCompleted { get; set; }
        public bool IsActive { get; set; }
        public DateTime CreatedAt { get; set; }
    }

    public class BdcReviewDecisionDto
    {
        [Required]
        public bool Approved { get; set; }

        public string? Reason { get; set; }
    }

    public class DocumentReviewDecisionDto
    {
        [Required]
        public bool Approved { get; set; }

        public string? RejectionReason { get; set; }
    }
}
