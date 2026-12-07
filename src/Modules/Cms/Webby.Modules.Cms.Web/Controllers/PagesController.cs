using Microsoft.AspNetCore.Mvc;
using Webby.Modules.Cms.Domain.Repositories;

namespace Webby.Modules.Cms.Web.Controllers
{
    [Area("Cms")]
    public class PagesController : Controller
    {
        private readonly IPageRepository _pages;

        public PagesController(IPageRepository pages)
        {
            _pages = pages;
        }

        public async Task<IActionResult> Details(string slug, CancellationToken ct = default)
        {
            var page = await _pages.GetBySlugAsync(slug, ct);
            return page is null ? NotFound() : View(page);
        }
    }
}
