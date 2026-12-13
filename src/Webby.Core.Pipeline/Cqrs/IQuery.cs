namespace Webby.Core.Pipeline.Cqrs
{
    /// <summary>Marker for a query that returns <typeparamref name="TResult"/>, handled by <see cref="IQueryHandler{TQuery, TResult}"/>.</summary>
    public interface IQuery<TResult>
    {
    }
}
