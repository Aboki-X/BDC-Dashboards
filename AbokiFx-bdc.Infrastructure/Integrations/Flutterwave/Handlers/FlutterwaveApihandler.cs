using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;
using System.Net.Http.Headers;
using System.Text.Json;
using AbokiFx_bdc.Infrastructure.Integrations.Flutterwave.Models;

namespace AbokiFx_bdc.Infrastructure.Integrations.Flutterwave.Handlers
{
    public class FlutterwaveApihandler : DelegatingHandler
    {
        private readonly IConfiguration _configuration;
        private readonly ILogger<FlutterwaveApihandler> _logger;
        private readonly IHttpClientFactory _httpClient;
        private readonly IMemoryCache _cache;
        private const string CacheKey = "FlutterwaveApiAccessToken";

        public FlutterwaveApihandler(IConfiguration configuration, ILogger<FlutterwaveApihandler> logger, IHttpClientFactory httpClientFactory,IMemoryCache cache)
        {
            _configuration = configuration;
            _logger = logger;
            _httpClient = httpClientFactory;
            _cache = cache;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var token = await GetBearerTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }
            return await base.SendAsync(request, cancellationToken);
        }

        private async Task<string> GetBearerTokenAsync()
        {
            if (_cache.TryGetValue(CacheKey, out string token))
            {
                return token;
            }

            var clientId = _configuration["FlutterwaveSettings:ClientId"] ?? throw new InvalidOperationException("ClientId is not configured.");
            var clientSecret = _configuration["FlutterwaveSettings:ClientSecret"] ?? throw new InvalidOperationException("ClientSecret is not configured.");
            var grantType = _configuration["FlutterwaveSettings:GrantType"] ?? throw new InvalidOperationException("GrantType is not configured.");
            var tokenUrl = _configuration["FlutterwaveSettings:TokenUrl"] ?? throw new InvalidOperationException("TokenUrl is not configured.");

            if (string.IsNullOrEmpty(clientId) || string.IsNullOrEmpty(clientSecret) || string.IsNullOrEmpty(grantType))
            {
                throw new InvalidOperationException("One or more required FlutterwaveSettings are missing or empty.");
            }

            var form = new Dictionary<string, string>
            {
                ["client_secret"] = clientSecret,
                ["client_id"] = clientId,
                ["grant_type"] = grantType
            };

            var client = _httpClient.CreateClient("FlutterwaveToken");
            client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));

            try
            {
                var content = new FormUrlEncodedContent(form);

                // Log request
                var requestBody = await content.ReadAsStringAsync();

                // Recreate content because the stream may have been consumed
                content = new FormUrlEncodedContent(form);

                var response = await client.PostAsync(tokenUrl, content);

                var responseBody = await response.Content.ReadAsStringAsync();

                response.EnsureSuccessStatusCode();

                var tokenResponse = JsonSerializer.Deserialize<TokenResponse>(responseBody,
                    new JsonSerializerOptions
                    {
                        PropertyNameCaseInsensitive = true
                    });

                if (!string.IsNullOrWhiteSpace(tokenResponse?.access_token))
                {
                    var cacheDuration = tokenResponse.expires_in > 60
                        ? tokenResponse.expires_in - 60
                        : tokenResponse.expires_in;

                    _cache.Set(CacheKey, tokenResponse.access_token, TimeSpan.FromSeconds(cacheDuration));

                    _logger.LogInformation("Token cached for {Duration} seconds", cacheDuration);
                }

                return tokenResponse?.access_token ?? throw new Exception("Access token was null or empty.");
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve bearer token from {TokenUrl}", tokenUrl);

                throw;
            }
        }

    }
}
