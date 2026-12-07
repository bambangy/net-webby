using Microsoft.Extensions.Options;
using Webby.Core.Data.Entities;
using Webby.Core.Theme;
using Webby.Core.Pipeline.Settings;
using Webby.Core.Web.Modules;
using Webby.Modules.Cms.Web;
using Webby.Modules.Security.Web;
using Webby.Presentation.Web.Options;

namespace Webby.Presentation.Web
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // Hardcoded, explicit, compile-time module list — adding Cms/Membership later is a one-line change here.
            builder.Services.AddCoreSettings(builder.Configuration);
            builder.Services.AddCoreTheme();
            builder.Services.AddIdField();
            builder.Services.AddWebbyWebModules(builder.Configuration, new SecurityModule(), new CmsModule());

            builder.Services.Configure<DefaultRouteOptions>(builder.Configuration.GetSection("DefaultRoute"));

            var app = builder.Build();

            // Ambient codec for IdField.ToString()/Parse() — set once, used wherever an entity id
            // is rendered or read back without threading DI through every call site.
            IdField.Codec = app.Services.GetRequiredService<IIdFieldCodec>();

            // Which module's Area owns the root "/" route — configurable so it can be pointed at
            // any module without a code change (DefaultRoute:Area/Controller/Action in appsettings.json).
            var defaultRoute = app.Services.GetRequiredService<IOptions<DefaultRouteOptions>>().Value;

            // Configure the HTTP request pipeline.
            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/error/unhandled");
                app.UseHsts();
            }

            // Generic, module-independent 403/404 pages (Webby.Core.Web's ErrorController) — reachable
            // regardless of which module's Area owns the default "/" route.
            app.UseStatusCodePagesWithReExecute("/error/{0}");

            app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();

            app.UseWebbyWebModules(); // maps each module's area routes
            app.MapControllerRoute(
                name: "default",
                pattern: $"{{controller={defaultRoute.Controller}}}/{{action={defaultRoute.Action}}}/{{id?}}",
                defaults: string.IsNullOrWhiteSpace(defaultRoute.Area) ? null : new { area = defaultRoute.Area })
                .WithStaticAssets();

            app.Run();
        }
    }
}
