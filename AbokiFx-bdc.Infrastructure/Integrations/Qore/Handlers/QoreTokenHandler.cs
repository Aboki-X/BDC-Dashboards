using AbokiFx_bdc.Infrastructure.Integrations.Paystack.Handlers;
using AbokiFx_bdc.Infrastructure.Integrations.Qore.Models.Requests;
using AbokiFx_bdc.Infrastructure.Integrations.Qore.Models.Response;
using AbokiFx_bdc.SharedKernel.Configurations.Exceptions;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using Newtonsoft.Json;
using System.Net.Http.Headers;
using System.Text;

namespace AbokiFx_bdc.Infrastructure.Integrations.Qore.Handlers
{
    public class QoreTokenHandler : DelegatingHandler
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<QoreTokenHandler> _logger;
        private readonly IHttpClientFactory _httpClientFactory;

        public QoreTokenHandler(IConfiguration configuration,ILogger<QoreTokenHandler> logger,IHttpClientFactory httpClientFactory)
        {
            _configuration = configuration;
            _logger = logger;
            _httpClientFactory = httpClientFactory;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request,CancellationToken cancellationToken)
        {
            try
            {
                var token = await GetToken();
                if (!string.IsNullOrEmpty(token))
                {
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
                }

                return await base.SendAsync(request, cancellationToken);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Error while processing Qore API request");
                throw;
            }
        }

        private async Task<string> GetToken()
        {
            var tokenUrl = _configuration["QoreSettings:TokenUrl"] ?? throw new NotFoundException("Qore TokenUrl not configured.");

            var clientId = _configuration["QoreSettings:ClientId"] ?? throw new NotFoundException("Qore ClientId not configured.");

            var clientSecret = _configuration["QoreSettings:ClientSecret"] ?? throw new NotFoundException("Qore ClientSecret not configured.");

            var client = _httpClientFactory.CreateClient();

            var authRequest = new VerifyMeAuthRequest
            {
                clientId = clientId,
                clientSecret = clientSecret
            };

            var content = new StringContent( JsonConvert.SerializeObject(authRequest),Encoding.UTF8, "application/json");

            var response = client.PostAsync($"{tokenUrl}", content).Result;

            if (!response.IsSuccessStatusCode)
            {
                _logger.LogError("Failed to authenticate with Qore API");
                throw new Exception("Authentication failed");
            }

            var responseContent = await response.Content.ReadAsStringAsync();

            var result = JsonConvert.DeserializeObject<VerifyMeAuthResponse>(responseContent);

            return result?.AccessToken ?? throw new Exception("Token not returned from Qore API");
        }
    }
}
