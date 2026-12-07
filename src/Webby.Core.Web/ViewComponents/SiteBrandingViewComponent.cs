using Microsoft.AspNetCore.Mvc;
using Webby.Core.Contract.Settings;

namespace Webby.Core.Web.ViewComponents
{
    public class SiteBrandingViewComponent : ViewComponent
    {
        private readonly ISettingsAccessor _settingsAccessor;

        public SiteBrandingViewComponent(ISettingsAccessor settingsAccessor)
        {
            _settingsAccessor = settingsAccessor;
        }

        public IViewComponentResult Invoke()
        {
            var model = new SiteBrandingViewModel(
                _settingsAccessor.Get("Site:Title", "Webby"),
                _settingsAccessor.Get("Site:Tagline", string.Empty));

            return View(model);
        }
    }

    public sealed record SiteBrandingViewModel(string Title, string Tagline);
}
