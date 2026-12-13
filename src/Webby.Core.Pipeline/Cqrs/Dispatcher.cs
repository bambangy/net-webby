using Microsoft.Extensions.DependencyInjection;
using Webby.Core.Shared;

namespace Webby.Core.Pipeline.Cqrs
{
    /// <summary>
    /// Resolves the single handler registered for a command/query's concrete type off the current
    /// (request-)scoped <see cref="IServiceProvider"/> and invokes it. Uses <c>dynamic</c> to avoid
    /// hand-rolled reflection for the generic <c>Handle</c> call — acceptable here since dispatch
    /// isn't a hot path in a modular monolith; revisit with a compiled delegate cache if it becomes one.
    /// </summary>
    public sealed class Dispatcher : IDispatcher
    {
        private readonly IServiceProvider _serviceProvider;

        public Dispatcher(IServiceProvider serviceProvider)
        {
            _serviceProvider = serviceProvider;
        }

        public Task<IResultStatus> Send(ICommand command, CancellationToken ct = default)
        {
            var handlerType = typeof(ICommandHandler<>).MakeGenericType(command.GetType());
            var handler = _serviceProvider.GetRequiredService(handlerType);

            return ((dynamic)handler).Handle((dynamic)command, ct);
        }

        public Task<IResultStatus<TResult>> Send<TResult>(ICommand<TResult> command, CancellationToken ct = default)
        {
            var handlerType = typeof(ICommandHandler<,>).MakeGenericType(command.GetType(), typeof(TResult));
            var handler = _serviceProvider.GetRequiredService(handlerType);

            return ((dynamic)handler).Handle((dynamic)command, ct);
        }

        public Task<IResultStatus<TResult>> Send<TResult>(IQuery<TResult> query, CancellationToken ct = default)
        {
            var handlerType = typeof(IQueryHandler<,>).MakeGenericType(query.GetType(), typeof(TResult));
            var handler = _serviceProvider.GetRequiredService(handlerType);

            return ((dynamic)handler).Handle((dynamic)query, ct);
        }
    }
}
