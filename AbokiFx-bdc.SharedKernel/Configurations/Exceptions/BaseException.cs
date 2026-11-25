using System.Net;

namespace AbokiFx_bdc.SharedKernel.Configurations.Exceptions
{
    public abstract class BaseException : Exception
    {
        public object? Details { get; set; }

        public abstract HttpStatusCode StatusCode { get; }

        protected BaseException(string msg, object? details = null) : base(msg)
        {
            Details = details;
        }

        protected BaseException(string msg, Exception inner, object? details = null) : base(msg, inner)
        {
            Details = details;
        }
    }

    public class ErrorResponse
    {
        public string? Message { get; set; }
        public object? Data { get; set; }
    }
}
