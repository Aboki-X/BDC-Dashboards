using AbokiFx_bdc.Application.Dto;
using AbokiFx_bdc.SharedKernel.Configurations.Exceptions;
using Serilog;
using System.Net;
using System.Text.Json;

namespace AbokiFx_bdc.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly Serilog.ILogger _logger;

        public GlobalExceptionMiddleware(RequestDelegate next)
        {
            _next = next;
            _logger = Log.ForContext<GlobalExceptionMiddleware>();
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                await _next(context);
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex);
            }
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception exception)
        {
            var (statusCode, message) = exception switch
            {
                BaseException baseEx => ((HttpStatusCode)baseEx.StatusCode, baseEx.Message),
                ArgumentException or InvalidOperationException => (HttpStatusCode.BadRequest, exception.Message),
                UnauthorizedAccessException => (HttpStatusCode.Unauthorized, "Unauthorized access."),
                KeyNotFoundException => (HttpStatusCode.NotFound, exception.Message),
                _ => (HttpStatusCode.InternalServerError, "An unexpected error occurred. Please try again later.")
            };

            _logger.Error(
                exception,
                "Unhandled exception on {Method} {Path}. StatusCode: {StatusCode}",
                context.Request.Method,
                context.Request.Path,
                (int)statusCode);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = (int)statusCode;

            var response = ResponseDto<object>.Fail(message, (int)statusCode);
            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(json);
        }
    }
}
