namespace AbokiFx_bdc.Infrastructure.Integrations.ExchangeRate.Models
{
    public class ExchangeRateApiResponse
    {
        public string Result { get; set; }
        public string Base_code { get; set; }
        public Dictionary<string, decimal> Rates { get; set; }
    }
}
