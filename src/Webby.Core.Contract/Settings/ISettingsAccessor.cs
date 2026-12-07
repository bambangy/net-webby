namespace Webby.Core.Contract.Settings
{
    public interface ISettingsAccessor
    {
        string? Get(string key);

        string Get(string key, string defaultValue);
    }
}
