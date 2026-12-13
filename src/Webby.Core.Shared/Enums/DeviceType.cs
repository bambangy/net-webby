namespace Webby.Core.Shared.Enums
{
    /// <summary>Coarse device class inferred from a request's User-Agent, used for platform-based routing decisions.</summary>
    public enum DeviceType
    {
        Unknown,
        Desktop,
        Mobile,
        Tablet,
    }
}
