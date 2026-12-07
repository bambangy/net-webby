using Webby.Core.Data.Entities;
using Webby.Modules.Cms.Domain.Entities;

namespace Webby.Modules.Cms.Domain.Repositories
{
    public interface ICategoryRepository
    {
        Task<Category?> GetByIdAsync(IdField id, CancellationToken ct = default);

        Task<Category?> GetBySlugAsync(string slug, CancellationToken ct = default);

        Task<IReadOnlyList<Category>> ListAsync(CancellationToken ct = default);

        Task AddAsync(Category category, CancellationToken ct = default);

        void Update(Category category);

        void Remove(Category category);
    }
}
