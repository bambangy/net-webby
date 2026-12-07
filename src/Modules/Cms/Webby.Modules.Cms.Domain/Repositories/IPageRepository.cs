using Webby.Core.Data.Entities;
using Webby.Modules.Cms.Domain.Entities;

namespace Webby.Modules.Cms.Domain.Repositories
{
    public interface IPageRepository
    {
        Task<Page?> GetByIdAsync(IdField id, CancellationToken ct = default);

        Task<Page?> GetBySlugAsync(string slug, CancellationToken ct = default);

        Task<IReadOnlyList<Page>> ListAsync(CancellationToken ct = default);

        Task AddAsync(Page page, CancellationToken ct = default);

        void Update(Page page);

        void Remove(Page page);
    }
}
