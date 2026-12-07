using Microsoft.Extensions.DependencyInjection;

namespace Webby.Core.Data.Entities
{
    public static class IdFieldServiceCollectionExtensions
    {
        /// <summary>
        /// Registers the <see cref="IIdFieldCodec"/> used to render/parse <see cref="IdField"/>.
        /// After building the app, set <c>IdField.Codec = app.Services.GetRequiredService&lt;IIdFieldCodec&gt;();</c>
        /// once at startup.
        /// </summary>
        public static IServiceCollection AddIdField(this IServiceCollection services)
        {
            services.AddSingleton<IIdFieldCodec, HashidsIdFieldCodec>();
            return services;
        }
    }
}
