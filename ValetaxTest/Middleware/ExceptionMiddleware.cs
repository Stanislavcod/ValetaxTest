using System.Text.Json;
using ValetaxTest.Exceptions;
using ValetaxTest.Models;
using ValetaxTest.Services.Contracts;

namespace ValetaxTest.Middleware
{
    public class ExceptionMiddleware
    {
        private readonly RequestDelegate _next;
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<ExceptionMiddleware> _logger;

        public ExceptionMiddleware(RequestDelegate next, IServiceScopeFactory scopeFactory, ILogger<ExceptionMiddleware> logger)
        {
            _next = next;
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            try
            {
                context.Request.EnableBuffering();
                await _next(context);
            }
            catch (SecureException ex)
            {
                await HandleExceptionAsync(context, ex, "Secure");
            }
            catch (Exception ex)
            {
                await HandleExceptionAsync(context, ex, "Exception");
            }
        }

        private async Task<string> ReadRequestBodyAsync(HttpContext context)
        {
            if (!context.Request.Body.CanSeek)
                return string.Empty;

            context.Request.Body.Position = 0;
            using var reader = new StreamReader(context.Request.Body, leaveOpen: true);
            var body = await reader.ReadToEndAsync();
            context.Request.Body.Position = 0;

            return body;
        }

        private async Task HandleExceptionAsync(HttpContext context, Exception ex, string type)
        {
            var queryParams = context.Request.Query.ToDictionary(
                x => x.Key,
                x => x.Value.ToString()
            );

            var log = new ExceptionLog
            {
                Timestamp = DateTime.UtcNow,
                Type = type,
                Message = ex.Message,
                StackTrace = ex.StackTrace ?? string.Empty,
                QueryParameters = JsonSerializer.Serialize(queryParams),
                Body = await ReadRequestBodyAsync(context)
            };

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var logger = scope.ServiceProvider.GetRequiredService<IExceptionLogger>();
                await logger.LogAsync(log);
            }
            catch (Exception dbEx)
            {
                _logger.LogError(dbEx, "Failed to log exception to DB");
            }

            _logger.LogError(ex, "Handled {Type} exception {EventId}", type, log.EventId);

            context.Response.ContentType = "application/json";
            context.Response.StatusCode = StatusCodes.Status500InternalServerError;

            var response = type == "Secure"
                ? new
                {
                    type = "Secure",
                    id = log.EventId.ToString(),
                    data = new { message = ex.Message }
                }
                : new
                {
                    type = "Exception",
                    id = log.EventId.ToString(),
                    data = new { message = $"Internal server error ID = {log.EventId}" }
                };

            await context.Response.WriteAsync(JsonSerializer.Serialize(response));
        }
    }
}
