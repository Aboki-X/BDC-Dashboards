namespace AbokiFx_bdc.Domain.Entities
{
    public class Currency
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string Name { get; set; } = string.Empty;
        public string ShortDescription { get; set; } = string.Empty; // e.g. "USD", "NGN", "GBP"
        public string? Symbol { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    }
}
