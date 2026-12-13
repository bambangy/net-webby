using Webby.Core.Shared;

namespace Webby.Core.Pipeline.Cqrs
{
    /// <summary>
    /// Single entry point a module's MVC controller calls instead of taking a constructor
    /// dependency on an Application-layer handler directly — resolves whichever handler is
    /// registered for the given command/query instance's concrete type and invokes it. Implemented
    /// by <see cref="Dispatcher"/>, registered by
    /// <see cref="CqrsServiceCollectionExtensions.AddWebbyCqrs"/>.
    /// </summary>
    public interface IDispatcher
    {
        Task<IResultStatus> Send(ICommand command, CancellationToken ct = default);

        Task<IResultStatus<TResult>> Send<TResult>(ICommand<TResult> command, CancellationToken ct = default);

        Task<IResultStatus<TResult>> Send<TResult>(IQuery<TResult> query, CancellationToken ct = default);
    }
}
