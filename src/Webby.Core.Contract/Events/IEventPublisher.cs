namespace Webby.Core.Contract.Events
{
    /// <summary>
    /// What a <c>.Application</c> command handler takes a constructor dependency on to publish a
    /// <see cref="IDomainEvent"/> after it finishes its own work — never calls another module's
    /// handler directly (rule #2). Implemented by <c>Webby.Core.Pipeline.Events.EventPublisher</c>.
    /// </summary>
    public interface IEventPublisher
    {
        Task PublishAsync<TEvent>(TEvent domainEvent, CancellationToken ct = default) where TEvent : IDomainEvent;
    }
}
