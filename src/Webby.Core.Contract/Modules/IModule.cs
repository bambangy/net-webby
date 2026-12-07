using Microsoft.AspNetCore.Routing;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace Webby.Core.Contract.Modules
{
    public interface IModule
    {
        string Name { get; }

        void RegisterServices(IServiceCollection services, IConfiguration configuration);

        void MapEndpoints(IEndpointRouteBuilder endpoints);
    }
}
