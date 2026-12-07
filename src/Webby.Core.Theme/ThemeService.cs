using Webby.Core.Contract.Settings;
using Webby.Core.Contract.Theming;

namespace Webby.Core.Theme
{
    public class ThemeService : IThemeService
    {
        private const string ActiveThemeKey = "Theme:Active";
        private const string DefaultThemeName = "default";

        private readonly ISettingsAccessor _settingsAccessor;

        public ThemeService(ISettingsAccessor settingsAccessor)
        {
            _settingsAccessor = settingsAccessor;
        }

        public Task<string> GetActiveThemeNameAsync(CancellationToken ct = default)
            => Task.FromResult(_settingsAccessor.Get(ActiveThemeKey, DefaultThemeName));
    }
}
