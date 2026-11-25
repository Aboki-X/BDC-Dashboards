namespace AbokiFx_bdc.Application.Dto
{
    public class BdcRegistrationResponseDto
    {
        public string UserId { get; set; } = string.Empty;
        public string CompanyId { get; set; } = string.Empty;
        public string CompanyName { get; set; } = string.Empty;
        public string Email { get; set; } = string.Empty;
        public string Role { get; set; } = "bdc-admin";
        public string Token { get; set; } = string.Empty;
        public bool IsRegistrationCompleted { get; set; } = false;
        public string PromptMessage { get; set; } = "Please complete your full registration by providing your TIN and CAC documents.";
    }
}
