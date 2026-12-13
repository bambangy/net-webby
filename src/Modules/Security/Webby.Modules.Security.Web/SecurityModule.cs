using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Webby.Core.Adapter;
using Webby.Core.Contract.Modules;
using Webby.Core.Contract.Security;
using Webby.Core.Data;
using Webby.Core.Data.HealthChecks;
using Webby.Modules.Security.Domain.Repositories;
using Webby.Modules.Security.Infrastructure.Data;
using Webby.Modules.Security.Infrastructure.Repositories;
using Webby.Modules.Security.Infrastructure.Security;
using Webby.Modules.Security.Infrastructure.Services;
using Webby.Modules.Security.Shared;

namespace Webby.Modules.Security.Web
{
    public class SecurityModule : IModule
    {
        public string Name => "Security";

        public void RegisterServices(IServiceCollection services, IConfiguration configuration)
        {
            // Shared single database — same section every module binds from; isolation comes from
            // SecurityDbContext.ModuleSchemaName ("security"), not from a separate connection string.
            var dbOptions = configuration.GetSection("Database").Get<DatabaseProviderOptions>()
                ?? throw new InvalidOperationException("Missing Database configuration.");

            services.AddDbContext<SecurityDbContext>(options =>
                options.UseWebbyProvider(dbOptions, migrationsAssembly: "Webby.Modules.Security.Infrastructure"));
            services.AddHealthChecks().AddWebbyDbContextCheck<SecurityDbContext>("security-db");

            services.AddHttpContextAccessor();
            services.AddScoped<ISecurityUserRepository, SecurityUserRepository>();
            services.AddScoped<IPasswordHasher, Pbkdf2PasswordHasher>();
            services.AddScoped<ICurrentUserService, CurrentUserService>();
            services.AddScoped<IAuthService, AuthService>();

            services.AddAuthentication(SecurityConstants.AuthScheme)
                .AddCookie(SecurityConstants.AuthScheme, options =>
                {
                    options.LoginPath = "/Security/Account/Login";
                    options.LogoutPath = "/Security/Account/Logout";
                });
        }

        public void MapEndpoints(IEndpointRouteBuilder endpoints)
        {
            // Literal area-prefixed pattern (not "{area:exists}/...") so this route's shape never
            // overlaps with another module's area route — two modules both using "{area:exists}/..."
            // with different controller/action defaults would make any URL that omits segments
            // (e.g. "/Security" alone) ambiguous between them.
            endpoints.MapControllerRoute(
                name: "security_area",
                pattern: $"{SecurityConstants.AreaName}/{{controller=Account}}/{{action=Login}}/{{id?}}",
                defaults: new { area = SecurityConstants.AreaName });
        }
    }
}
