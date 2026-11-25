namespace AbokiFx_bdc.Domain.Entities
{
    public class Card
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string UserId { get; set; } = string.Empty;
        public string? WalletId { get; set; }
        public string? SudoCardId { get; set; }
        public string? MaskedPan { get; set; }
        public string? Brand { get; set; }
        public string? Currency { get; set; }
        public string? ExpiryMonth { get; set; }
        public string? ExpiryYear { get; set; }
        public string? Status { get; set; }
        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public AbokiFxUser User { get; set; } = null!;
        public Wallet? Wallet { get; set; }
    }
}
