using AbokiFx_bdc.Domain.Entities;

namespace AbokiFx_bdc.Domain.Entities
{
    public class UserActivityLog
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserId { get; set; }
        public string ActivityDescription { get; set; }
        public string IpAddress { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public AbokiFxUser User { get; set; }
    }
}
