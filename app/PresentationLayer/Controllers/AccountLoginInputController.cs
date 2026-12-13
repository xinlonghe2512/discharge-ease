using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using DomainLayer.Control;

namespace PresentationLayer.Controllers
{
    public class AccountLoginInputController : Controller
    {
        private readonly AccountCredentialControl _accountCredentialControl;

        public AccountLoginInputController(AccountCredentialControl accountCredentialControl)
        {
            _accountCredentialControl = accountCredentialControl;
        }

        [HttpGet]
        public IActionResult AccountLogin()
        {
            ClaimsPrincipal claimUser = HttpContext.User;

            // If user is already logged in, redirect them to home page
            if (claimUser.Identity != null)
            {
                if (claimUser.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Index", "Home");
                }
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AccountLogin(string identifier, string password, string selectedRole)
        {
            if (identifier != null && password != null && selectedRole != null)
            {
                // Check for existence of account in the database
                if (_accountCredentialControl.AuthenticateUsingAccount(identifier, password, selectedRole))
                {
                    // User exist. Set Session.
                    List<Claim> claims = new()
                    {
                        new Claim(ClaimTypes.NameIdentifier, identifier),
                        new Claim(ClaimTypes.Role, selectedRole),
                        new Claim(ClaimTypes.Name, identifier),
                    };

                    var ClaimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

                    var AuthProperties = new AuthenticationProperties
                    {
                        AllowRefresh = true,
                        ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(15),
                        IsPersistent = false,
                        IssuedUtc = new DateTimeOffset(),
                        RedirectUri = "/Home/Index"
                    };

                    // Wait the session to be set in the cookies first before redirecting them to home page
                    await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(ClaimsIdentity), AuthProperties);

                    // Set success message
                    TempData["SuccessMessage"] = "Login successful! Welcome " + identifier + ".";

                    return RedirectToAction("Index", "Home");
                }

                else
                {
                    // Set failure message
                    TempData["FailureMessage"] = "Account does not exist or incorrect password!";

                    return View();
                }
            }

            // Set failure message
            TempData["FailureMessage"] = "Incomplete form submitted!";

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> AccountLogout()
        {
            // Find the role claim
            ClaimsPrincipal claimUser = HttpContext.User;
            var roleClaim = claimUser.FindFirst(ClaimTypes.Role);
            var identifierClaim = claimUser.FindFirst(ClaimTypes.NameIdentifier);

            // Check for user session
            if (claimUser.Identity.IsAuthenticated && roleClaim != null && identifierClaim != null)
            {
                // Wait the session to be released from the cookies first before redirecting them to home page
                await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);

                // Set success message
                TempData["SuccessMessage"] = "Logout successful! Goodbye!";

                // As there is no session, it forces the app to redirect to the default route
                // In the team's case, it should redirect to the Account login page
                return RedirectToAction("Index", "Home");
            }

            return RedirectToAction("Index", "Home");
        }
    }
}
