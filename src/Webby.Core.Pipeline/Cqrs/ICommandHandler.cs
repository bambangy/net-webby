using Webby.Core.Shared;

namespace Webby.Core.Pipeline.Cqrs
{
    /// <summary>Handles an <see cref="ICommand"/> with no result data.</summary>
    public interface ICommandHandler<in TCommand> where TCommand : ICommand
    {
        Task<IResultStatus> Handle(TCommand command, CancellationToken ct = default);
    }

    /// <summary>Handles an <see cref="ICommand{TResult}"/>, returning <typeparamref name="TResult"/>.</summary>
    public interface ICommandHandler<in TCommand, TResult> where TCommand : ICommand<TResult>
    {
        Task<IResultStatus<TResult>> Handle(TCommand command, CancellationToken ct = default);
    }
}
