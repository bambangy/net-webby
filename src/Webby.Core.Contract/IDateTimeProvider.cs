namespace Webby.Core.Contract
{
    /// <summary>
    /// Clock abstraction so anything that needs "now" (audit stamping, expiry checks, ...) doesn't
    /// call <see cref="DateTime.UtcNow"/> directly. Default implementation is
    /// <c>Webby.Core.Data.SystemDateTimeProvider</c>, registered by <c>AddWebbyClock</c>.
    /// </summary>
    public interface IDateTimeProvider
    {
        DateTime UtcNow { get; }
    }
}
