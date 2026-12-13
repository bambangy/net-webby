using Webby.Core.Shared;

namespace Webby.Core.Web.Platform
{
    /// <summary>
    /// Declarative platform -> redirect-path-prefix rules consumed by
    /// <see cref="WebbyClientPlatformRoutingMiddleware"/>. Empty by default (the middleware is a
    /// no-op until a composition root or module adds a rule) — e.g.
    /// <c>o.When(p =&gt; p.IsMobile, "/mobile")</c> or <c>o.When(p =&gt; p.IsAndroid, "/app/android")</c>.
    /// Rules are evaluated in registration order; the first match wins.
    /// </summary>
    public sealed class WebbyPlatformRoutingOptions
    {
        public IList<PlatformRoutingRule> Rules { get; } = new List<PlatformRoutingRule>();

        public void When(Func<ClientPlatformInfo, bool> matches, string redirectPathPrefix)
            => Rules.Add(new PlatformRoutingRule(matches, redirectPathPrefix));

        public sealed record PlatformRoutingRule(Func<ClientPlatformInfo, bool> Matches, string RedirectPathPrefix);
    }
}
