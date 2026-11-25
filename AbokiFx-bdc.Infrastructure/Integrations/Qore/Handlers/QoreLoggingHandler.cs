using AbokiFx_bdc.Domain.Contracts;
using AbokiFx_bdc.Domain.Entities;
using Serilog;

namespace AbokiFx_bdc.Infrastructure.Integrations.Qore.Handlers
{
    internal class QoreLoggingHandler : DelegatingHandler
    {
        private readonly IUnitOfWork _unitOfWork;

        public QoreLoggingHandler(IUnitOfWork unitOfWork)
        {
            _unitOfWork = unitOfWork;
        }

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            var startTime = DateTime.UtcNow;
            var requestBody = string.Empty;
            var requestHeaders = string.Empty;

            // Log request method and URL
            Log.Information("Qore Request: {Method} {Url}", request.Method, request.RequestUri);

            string endpointName = request.RequestUri?.AbsolutePath ?? string.Empty;

            // Log headers safely (redact authorization)
            var headersList = new List<string>();
            foreach (var header in request.Headers)
            {
                if (header.Key.Equals("Authorization", StringComparison.OrdinalIgnoreCase))
                {
                    Log.Information("Qore Header: {Key} = ***REDACTED***", header.Key);
                    headersList.Add($"{header.Key}: ***REDACTED***");
                }
                else
                {
                    var value = string.Join(",", header.Value);
                    Log.Information("Qore Header: {Key} = {Value}", header.Key, value);
                    headersList.Add($"{header.Key}: {value}");
                }
            }
            requestHeaders = string.Join("; ", headersList);

            // Log request body (if needed)
            if (request.Content != null)
            {
                requestBody = await request.Content.ReadAsStringAsync();
            }

            var response = await base.SendAsync(request, cancellationToken);
            var responseCode = ((int)response.StatusCode).ToString();
            var responseTime = (DateTime.UtcNow - startTime).TotalMilliseconds;

            // Log response status and body
            var responseBody = await response.Content.ReadAsStringAsync();
            Log.Information("Qore Response: {StatusCode} from {Url}", response.StatusCode, request.RequestUri);
            Log.Information("Qore Response Body: {Body}", responseBody);

            _ = Task.Run(() => SaveLogAsync(endpointName, responseCode, requestBody, responseBody, request.Method.Method, requestHeaders, responseTime), cancellationToken);

            return response;
        }

        private async Task SaveLogAsync(string endpointName, string responseCode, string requestPayload, string responsePayload, string httpMethod, string requestHeaders, double responseTimeMs)
        {
            try
            {
                var log = new QoreApiLog
                {
                    Endpoint = endpointName,
                    HttpMethod = httpMethod,
                    RequestPayload = requestPayload,
                    ResponsePayload = responsePayload,
                    ResponseCode = responseCode,
                    RequestHeaders = requestHeaders,
                    CreatedAt = DateTime.UtcNow,
                    ResponseTimeMs = (long)responseTimeMs,
                    IsSuccess = int.TryParse(responseCode, out var code) && code >= 200 && code < 300,
                    CorrelationId = Guid.NewGuid().ToString()
                };

                await _unitOfWork.QoreApiLogs.AddAsync(log);
                await _unitOfWork.CommitAsync();
            }
            catch (Exception ex)
            {
                Log.Error(ex, "Failed to save Qore API log to database");
            }
        }
    }
}
