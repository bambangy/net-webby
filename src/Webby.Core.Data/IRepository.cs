using Webby.Core.Data.Entities;
using Webby.Core.Shared;

namespace Webby.Core.Data
{
    public interface IRepository<TEntity, in TKey> where TEntity : class, IEntity
    {
        Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default);

        Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken ct = default);

        /// <summary>Filtered, sorted and paginated listing — see <see cref="PagedRequest"/>.</summary>
        Task<PagedResult<TEntity>> ListAsync(PagedRequest request, CancellationToken ct = default);

        Task AddAsync(TEntity entity, CancellationToken ct = default);

        void Update(TEntity entity);

        /// <summary>
        /// Removes the entity. When <typeparamref name="TEntity"/> implements
        /// <see cref="ISoftDeleteEntity"/> this soft-deletes (stamps <c>DeletedTime</c>) instead,
        /// unless <paramref name="hardDelete"/> is true.
        /// </summary>
        void Remove(TEntity entity, bool hardDelete = false);
    }
}
