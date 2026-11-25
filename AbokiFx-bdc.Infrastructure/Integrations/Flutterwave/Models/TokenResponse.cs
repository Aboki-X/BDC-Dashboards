namespace AbokiFx_bdc.Infrastructure.Integrations.Flutterwave.Models
{
    public class TokenResponse
    {
        public string access_token { get; set; }
        public int expires_in { get; set; }
        public int refresh_expires_in { get; set; } = 0;
        public string token_type { get; set; }
        public string scope { get; set; }
        public int not_before_policy { get; set; } = 0;

    }
}
