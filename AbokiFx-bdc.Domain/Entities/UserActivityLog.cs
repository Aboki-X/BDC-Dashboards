using AbokiFx_bdc.Domain.Entities;

namespace AbokiFx_bdc.Domain.Entities
{
    public class UserActivityLog
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string? UserId { get; set; }
        public string Action { get; set; } = string.Empty;
        public string? EntityName { get; set; }
        public string? EntityId { get; set; }
        public string? BdcCompanyId { get; set; }
        public string Outcome { get; set; } = "Success";
        public string ActivityDescription { get; set; } = string.Empty;
        public string IpAddress { get; set; } = string.Empty;
        public string? Metadata { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public AbokiFxUser? User { get; set; }
    }
}
