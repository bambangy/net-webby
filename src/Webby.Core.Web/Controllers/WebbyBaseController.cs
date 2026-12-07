using Microsoft.AspNetCore.Mvc;
using Webby.Core.Contract.Security;

namespace Webby.Core.Web.Controllers
{
    /// <summary>
    /// Optional convenience base for conventional (non-Area) controllers.
    /// Deliberately thin — cross-cutting view data (site branding etc.) is provided via
    /// <see cref="ViewComponents.SiteBrandingViewComponent"/> instead, since module Areas
    /// won't necessarily derive from this base class.
    /// </summary>
    public abstract class WebbyBaseController : Controller
    {
        protected WebbyBaseController(ICurrentUserService currentUser)
        {
            CurrentUser = currentUser;
        }

        protected ICurrentUserService CurrentUser { get; }
    }
}
