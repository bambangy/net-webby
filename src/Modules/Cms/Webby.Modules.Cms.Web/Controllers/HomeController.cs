using Microsoft.AspNetCore.Mvc;

namespace Webby.Modules.Cms.Web.Controllers
{
    [Area("Cms")]
    public class HomeController : Controller
    {
        public IActionResult Index() => View();
    }
}
