using System.Diagnostics;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Webby.Core.Web.Models;

namespace Webby.Core.Web.Controllers
{
    /// <summary>
    /// Generic, module-independent error pages. Attribute-routed (not conventional/area-based) so
    /// they stay reachable no matter which module's Area the default route points at. Reached two
    /// ways: <c>app.UseStatusCodePagesWithReExecute("/error/{0}")</c> re-executing here for any
    /// response that ends the pipeline with an error status and no body yet (including a bare
    /// <c>StatusCodeResult</c> returned by <see cref="Filters.WebbyExceptionFilter"/>), or a direct
    /// request to one of these routes. Each action sets <see cref="HttpResponse.StatusCode"/>
    /// itself so the response carries the right status in either case — re-execute already
    /// preserves the original status, but a direct hit wouldn't get one without this.
    /// </summary>
    [Route("error")]
    public class ErrorController : Controller
    {
        [HttpGet("unhandled")]
        [HttpGet("500")]
        public IActionResult Unhandled() => Render(
            StatusCodes.Status500InternalServerError,
            "Something went wrong",
            "An unexpected error occurred while processing your request.");

        [HttpGet("400")]
        public IActionResult BadRequestPage() => Render(
            StatusCodes.Status400BadRequest,
            "Bad request",
            "The request could not be understood or was invalid.");

        [HttpGet("401")]
        public IActionResult UnauthorizedPage() => Render(
            StatusCodes.Status401Unauthorized,
            "Authentication required",
            "You need to sign in to access this resource.");

        [HttpGet("403")]
        public IActionResult Forbidden() => Render(
            StatusCodes.Status403Forbidden,
            "Forbidden",
            "You don't have permission to access this resource.");

        [HttpGet("404")]
        public IActionResult PageNotFound() => Render(
            StatusCodes.Status404NotFound,
            "Not found",
            "The page you're looking for doesn't exist.");

        private IActionResult Render(int statusCode, string title, string message)
        {
            Response.StatusCode = statusCode;

            return View("Error", new ErrorViewModel
            {
                StatusCode = statusCode,
                Title = title,
                Message = message,
                RequestId = GetRequestId(),
            });
        }

        private string GetRequestId() => Activity.Current?.Id ?? HttpContext.TraceIdentifier;
    }
}
