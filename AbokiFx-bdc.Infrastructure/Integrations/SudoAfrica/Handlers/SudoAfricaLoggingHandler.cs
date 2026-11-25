using Microsoft.Extensions.Logging;

namespace AbokiFx_bdc.Infrastructure.Integrations.SudoAfrica.Handlers
{
    public class SudoAfricaLoggingHandler(ILogger<SudoAfricaLoggingHandler> logger) : DelegatingHandler
    {
        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            logger.LogInformation("Sending SudoAfrica request: {Method} {Uri}", request.Method, request.RequestUri);
            var response = await base.SendAsync(request, cancellationToken);
            logger.LogInformation("Received SudoAfrica response: {StatusCode}", response.StatusCode);
            return response;
        }
    }
}
