namespace AbokiFx_bdc.Domain.Entities
{
    public class BdcBranch
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string BdcCompanyId { get; set; } = string.Empty;
        public BdcCompany BdcCompany { get; set; } = null!;

        public string BranchName { get; set; } = string.Empty;
        public string Address { get; set; } = string.Empty;
        public string State { get; set; } = string.Empty;
        public string City { get; set; } = string.Empty;
        public string? PhoneNumber { get; set; }
        public string? Email { get; set; }
        public bool IsHeadOffice { get; set; } = false;
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
        public DateTime? UpdatedAt { get; set; }
    }
}
