using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AbokiFx_bdc.Infrastructure.Integrations.Paystack.Handlers
{
    public class PaystackApiHandler : DelegatingHandler
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<PaystackApiHandler> _logger;
        private readonly IHttpClientFactory _httpClient;

        public PaystackApiHandler(IConfiguration configuration, ILogger<PaystackApiHandler> logger, IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _logger = logger;
            _httpClient = httpClientFactory;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var apiKey = _configuration.GetValue<string>("PaystackSettings:SecretKey");
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                _logger.LogError("Paystack API key is not configured.");
                throw new InvalidOperationException("Paystack API key is not configured.");
            }
            request.Headers.Add("Authorization", $"Bearer {apiKey}");
            return await base.SendAsync(request, cancellationToken);
        }
    }
}
