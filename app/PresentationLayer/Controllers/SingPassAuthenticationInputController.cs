using DomainLayer.Control;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PresentationLayer.Controllers
{
    public class SingpassAuthenticationInputController : Controller
    {
        private readonly SingpassControl _singpassControl;

        public SingpassAuthenticationInputController(SingpassControl singpassControl)
        {
            _singpassControl = singpassControl;
        }

        [HttpGet]
        public IActionResult SingpassAuthentication()
        {
            ClaimsPrincipal claimUser = HttpContext.User;

            // If user is already logged in, redirect them to home page instead
            if (claimUser.Identity != null)
            {
                if (claimUser.Identity.IsAuthenticated)
                {
                    return RedirectToAction("Index", "Home");
                }
            }

            // Else, generate the QRCode once the page loads
            ViewBag.QrCodeUri = _singpassControl.GenerateSingpassQRCode();
            ViewBag.QRCodeId = _singpassControl.GetSingpassQRCodeClientId();

            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SingpassAuthenticationLogin()
        {
            // For simulation purpose, the user exist. Set Session.
            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, "DummyNameIdentifier"),
                new Claim(ClaimTypes.Role, "Dummy"),
                new Claim(ClaimTypes.Name, "DummyName"),
            };

            var claimsIdentity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);

            var authProperties = new AuthenticationProperties
            {
                AllowRefresh = true,
                ExpiresUtc = DateTimeOffset.UtcNow.AddMinutes(15),
                IsPersistent = false,
                IssuedUtc = new DateTimeOffset(),
                RedirectUri = "/Home/Index"
            };

            // Wait the session to be set in the cookies first before redirecting them to home page
            await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(claimsIdentity), authProperties);

            // Set success message
            TempData["SuccessMessage"] = "Login successful! Welcome " + "Dummy" + ".";

            return Json(new { redirectTo = Url.Action("Index", "Home") });
        }

        [HttpGet]
        public IActionResult SingpassPhoneAuthenticator()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> SingpassPhoneAuthenticator(int? id) // do not change parameter
        {
            if (id == null)
            {
                // Set failure message
                TempData["FailureMessage"] = "Authentication failed! Please try again!";

                return NotFound();
            }

            await _singpassControl.SingpassAuthentication(id);

            // Set success message
            TempData["SuccessMessage"] = "Authentication successful!";

            return View();
        }
    }
}
