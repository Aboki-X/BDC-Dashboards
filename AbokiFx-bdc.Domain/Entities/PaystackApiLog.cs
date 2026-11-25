namespace AbokiFx_bdc.Domain.Entities
{
    public class PaystackApiLog
    {
        public string Id { get; set; } = Guid.NewGuid().ToString();

        public string Endpoint { get; set; } // The API endpoint path

        public string HttpMethod { get; set; } // GET, POST, PUT, DELETE, etc.

        public string RequestPayload { get; set; } // Request body as JSON string

        public string ResponsePayload { get; set; } // Response body as JSON string

        public string ResponseCode { get; set; } // HTTP status code (200, 400, 502, etc.)

        public DateTime CreatedAt { get; set; } = DateTime.UtcNow;

        public string RequestHeaders { get; set; } // Request headers (excluding sensitive data like Authorization)

        public string ResponseHeaders { get; set; } // Response headers

        public long? ResponseTimeMs { get; set; } // Time taken to get response in milliseconds

        public bool IsSuccess { get; set; } // Whether the request was successful (2xx status code)

        public string ErrorMessage { get; set; } // Error message if any exception occurred

        public string CorrelationId { get; set; } // For tracking related requests
    }
}
