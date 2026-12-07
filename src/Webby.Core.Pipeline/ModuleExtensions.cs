using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Webby.Core.Contract.Modules;

namespace Webby.Core.Pipeline
{
    public static class ModuleExtensions
    {
        public static IServiceCollection AddModules(
            this IServiceCollection services,
            IConfiguration configuration,
            IEnumerable<IModule> modules)
        {
            var moduleList = modules.ToList();
            services.AddSingleton<IReadOnlyList<IModule>>(moduleList);

            foreach (var module in moduleList)
            {
                module.RegisterServices(services, configuration);
            }

            return services;
        }

        public static IEndpointRouteBuilder UseModules(this IEndpointRouteBuilder endpoints)
        {
            var modules = endpoints.ServiceProvider.GetRequiredService<IReadOnlyList<IModule>>();

            foreach (var module in modules)
            {
                module.MapEndpoints(endpoints);
            }

            return endpoints;
        }
    }
}
