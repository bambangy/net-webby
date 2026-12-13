using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Filters;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Webby.Core.Shared.Enums;
using Webby.Core.Shared.Exceptions;
using Webby.Core.Web.Http;

namespace Webby.Core.Web.Filters
{
    /// <summary>
    /// Single, module-independent place that turns an unhandled controller-action exception into
    /// the matching HTTP status-code response, so <c>app.UseStatusCodePagesWithReExecute</c> can
    /// re-execute it against <see cref="Controllers.ErrorController"/> — or, for an AJAX/JSON
    /// request, a JSON envelope with that same status code, instead of each module writing its own
    /// try/catch-and-respond per action. Registered globally by
    /// <see cref="Modules.WebModuleExtensions.AddWebbyWebModules(Microsoft.Extensions.DependencyInjection.IServiceCollection, Microsoft.Extensions.Configuration.IConfiguration, System.Collections.Generic.IEnumerable{Webby.Core.Contract.Modules.IModule}, System.Action{WebbyExceptionFilterOptions}?, System.Action{Platform.WebbyPlatformRoutingOptions}?)"/>.
    /// Complements, rather than replaces, the pipeline-level <c>app.UseExceptionHandler(...)</c> in
    /// Presentation.Web's Program.cs: this filter only sees exceptions raised inside MVC action
    /// execution; anything outside that (middleware, routing) still falls through to the pipeline handler.
    /// </summary>
    public sealed class WebbyExceptionFilter : IExceptionFilter
    {
        private readonly WebbyExceptionFilterOptions _options;
        private readonly IHostEnvironment _environment;
        private readonly ILogger<WebbyExceptionFilter> _logger;

        public WebbyExceptionFilter(
            IOptions<WebbyExceptionFilterOptions> options,
            IHostEnvironment environment,
            ILogger<WebbyExceptionFilter> logger)
        {
            _options = options.Value;
            _environment = environment;
            _logger = logger;
        }

        public void OnException(ExceptionContext context)
        {
            if (_options.SuppressInDevelopment && _environment.IsDevelopment())
            {
                return;
            }

            var statusCode = ResolveStatusCode(context.Exception);
            _logger.LogError(context.Exception, "Unhandled action exception mapped to status code {StatusCode}", statusCode);

            // A bare StatusCodeResult writes no body — app.UseStatusCodePagesWithReExecute("/error/{0}")
            // then re-executes the pipeline at "/error/{statusCode}" against ErrorController, and the
            // client sees that status code on its *original* request (no 302 round trip, no masking it as 200).
            context.Result = context.HttpContext.Request.IsAjaxOrJsonRequest()
                ? new JsonResult(BuildPayload(context.Exception)) { StatusCode = statusCode }
                : new StatusCodeResult(statusCode);

            context.ExceptionHandled = true;
        }

        private int ResolveStatusCode(Exception exception)
        {
            for (var type = exception.GetType(); type is not null; type = type.BaseType)
            {
                if (_options.StatusCodesByExceptionType.TryGetValue(type, out var statusCode))
                {
                    return statusCode;
                }
            }

            return _options.UnhandledStatusCode;
        }

        private static object BuildPayload(Exception exception) => exception is WebbyException webbyException
            ? new { success = false, code = webbyException.Code.Value, message = webbyException.FriendlyMessage ?? webbyException.Message }
            : new { success = false, code = ErrorCode.UnhandledError.Value, message = "An unexpected error occurred." };
    }
}
