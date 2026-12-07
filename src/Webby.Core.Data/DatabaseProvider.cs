namespace Webby.Core.Data
{
    public enum DatabaseProvider
    {
        MySql,
        MariaDb,
        PostgreSql,
        SqlServer,
    }

    public sealed class DatabaseProviderOptions
    {
        public DatabaseProvider Provider { get; set; }
        public string ConnectionString { get; set; } = string.Empty;
    }
}
