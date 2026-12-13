using Microsoft.AspNetCore.Http;
using Webby.Core.Shared.Exceptions;

namespace Webby.Core.Web.Filters
{
    /// <summary>
    /// Maps exception types thrown from a controller action to the HTTP status code
    /// <see cref="WebbyExceptionFilter"/> should respond with, for a non-AJAX request, as a bare
    /// <see cref="Microsoft.AspNetCore.Mvc.StatusCodeResult"/> — which
    /// <c>app.UseStatusCodePagesWithReExecute("/error/{0}")</c> (wired in Presentation.Web's
    /// Program.cs) then re-executes against <see cref="Controllers.ErrorController"/>'s matching
    /// action at <c>/error/{statusCode}</c>, so the client's original request keeps the correct
    /// status code (400/401/403/404/500/...) instead of a 302 to an error page that would show 200.
    /// Seeded with Webby.Core.Shared.Exceptions' own types; a module adds its own mappings via
    /// <see cref="MapStatusCode{TException}"/> in its <c>IModule.RegisterServices</c> (e.g.
    /// <c>services.Configure&lt;WebbyExceptionFilterOptions&gt;(o =&gt;
    /// o.MapStatusCode&lt;MyModuleException&gt;(409))</c>), or via the <c>configureExceptionHandling</c>
    /// callback on <c>AddWebbyWebModules</c>. <see cref="Controllers.ErrorController"/> needs a
    /// matching <c>[HttpGet("{statusCode}")]</c> action for any status code added here, or the
    /// re-execute itself 404s.
    /// </summary>
    public sealed class WebbyExceptionFilterOptions
    {
        public IDictionary<Type, int> StatusCodesByExceptionType { get; } = new Dictionary<Type, int>
        {
            [typeof(BadRequestException)] = StatusCodes.Status400BadRequest,
            [typeof(UnauthorizedException)] = StatusCodes.Status401Unauthorized,
            [typeof(ForbiddenException)] = StatusCodes.Status403Forbidden,
            [typeof(NotFoundException)] = StatusCodes.Status404NotFound,
            [typeof(InternalServerException)] = StatusCodes.Status500InternalServerError,
        };

        /// <summary>Status code used when no entry in <see cref="StatusCodesByExceptionType"/> matches the exception (or any of its base types).</summary>
        public int UnhandledStatusCode { get; set; } = StatusCodes.Status500InternalServerError;

        /// <summary>
        /// When true (the default), the filter does nothing in the Development environment, so the
        /// framework's own developer exception page shows the real stack trace instead of an error page.
        /// </summary>
        public bool SuppressInDevelopment { get; set; } = true;

        public void MapStatusCode<TException>(int statusCode) where TException : Exception
            => StatusCodesByExceptionType[typeof(TException)] = statusCode;
    }
}
