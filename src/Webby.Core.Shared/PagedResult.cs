namespace Webby.Core.Shared
{
    /// <summary>
    /// Deliberately carries no <c>TotalCount</c>/<c>Page</c>/<c>TotalPages</c> — those need a
    /// <c>COUNT(*)</c> over the whole filtered set, which on a large table is its own full scan
    /// on every single page request. <see cref="HasNext"/>/<see cref="HasPrevious"/> are cheap to
    /// answer (one extra row fetched per page, see <c>EfRepository.ListAsync(PagedRequest, ...)</c>)
    /// and are all a "next"/"previous" pager actually needs.
    /// </summary>
    public sealed class PagedResult<T>
    {
        public required IReadOnlyList<T> Items { get; init; }
        public required bool HasNext { get; init; }
        public required bool HasPrevious { get; init; }
    }
}
