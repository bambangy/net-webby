using Microsoft.EntityFrameworkCore;
using Webby.Core.Data.Entities;
using Webby.Core.Shared;

namespace Webby.Core.Data
{
    public class EfRepository<TEntity, TKey, TContext> : IRepository<TEntity, TKey>
        where TEntity : class, IEntity
        where TContext : DbContext
    {
        protected readonly TContext Context;

        public EfRepository(TContext context)
        {
            Context = context;
        }

        public virtual Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default)
            => Context.Set<TEntity>().FindAsync(new object?[] { id }, ct).AsTask();

        public virtual async Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken ct = default)
            => await Context.Set<TEntity>().ToListAsync(ct);

        public virtual async Task<PagedResult<TEntity>> ListAsync(PagedRequest request, CancellationToken ct = default)
        {
            if (request.Limit <= 0)
            {
                throw new ArgumentOutOfRangeException(nameof(request), request.Limit, "PagedRequest.Limit must be a positive page size.");
            }

            var query = Context.Set<TEntity>()
                .AsNoTracking()
                .ApplyFilters(request.Filters)
                .ApplySorts(request.Sorts);

            // No COUNT(*): on a large table that's a full scan of the filtered set on every single
            // page request. Instead, fetch one row past the requested page — its presence alone
            // tells us whether there is a next page, at the cost of a single extra row.
            var items = await query.Skip(request.Offset).Take(request.Limit + 1).ToListAsync(ct);

            var hasNext = items.Count > request.Limit;
            if (hasNext)
            {
                items.RemoveAt(items.Count - 1);
            }

            return new PagedResult<TEntity>
            {
                Items = items,
                HasNext = hasNext,
                HasPrevious = request.Offset > 0,
            };
        }

        public virtual async Task AddAsync(TEntity entity, CancellationToken ct = default)
            => await Context.Set<TEntity>().AddAsync(entity, ct);

        // LastUpdateTime is mapped as an EF concurrency token (see
        // AuditableEntityConfigurationExtensions.ConfigureAuditableProperties), so SaveChanges
        // compares the value this entity was loaded with against what is currently in the
        // database and throws DbUpdateConcurrencyException on a mismatch, before bumping it here.
        public virtual void Update(TEntity entity)
        {
            if (entity is IAuditableEntity auditable)
            {
                auditable.LastUpdateTime = DateTime.UtcNow;
            }

            Context.Set<TEntity>().Update(entity);
        }

        public virtual void Remove(TEntity entity, bool hardDelete = false)
        {
            if (!hardDelete && entity is ISoftDeleteEntity softDeleteEntity)
            {
                softDeleteEntity.DeletedTime = DateTime.UtcNow;
                Context.Entry(entity).State = EntityState.Modified;
                return;
            }

            Context.Set<TEntity>().Remove(entity);
        }
    }
}
