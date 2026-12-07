using Microsoft.AspNetCore.Mvc;
using Webby.Modules.Cms.Domain.Repositories;

namespace Webby.Modules.Cms.Web.Controllers
{
    [Area("Cms")]
    public class PostsController : Controller
    {
        private const int PageSize = 10;

        private readonly IPostRepository _posts;

        public PostsController(IPostRepository posts)
        {
            _posts = posts;
        }

        public async Task<IActionResult> Index(int page = 1, CancellationToken ct = default)
        {
            var result = await _posts.ListPublishedAsync(page < 1 ? 1 : page, PageSize, ct);
            return View(result);
        }

        public async Task<IActionResult> Details(string slug, CancellationToken ct = default)
        {
            var post = await _posts.GetBySlugAsync(slug, ct);
            return post is null ? NotFound() : View(post);
        }
    }
}
