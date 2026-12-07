using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Webby.Core.Contract.Settings;

namespace Webby.Core.Pipeline.Settings
{
    /// <summary>
    /// Config-backed implementation of <see cref="ISettingsAccessor"/>, used until a real
    /// settings-owning module (Membership/Cms) exists.
    /// </summary>
    public sealed class ConfigurationSettingsAccessor : ISettingsAccessor
    {
        private readonly IConfiguration _configuration;

        public ConfigurationSettingsAccessor(IConfiguration configuration)
        {
            _configuration = configuration;
        }

        public string? Get(string key) => _configuration[key];

        public string Get(string key, string defaultValue) => _configuration[key] ?? defaultValue;
    }

    public static class SettingsExtensions
    {
        public static IServiceCollection AddCoreSettings(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddSingleton<ISettingsAccessor, ConfigurationSettingsAccessor>();
            return services;
        }
    }
}
