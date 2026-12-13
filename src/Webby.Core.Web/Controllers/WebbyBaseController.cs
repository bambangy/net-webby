using Microsoft.AspNetCore.Mvc;
using Webby.Core.Contract.Platform;
using Webby.Core.Contract.Security;
using Webby.Core.Shared;

namespace Webby.Core.Web.Controllers
{
    /// <summary>
    /// Optional convenience base for conventional (non-Area) controllers.
    /// Cross-cutting view data (site branding etc.) is provided via
    /// <see cref="ViewComponents.SiteBrandingViewComponent"/> instead, since module Areas
    /// won't necessarily derive from this base class — the wrappers here are opt-in helpers for
    /// the common shape of an MVC response (JSON envelopes, <see cref="IResultStatus"/> ->
    /// ModelState, flash messages, error-page redirects, platform detection), not required scaffolding.
    /// </summary>
    public abstract class WebbyBaseController : Controller
    {
        private const string FlashSuccessKey = "Webby.Flash.Success";
        private const string FlashErrorKey = "Webby.Flash.Error";

        protected WebbyBaseController(ICurrentUserService currentUser, IClientPlatformAccessor clientPlatform)
        {
            CurrentUser = currentUser;
            ClientPlatform = clientPlatform;
        }

        protected ICurrentUserService CurrentUser { get; }
        protected IClientPlatformAccessor ClientPlatform { get; }

        protected Guid? CurrentUserId => CurrentUser.UserId;

        /// <summary>Redirects to Webby.Core.Web's generic, module-independent error page for the given status code.</summary>
        protected IActionResult RedirectToError(int statusCode) => Redirect($"/error/{statusCode}");

        /// <summary>Copies an <see cref="IResultStatus"/>'s errors into ModelState, keyed by each error's <see cref="IErrorState.Code"/>.</summary>
        protected void AddModelErrors(IResultStatus result)
        {
            foreach (var error in result.Errors)
            {
                ModelState.AddModelError(error.Code.Value, error.FriendlyMessage ?? error.Message);
            }
        }

        /// <summary>Uniform JSON success envelope for AJAX-style actions.</summary>
        protected IActionResult JsonSuccess(object? data = null, string? message = null)
            => Json(new { success = true, message, data });

        /// <summary>Uniform JSON failure envelope built from an <see cref="IResultStatus"/>.</summary>
        protected IActionResult JsonFailure(IResultStatus result)
            => Json(new
            {
                success = false,
                message = result.Message,
                errors = result.Errors.Select(e => new { code = e.Code.Value, message = e.FriendlyMessage ?? e.Message }),
            });

        /// <summary>Flashes a one-time success message, read back on the next request via TempData["Webby.Flash.Success"].</summary>
        protected void FlashSuccess(string message) => TempData[FlashSuccessKey] = message;

        /// <summary>Flashes a one-time error message, read back on the next request via TempData["Webby.Flash.Error"].</summary>
        protected void FlashError(string message) => TempData[FlashErrorKey] = message;
    }
}
