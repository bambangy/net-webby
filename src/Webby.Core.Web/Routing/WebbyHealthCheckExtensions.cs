using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Routing;

namespace Webby.Core.Web.Routing
{
    public static class WebbyHealthCheckExtensions
    {
        /// <summary>
        /// Maps the aggregate health endpoint (every check any module registered via
        /// <c>Webby.Core.Data.HealthChecks.WebbyHealthCheckExtensions.AddWebbyDbContextCheck</c> or
        /// a plain <c>IHealthChecksBuilder</c> call) at <paramref name="pattern"/>. A 200 response
        /// body is the aggregate status text ("Healthy"/"Degraded"/"Unhealthy") — swap in a custom
        /// <c>ResponseWriter</c> on <see cref="HealthCheckOptions"/> if per-check detail is needed.
        /// </summary>
        public static IEndpointRouteBuilder MapWebbyHealthChecks(this IEndpointRouteBuilder endpoints, string pattern = "/health")
        {
            endpoints.MapHealthChecks(pattern);
            return endpoints;
        }
    }
}
