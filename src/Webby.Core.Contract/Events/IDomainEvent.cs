namespace Webby.Core.Contract.Events
{
    /// <summary>
    /// Marker for something a module's <c>.Application</c> handler publishes via
    /// <see cref="IEventPublisher"/> once a command has done its own work, so another module can
    /// react without the publishing module calling it directly (rule #2: cross-module coordination
    /// only through <c>Webby.Core.Contract</c>). Define one as a record in the owning module's own
    /// <c>.Application</c> (or <c>.Shared</c>, if another module needs the type to subscribe) project,
    /// e.g. <c>public sealed record UserRegisteredEvent(Guid UserId) : IDomainEvent;</c>
    /// </summary>
    public interface IDomainEvent
    {
    }
}
