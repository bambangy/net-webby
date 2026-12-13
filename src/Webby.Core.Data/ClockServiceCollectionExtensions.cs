using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.DependencyInjection.Extensions;
using Webby.Core.Contract;

namespace Webby.Core.Data
{
    public static class ClockServiceCollectionExtensions
    {
        /// <summary>
        /// Registers <see cref="SystemDateTimeProvider"/> as <see cref="IDateTimeProvider"/>
        /// (singleton) if nothing else already registered one — call once from the composition
        /// root, e.g. alongside <c>AddCoreSettings</c>/<c>AddCoreTheme</c>. Not required for
        /// <see cref="WebbyDbContextBase"/> to work: it falls back to a fresh
        /// <see cref="SystemDateTimeProvider"/> when DI doesn't supply one (e.g. the Migrator,
        /// which constructs module <c>DbContext</c>s directly, outside DI).
        /// </summary>
        public static IServiceCollection AddWebbyClock(this IServiceCollection services)
        {
            services.TryAddSingleton<IDateTimeProvider, SystemDateTimeProvider>();
            return services;
        }
    }
}
