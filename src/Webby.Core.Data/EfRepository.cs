using Microsoft.EntityFrameworkCore;

namespace Webby.Core.Data
{
    public class EfRepository<TEntity, TKey, TContext> : IRepository<TEntity, TKey>
        where TEntity : class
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

        public virtual async Task AddAsync(TEntity entity, CancellationToken ct = default)
            => await Context.Set<TEntity>().AddAsync(entity, ct);

        public virtual void Update(TEntity entity)
            => Context.Set<TEntity>().Update(entity);

        public virtual void Remove(TEntity entity)
            => Context.Set<TEntity>().Remove(entity);
    }
}
