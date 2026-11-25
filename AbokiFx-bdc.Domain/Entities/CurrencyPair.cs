namespace AbokiFx_bdc.Domain.Entities
{
    public class CurrencyPair
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();
        public string FromCurrencyId { get; set; } = string.Empty;
        public string ToCurrencyId { get; set; } = string.Empty;
        public decimal Rate { get; set; }
        public bool IsActive { get; set; } = true;
        public DateTime UpdatedAt { get; set; } = DateTime.UtcNow;

        public Currency FromCurrency { get; set; } = null!;
        public Currency ToCurrency { get; set; } = null!;
    }
}
