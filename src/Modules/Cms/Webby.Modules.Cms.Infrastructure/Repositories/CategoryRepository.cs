using Microsoft.EntityFrameworkCore;
using Webby.Core.Data.Entities;
using Webby.Modules.Cms.Domain.Entities;
using Webby.Modules.Cms.Domain.Repositories;
using Webby.Modules.Cms.Infrastructure.Data;

namespace Webby.Modules.Cms.Infrastructure.Repositories
{
    public class CategoryRepository : ICategoryRepository
    {
        private readonly CmsDbContext _context;

        public CategoryRepository(CmsDbContext context)
        {
            _context = context;
        }

        public Task<Category?> GetByIdAsync(IdField id, CancellationToken ct = default)
            => _context.Categories.SingleOrDefaultAsync(c => c.Id == id, ct);

        public Task<Category?> GetBySlugAsync(string slug, CancellationToken ct = default)
            => _context.Categories.SingleOrDefaultAsync(c => c.Slug == slug, ct);

        public async Task<IReadOnlyList<Category>> ListAsync(CancellationToken ct = default)
            => await _context.Categories.OrderBy(c => c.Name).ToListAsync(ct);

        public async Task AddAsync(Category category, CancellationToken ct = default)
        {
            await _context.Categories.AddAsync(category, ct);
            await _context.SaveChangesAsync(ct);
        }

        public void Update(Category category)
        {
            _context.Categories.Update(category);
            _context.SaveChanges();
        }

        public void Remove(Category category)
        {
            _context.Categories.Remove(category);
            _context.SaveChanges();
        }
    }
}
