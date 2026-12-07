using Webby.Core.Data.Entities;
using Webby.Core.Shared;
using Webby.Modules.Cms.Domain.Entities;

namespace Webby.Modules.Cms.Domain.Repositories
{
    public interface IPostRepository
    {
        Task<Post?> GetByIdAsync(IdField id, CancellationToken ct = default);

        Task<Post?> GetBySlugAsync(string slug, CancellationToken ct = default);

        Task<PagedResult<Post>> ListPublishedAsync(int page, int pageSize, CancellationToken ct = default);

        Task<IReadOnlyList<Post>> ListByCategoryAsync(IdField categoryId, CancellationToken ct = default);

        Task AddAsync(Post post, CancellationToken ct = default);

        void Update(Post post);

        void Remove(Post post);
    }
}
