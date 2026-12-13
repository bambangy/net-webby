using Microsoft.AspNetCore.Http;
using Microsoft.Extensions.Logging;

namespace Webby.Core.Web.Diagnostics
{
    /// <summary>
    /// Reads <c>X-Correlation-Id</c> off the request if present, otherwise generates one; stores
    /// it on <c>HttpContext.Items</c> for <see cref="HttpCorrelationIdAccessor"/>, echoes it back
    /// on the response, and wraps the rest of the pipeline in an <see cref="ILogger"/> scope so
    /// every log line written while handling this request carries it. Place before
    /// <c>UseRouting()</c> (see <c>app.UseWebbyCorrelationId()</c>) so even a request that never
    /// reaches a controller (e.g. a 404) is still correlated.
    /// </summary>
    public sealed class CorrelationIdMiddleware
    {
        public const string HeaderName = "X-Correlation-Id";
        public const string ItemsKey = "Webby.CorrelationId";

        private readonly RequestDelegate _next;
        private readonly ILogger<CorrelationIdMiddleware> _logger;

        public CorrelationIdMiddleware(RequestDelegate next, ILogger<CorrelationIdMiddleware> logger)
        {
            _next = next;
            _logger = logger;
        }

        public async Task InvokeAsync(HttpContext context)
        {
            var correlationId = context.Request.Headers.TryGetValue(HeaderName, out var header) && !string.IsNullOrWhiteSpace(header)
                ? header.ToString()
                : Guid.NewGuid().ToString("n");

            context.Items[ItemsKey] = correlationId;
            context.Response.Headers[HeaderName] = correlationId;

            using (_logger.BeginScope(new Dictionary<string, object> { ["CorrelationId"] = correlationId }))
            {
                await _next(context);
            }
        }
    }
}
