namespace Webby.Core.Pipeline.Cqrs
{
    /// <summary>Marker for a command with no result data, handled by <see cref="ICommandHandler{TCommand}"/>.</summary>
    public interface ICommand
    {
    }

    /// <summary>Marker for a command that returns <typeparamref name="TResult"/>, handled by <see cref="ICommandHandler{TCommand, TResult}"/>.</summary>
    public interface ICommand<TResult>
    {
    }
}
