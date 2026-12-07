using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Webby.Core.Web.Models;

namespace Webby.Core.Web.Controllers
{
    /// <summary>
    /// Generic, module-independent error pages. Attribute-routed (not conventional/area-based) so
    /// they stay reachable no matter which module's Area owns the default "/" route.
    /// </summary>
    [Route("error")]
    public class ErrorController : Controller
    {
        [HttpGet("unhandled")]
        public IActionResult Unhandled() => View("Error", new ErrorViewModel
        {
            StatusCode = StatusCodes.Status500InternalServerError,
            Title = "Something went wrong",
            Message = "An unexpected error occurred while processing your request.",
            RequestId = GetRequestId(),
        });

        [HttpGet("403")]
        public IActionResult Forbidden() => View("Error", new ErrorViewModel
        {
            StatusCode = StatusCodes.Status403Forbidden,
            Title = "Forbidden",
            Message = "You don't have permission to access this resource.",
            RequestId = GetRequestId(),
        });

        [HttpGet("404")]
        public IActionResult PageNotFound() => View("Error", new ErrorViewModel
        {
            StatusCode = StatusCodes.Status404NotFound,
            Title = "Not found",
            Message = "The page you're looking for doesn't exist.",
            RequestId = GetRequestId(),
        });

        private string GetRequestId() => Activity.Current?.Id ?? HttpContext.TraceIdentifier;
    }
}
