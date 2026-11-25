using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using AbokiFx_bdc.Infrastructure.Integrations.Monnify.Models;
using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AbokiFx_bdc.Infrastructure.Integrations.Monnify.Handlers
{
    /// <summary>
    /// Delegating handler that automatically obtains and caches a Monnify Bearer token
    /// via the Basic-Auth login endpoint, then injects it into every outgoing request.
    /// </summary>
    public class MonnifyApiHandler(IHttpClientFactory httpClientFactory, IConfiguration configuration, IMemoryCache memoryCache, ILogger<MonnifyApiHandler> logger) : DelegatingHandler
    {
        private const string CacheKey = "MonnifyAccessToken";

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            // Skip token injection for the login endpoint itself
            var isLoginRequest = request.RequestUri?.AbsolutePath.Contains("auth/login") == true;

            if (!isLoginRequest)
            {
                var token = await GetOrRefreshTokenAsync(cancellationToken);
                if (!string.IsNullOrWhiteSpace(token))
                    request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
            }

            return await base.SendAsync(request, cancellationToken);
        }

        private async Task<string> GetOrRefreshTokenAsync(CancellationToken cancellationToken)
        {
            if (memoryCache.TryGetValue(CacheKey, out string cachedToken))
                return cachedToken;

            var apiKey    = configuration["MonnifySettings:ApiKey"];
            var secretKey = configuration["MonnifySettings:SecretKey"];
            var baseUrl   = configuration["MonnifySettings:BaseUrl"];

            if (string.IsNullOrWhiteSpace(apiKey) || string.IsNullOrWhiteSpace(secretKey) || string.IsNullOrWhiteSpace(baseUrl))
            {
                logger.LogError("Monnify API credentials are not fully configured.");
                return null;
            }

            try
            {
                var credentials = Convert.ToBase64String(Encoding.UTF8.GetBytes($"{apiKey}:{secretKey}"));

                var httpClient = httpClientFactory.CreateClient("MonnifyToken");
                var loginRequest = new HttpRequestMessage(HttpMethod.Post, $"{baseUrl.TrimEnd('/')}/api/v1/auth/login");
                loginRequest.Headers.Authorization = new AuthenticationHeaderValue("Basic", credentials);
                loginRequest.Content = new StringContent("{}", Encoding.UTF8, "application/json");

                var response = await httpClient.SendAsync(loginRequest, cancellationToken);

                if (!response.IsSuccessStatusCode)
                {
                    logger.LogError("Monnify login failed: {StatusCode}", response.StatusCode);
                    return null;
                }

                var content = await response.Content.ReadAsStringAsync(cancellationToken);
                var result  = JsonSerializer.Deserialize<MonnifyBaseResponse<MonnifyLoginResponseBody>>(content);

                if (result?.RequestSuccessful == true && result.ResponseBody != null)
                {
                    var token      = result.ResponseBody.AccessToken;
                    var expiryMins = result.ResponseBody.ExpiresIn > 0 ? result.ResponseBody.ExpiresIn - 60 : 3540; // expire 1 min early
                    memoryCache.Set(CacheKey, token, TimeSpan.FromSeconds(expiryMins));
                    return token;
                }

                logger.LogError("Monnify login response unsuccessful: {Message}", result?.ResponseMessage);
                return null;
            }
            catch (Exception ex)
            {
                logger.LogError(ex, "Exception while fetching Monnify access token.");
                return null;
            }
        }
    }
}
