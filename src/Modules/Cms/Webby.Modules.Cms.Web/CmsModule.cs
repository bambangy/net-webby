using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Webby.Core.Adapter;
using Webby.Core.Contract.Modules;
using Webby.Core.Data;
using Webby.Core.Data.HealthChecks;
using Webby.Modules.Cms.Domain.Repositories;
using Webby.Modules.Cms.Infrastructure.Data;
using Webby.Modules.Cms.Infrastructure.Repositories;
using Webby.Modules.Cms.Shared;

namespace Webby.Modules.Cms.Web
{
    public class CmsModule : IModule
    {
        public string Name => "Cms";

        public void RegisterServices(IServiceCollection services, IConfiguration configuration)
        {
            // Shared single database — same section every module binds from; isolation comes from
            // CmsDbContext.ModuleSchemaName ("cms"), not from a separate connection string.
            var dbOptions = configuration.GetSection("Database").Get<DatabaseProviderOptions>()
                ?? throw new InvalidOperationException("Missing Database configuration.");

            services.AddDbContext<CmsDbContext>(options =>
                options.UseWebbyProvider(dbOptions, migrationsAssembly: "Webby.Modules.Cms.Infrastructure"));
            services.AddHealthChecks().AddWebbyDbContextCheck<CmsDbContext>("cms-db");

            services.AddScoped<ICategoryRepository, CategoryRepository>();
            services.AddScoped<IPostRepository, PostRepository>();
            services.AddScoped<IPageRepository, PageRepository>();
        }

        public void MapEndpoints(IEndpointRouteBuilder endpoints)
        {
            // More specific than the catch-all area route below, so "/Cms/Page/{slug}" resolves to
            // PagesController.Details(slug) instead of being parsed as controller=Page/action=slug.
            endpoints.MapControllerRoute(
                name: "cms_page_by_slug",
                pattern: $"{CmsConstants.AreaName}/Page/{{slug}}",
                defaults: new { area = CmsConstants.AreaName, controller = "Pages", action = "Details" });

            // Literal area-prefixed pattern (not "{area:exists}/...") — see SecurityModule.MapEndpoints
            // for why: it keeps this route's shape from overlapping with another module's area route.
            endpoints.MapControllerRoute(
                name: "cms_area",
                pattern: $"{CmsConstants.AreaName}/{{controller=Home}}/{{action=Index}}/{{id?}}",
                defaults: new { area = CmsConstants.AreaName });
        }
    }
}
