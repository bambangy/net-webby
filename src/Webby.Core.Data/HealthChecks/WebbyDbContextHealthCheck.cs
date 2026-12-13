using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Diagnostics.HealthChecks;

namespace Webby.Core.Data.HealthChecks
{
    /// <summary>
    /// Generic "can this module's database be reached" check — just
    /// <see cref="DatabaseFacade.CanConnectAsync(CancellationToken)"/>, provider-agnostic like the
    /// rest of Core.Data. Registered per module via
    /// <see cref="WebbyHealthCheckExtensions.AddWebbyDbContextCheck{TContext}"/>.
    /// </summary>
    public sealed class WebbyDbContextHealthCheck<TContext> : IHealthCheck where TContext : DbContext
    {
        private readonly TContext _context;

        public WebbyDbContextHealthCheck(TContext context)
        {
            _context = context;
        }

        public async Task<HealthCheckResult> CheckHealthAsync(HealthCheckContext context, CancellationToken cancellationToken = default)
        {
            return await _context.Database.CanConnectAsync(cancellationToken)
                ? HealthCheckResult.Healthy()
                : HealthCheckResult.Unhealthy($"Cannot connect to the database for {typeof(TContext).Name}.");
        }
    }
}
