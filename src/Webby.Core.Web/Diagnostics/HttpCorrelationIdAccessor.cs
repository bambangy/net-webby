using Microsoft.AspNetCore.Http;
using Webby.Core.Contract.Diagnostics;

namespace Webby.Core.Web.Diagnostics
{
    /// <summary>
    /// Reads the id <see cref="CorrelationIdMiddleware"/> stashed on <c>HttpContext.Items</c>.
    /// Falls back to a fresh id outside a request (e.g. a background task) rather than throwing,
    /// since losing correlation there is harmless.
    /// </summary>
    public sealed class HttpCorrelationIdAccessor : ICorrelationIdAccessor
    {
        private readonly IHttpContextAccessor _httpContextAccessor;

        public HttpCorrelationIdAccessor(IHttpContextAccessor httpContextAccessor)
        {
            _httpContextAccessor = httpContextAccessor;
        }

        public string CorrelationId =>
            _httpContextAccessor.HttpContext?.Items[CorrelationIdMiddleware.ItemsKey] as string
            ?? Guid.NewGuid().ToString("n");
    }
}
