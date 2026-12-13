using Webby.Core.Contract;

namespace Webby.Core.Data
{
    /// <summary>
    /// Default <see cref="IDateTimeProvider"/> — wall-clock UTC. Also the fallback
    /// <see cref="WebbyDbContextBase"/> uses when no <see cref="IDateTimeProvider"/> is supplied
    /// (e.g. a module's <c>DbContext</c> constructed directly by the Migrator, outside DI).
    /// </summary>
    public sealed class SystemDateTimeProvider : IDateTimeProvider
    {
        public DateTime UtcNow => DateTime.UtcNow;
    }
}
