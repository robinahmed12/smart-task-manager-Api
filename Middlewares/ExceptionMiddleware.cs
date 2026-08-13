using System.Text.Json;
using TaskManagerApi.Common;

namespace TaskManagerApi.Middlewares
{
    /// <summary>
    /// Catches exceptions thrown anywhere in the pipeline and converts them into a
    /// consistent JSON ApiResponse, instead of leaking stack traces or raw 500s.
    /// </summary>
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly ILogger<ExceptionMiddleware> _logger;
        private readonly IHostEnvironment _env;

        public ExceptionMiddleware(RequestDelegate next, ILogger<ExceptionMiddleware> logger, IHostEnvironment env)
        {
            _next = next;
            _logger = logger;
            _env = env;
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
            context.Response.ContentType = "application/json";

            var (statusCode, message, errors) = exception switch
            {
                AppException appEx => (appEx.StatusCode, appEx.Message,
                    appEx is ValidationAppException vex ? vex.Errors : null),
                _ => (StatusCodes.Status500InternalServerError, "An unexpected error occurred.", (List<string>?)null)
            };

            if (statusCode == StatusCodes.Status500InternalServerError)
                _logger.LogError(exception, "Unhandled exception");
            else
                _logger.LogWarning(exception, "Handled exception: {Message}", exception.Message);

            context.Response.StatusCode = statusCode;

            var response = ApiResponse<object>.FailureResponse(
                message,
                errors ?? (_env.IsDevelopment() && statusCode == 500 ? new List<string> { exception.ToString() } : null));

            var json = JsonSerializer.Serialize(response, new JsonSerializerOptions
            {
                PropertyNamingPolicy = JsonNamingPolicy.CamelCase
            });

            await context.Response.WriteAsync(json);
        }
    }
}
