using Microsoft.EntityFrameworkCore;
using Webby.Core.Data.Entities;
using Webby.Core.Shared;
using Webby.Modules.Cms.Domain.Entities;
using Webby.Modules.Cms.Domain.Repositories;
using Webby.Modules.Cms.Infrastructure.Data;
using Webby.Modules.Cms.Shared;

namespace Webby.Modules.Cms.Infrastructure.Repositories
{
    public class PostRepository : IPostRepository
    {
        private readonly CmsDbContext _context;

        public PostRepository(CmsDbContext context)
        {
            _context = context;
        }

        public Task<Post?> GetByIdAsync(IdField id, CancellationToken ct = default)
            => _context.Posts.SingleOrDefaultAsync(p => p.Id == id, ct);

        public Task<Post?> GetBySlugAsync(string slug, CancellationToken ct = default)
            => _context.Posts.SingleOrDefaultAsync(p => p.Slug == slug, ct);

        public async Task<PagedResult<Post>> ListPublishedAsync(int page, int pageSize, CancellationToken ct = default)
        {
            var query = _context.Posts
                .Where(p => p.Status == ContentStatus.Published)
                .OrderByDescending(p => p.PublishedTime);

            // No COUNT(*): fetch one row past the page instead, so a next-page check doesn't
            // force a full scan of every published post.
            var items = await query
                .Skip((page - 1) * pageSize)
                .Take(pageSize + 1)
                .ToListAsync(ct);

            var hasNext = items.Count > pageSize;
            if (hasNext)
            {
                items.RemoveAt(items.Count - 1);
            }

            return new PagedResult<Post>
            {
                Items = items,
                HasNext = hasNext,
                HasPrevious = page > 1,
            };
        }

        public async Task<IReadOnlyList<Post>> ListByCategoryAsync(IdField categoryId, CancellationToken ct = default)
            => await _context.Posts
                .Where(p => p.CategoryId == categoryId)
                .OrderByDescending(p => p.PublishedTime)
                .ToListAsync(ct);

        public async Task AddAsync(Post post, CancellationToken ct = default)
        {
            await _context.Posts.AddAsync(post, ct);
            await _context.SaveChangesAsync(ct);
        }

        public void Update(Post post)
        {
            _context.Posts.Update(post);
            _context.SaveChanges();
        }

        public void Remove(Post post)
        {
            _context.Posts.Remove(post);
            _context.SaveChanges();
        }
    }
}
