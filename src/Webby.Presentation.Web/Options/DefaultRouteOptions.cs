namespace Webby.Presentation.Web.Options
{
    /// <summary>
    /// Which module's Area owns the root "/" route — bound from the "DefaultRoute" config
    /// section, so it can be pointed at any module without a code change.
    /// </summary>
    public sealed class DefaultRouteOptions
    {
        public string? Area { get; set; }
        public string Controller { get; set; } = "Home";
        public string Action { get; set; } = "Index";
    }
}
