using Microsoft.AspNetCore.Mvc;
using Webby.Core.Contract.Security;
using Webby.Modules.Security.Web.Models;

namespace Webby.Modules.Security.Web.Controllers
{
    [Area("Security")]
    public class AccountController : Controller
    {
        private readonly IAuthService _authService;

        public AccountController(IAuthService authService)
        {
            _authService = authService;
        }

        [HttpGet]
        public IActionResult Login(string? returnUrl = null)
            => View(new LoginViewModel { ReturnUrl = returnUrl });

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Login(LoginViewModel model, CancellationToken ct)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var result = await _authService.SignInAsync(model.UserName, model.Password, ct);
            if (!result.IsSuccess)
            {
                foreach (var error in result.Errors)
                {
                    ModelState.AddModelError(string.Empty, error.FriendlyMessage ?? error.Message);
                }

                return View(model);
            }

            if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
            {
                return Redirect(model.ReturnUrl);
            }

            // Root "/" resolves to whichever module DefaultRoute is configured to point at —
            // don't hardcode a module name here.
            return Redirect("~/");
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Logout(CancellationToken ct)
        {
            await _authService.SignOutAsync(ct);
            return Redirect("~/");
        }
    }
}
