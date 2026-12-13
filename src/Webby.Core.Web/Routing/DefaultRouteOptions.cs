namespace Webby.Core.Web.Routing
{
    /// <summary>
    /// Which module's Area (if any) owns the root "/" route — bound from a composition root's
    /// "DefaultRoute" config section (see <c>Webby.Presentation.Web</c>'s <c>appsettings.json</c>),
    /// so "/" can be pointed at any module's controller/action without a code change. Consumed by
    /// <see cref="WebbyRoutingExtensions.MapWebbyDefaultRoute"/>.
    /// </summary>
    public sealed class DefaultRouteOptions
    {
        public string? Area { get; set; }
        public string Controller { get; set; } = "Home";
        public string Action { get; set; } = "Index";
    }
}
