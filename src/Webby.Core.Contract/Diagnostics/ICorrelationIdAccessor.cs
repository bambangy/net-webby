namespace Webby.Core.Contract.Diagnostics
{
    /// <summary>
    /// The current request's correlation id — same shape as <c>ICurrentUserService</c>/
    /// <c>IClientPlatformAccessor</c>. Implemented by
    /// <c>Webby.Core.Web.Diagnostics.HttpCorrelationIdAccessor</c>, populated by
    /// <c>Webby.Core.Web.Diagnostics.CorrelationIdMiddleware</c>.
    /// </summary>
    public interface ICorrelationIdAccessor
    {
        string CorrelationId { get; }
    }
}
