using System.Net;

namespace AbokiFx_bdc.SharedKernel.Configurations.Exceptions
{
    public class NotFoundException : BaseException
    {
        public NotFoundException(string msg, object? details = null) : base(msg, details)
        {
        }

        public override HttpStatusCode StatusCode => HttpStatusCode.NotFound;
    }
}
