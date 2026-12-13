using Microsoft.AspNetCore.Http;

namespace Webby.Core.Web.Http
{
    /// <summary>
    /// Small, reusable MVC/HTTP toolkit helpers that don't belong on a specific controller or
    /// filter — grow this alongside <see cref="Filters.WebbyExceptionFilter"/> and
    /// <see cref="Controllers.WebbyBaseController"/> rather than duplicating the same check in each.
    /// </summary>
    public static class RequestExtensions
    {
        /// <summary>
        /// True for an XHR (<c>X-Requested-With: XMLHttpRequest</c>) or an explicit
        /// <c>Accept: application/json</c> request — used to decide whether a failure should
        /// redirect to an error page or return a JSON envelope instead.
        /// </summary>
        public static bool IsAjaxOrJsonRequest(this HttpRequest request)
            => string.Equals(request.Headers["X-Requested-With"], "XMLHttpRequest", StringComparison.OrdinalIgnoreCase)
               || request.Headers.Accept.Any(value => value is not null
                   && value.Contains("application/json", StringComparison.OrdinalIgnoreCase));
    }
}
