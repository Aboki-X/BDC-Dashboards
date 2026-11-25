using System.Net.Http.Headers;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.Logging;

namespace AbokiFx_bdc.Infrastructure.Integrations.SudoAfrica.Handlers
{
    /// <summary>
    /// Delegating handler that injects the SudoAfrica Bearer API key into all outgoing HTTP requests.
    /// </summary>
    public class SudoAfricaApiHandler(IConfiguration configuration, ILogger<SudoAfricaApiHandler> logger) : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var apiKey = configuration["SudoAfricaSettings:ApiKey"];
            if (string.IsNullOrWhiteSpace(apiKey))
            {
                logger.LogWarning("SudoAfrica API key is not configured.");
            }
            else
            {
                request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", apiKey.Trim());
            }

            return await base.SendAsync(request, cancellationToken);
        }
    }
}
