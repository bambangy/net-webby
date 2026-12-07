using Microsoft.AspNetCore.Mvc.Razor;
using Microsoft.Extensions.DependencyInjection;
using Webby.Core.Contract.Theming;

namespace Webby.Core.Theme
{
    public static class ThemeServiceCollectionExtensions
    {
        public static IServiceCollection AddCoreTheme(this IServiceCollection services)
        {
            services.AddScoped<IThemeService, ThemeService>();

            services.Configure<RazorViewEngineOptions>(options =>
            {
                options.ViewLocationExpanders.Add(new ThemeViewLocationExpander());
            });

            return services;
        }
    }
}
