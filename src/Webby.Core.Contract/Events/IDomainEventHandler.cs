namespace Webby.Core.Contract.Events
{
    /// <summary>
    /// Reacts to a <typeparamref name="TEvent"/> published via <see cref="IEventPublisher"/>.
    /// Multiple handlers (even across different modules) can subscribe to the same event type —
    /// every one registered for it is invoked. Registered automatically, scoped, by
    /// <c>AddWebbyCqrs</c> scanning a module's <c>.Application</c> assembly, same as
    /// <c>ICommandHandler</c>/<c>IQueryHandler</c>.
    /// </summary>
    public interface IDomainEventHandler<in TEvent> where TEvent : IDomainEvent
    {
        Task Handle(TEvent domainEvent, CancellationToken ct = default);
    }
}
