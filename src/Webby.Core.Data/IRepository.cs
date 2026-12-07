namespace Webby.Core.Data
{
    public interface IRepository<TEntity, in TKey> where TEntity : class
    {
        Task<TEntity?> GetByIdAsync(TKey id, CancellationToken ct = default);

        Task<IReadOnlyList<TEntity>> ListAsync(CancellationToken ct = default);

        Task AddAsync(TEntity entity, CancellationToken ct = default);

        void Update(TEntity entity);

        void Remove(TEntity entity);
    }
}
