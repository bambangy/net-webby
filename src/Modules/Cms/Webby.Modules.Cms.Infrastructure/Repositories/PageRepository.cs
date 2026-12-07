using Microsoft.EntityFrameworkCore;
using Webby.Core.Data.Entities;
using Webby.Modules.Cms.Domain.Entities;
using Webby.Modules.Cms.Domain.Repositories;
using Webby.Modules.Cms.Infrastructure.Data;

namespace Webby.Modules.Cms.Infrastructure.Repositories
{
    public class PageRepository : IPageRepository
    {
        private readonly CmsDbContext _context;

        public PageRepository(CmsDbContext context)
        {
            _context = context;
        }

        public Task<Page?> GetByIdAsync(IdField id, CancellationToken ct = default)
            => _context.Pages.SingleOrDefaultAsync(p => p.Id == id, ct);

        public Task<Page?> GetBySlugAsync(string slug, CancellationToken ct = default)
            => _context.Pages.SingleOrDefaultAsync(p => p.Slug == slug, ct);

        public async Task<IReadOnlyList<Page>> ListAsync(CancellationToken ct = default)
            => await _context.Pages.OrderBy(p => p.Title).ToListAsync(ct);

        public async Task AddAsync(Page page, CancellationToken ct = default)
        {
            await _context.Pages.AddAsync(page, ct);
            await _context.SaveChangesAsync(ct);
        }

        public void Update(Page page)
        {
            _context.Pages.Update(page);
            _context.SaveChanges();
        }

        public void Remove(Page page)
        {
            _context.Pages.Remove(page);
            _context.SaveChanges();
        }
    }
}
