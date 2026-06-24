using System.Net;
using System.Text.Json;

namespace ElRehabPrinting.API.Middleware
{
    public class GlobalExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<GlobalExceptionMiddleware> _logger;

        public GlobalExceptionMiddleware(RequestDelegate next,
            ILogger<GlobalExceptionMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext ctx)
        {
            try
            {
                await _next(ctx);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unhandled exception — TraceId: {TraceId}", ctx.TraceIdentifier);
                await HandleExceptionAsync(ctx, ex);
            }
        }

        private static async Task HandleExceptionAsync(HttpContext ctx, Exception ex)
        {
            var (statusCode, errorCode) = ex switch
            {
                KeyNotFoundException => (HttpStatusCode.NotFound, "RESOURCE_NOT_FOUND"),
                UnauthorizedAccessException => (HttpStatusCode.Forbidden, "AUTH_FORBIDDEN"),
                InvalidOperationException => (HttpStatusCode.Conflict, "BUSINESS_RULE_VIOLATION"),
                ArgumentException => (HttpStatusCode.UnprocessableEntity, "VALIDATION_ERROR"),
                _ => (HttpStatusCode.InternalServerError, "INTERNAL_ERROR"),
            };

            ctx.Response.StatusCode = (int)statusCode;
            ctx.Response.ContentType = "application/problem+json";

            var response = new
            {
                status = (int)statusCode,
                type = errorCode,
                title = ex.Message,
                traceId = ctx.TraceIdentifier,
            };

            var json = JsonSerializer.Serialize(response,
                new JsonSerializerOptions { PropertyNamingPolicy = JsonNamingPolicy.CamelCase });

            await ctx.Response.WriteAsync(json);
        }
    }
}