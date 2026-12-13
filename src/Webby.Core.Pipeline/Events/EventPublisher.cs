using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using Webby.Core.Contract.Events;

namespace Webby.Core.Pipeline.Events
{
    /// <summary>
    /// Resolves every <see cref="IDomainEventHandler{TEvent}"/> registered for the event's
    /// (compile-time known) type off the current request's <see cref="IServiceProvider"/> and
    /// awaits each in turn. Registered scoped by <c>AddWebbyCqrs</c> — same captive-dependency
    /// reasoning as <see cref="Cqrs.Dispatcher"/>.
    /// </summary>
    public sealed class EventPublisher : IEventPublisher
    {
        private readonly IServiceProvider _serviceProvider;
        private readonly ILogger<EventPublisher> _logger;

        public EventPublisher(IServiceProvider serviceProvider, ILogger<EventPublisher> logger)
        {
            _serviceProvider = serviceProvider;
            _logger = logger;
        }

        public async Task PublishAsync<TEvent>(TEvent domainEvent, CancellationToken ct = default) where TEvent : IDomainEvent
        {
            var handlers = _serviceProvider.GetServices<IDomainEventHandler<TEvent>>().ToList();
            _logger.LogInformation("Publishing {EventType} to {HandlerCount} handler(s)", typeof(TEvent).Name, handlers.Count);

            foreach (var handler in handlers)
            {
                await handler.Handle(domainEvent, ct);
            }
        }
    }
}
