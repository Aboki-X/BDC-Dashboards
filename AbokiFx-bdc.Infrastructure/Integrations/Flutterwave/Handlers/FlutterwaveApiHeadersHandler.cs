using Microsoft.Extensions.Configuration;

namespace AbokiFx_bdc.Infrastructure.Integrations.Flutterwave.Handlers
{
    public class FlutterwaveApiHeadersHandler : DelegatingHandler
    {
        private readonly IConfiguration _configuration;

        public FlutterwaveApiHeadersHandler(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            request.Headers.TryAddWithoutValidation("X-Trace-Id", new Guid().ToString());

            return base.SendAsync(request, cancellationToken);
        }
    }
}
