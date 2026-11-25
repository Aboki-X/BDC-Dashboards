using System.Net;
namespace AbokiFx_bdc.SharedKernel.Configurations.Exceptions
{
    public class UnhandledException : BaseException
    {
        public UnhandledException(string msg, object? details = null) : base(msg, details)
        {
        }

        public override HttpStatusCode StatusCode => HttpStatusCode.InternalServerError;
    }
}
