using Webby.Core.Shared;

namespace Webby.Core.Pipeline.Cqrs
{
    /// <summary>Handles an <see cref="IQuery{TResult}"/>, returning <typeparamref name="TResult"/>.</summary>
    public interface IQueryHandler<in TQuery, TResult> where TQuery : IQuery<TResult>
    {
        Task<IResultStatus<TResult>> Handle(TQuery query, CancellationToken ct = default);
    }
}
