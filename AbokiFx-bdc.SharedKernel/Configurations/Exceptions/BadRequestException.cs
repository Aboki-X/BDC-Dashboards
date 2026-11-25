using System.Net;

namespace AbokiFx_bdc.SharedKernel.Configurations.Exceptions
{
    public class BadRequestException : BaseException
    {
        public BadRequestException(string msg, object? details = null) : base(msg, details)
        {
        }

        public override HttpStatusCode StatusCode => HttpStatusCode.BadRequest;
    }
}
