namespace AbokiFx_bdc.Application.Dto
{
    public class BdcDashboardStatusDto
    {
        public string CompanyId { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? Town { get; set; }
        public string Role { get; set; } = "bdc-admin";

        public string? Tin { get; set; }
        public string? CacRegistrationNumber { get; set; }
        public string RegistrationStatus { get; set; } = string.Empty;
        public bool IsRegistrationCompleted { get; set; }

        public bool PromptRequired => !IsRegistrationCompleted;
        public string? PromptMessage => !IsRegistrationCompleted
            ? "Action Required: Please complete your full registration by providing your TIN and CAC document."
            : null;

        public List<string> PendingRequirements { get; set; } = new List<string>();
        public List<BdcDocumentDto> UploadedDocuments { get; set; } = new List<BdcDocumentDto>();
    }
}
