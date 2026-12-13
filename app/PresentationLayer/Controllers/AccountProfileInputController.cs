using DomainLayer.Control;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PresentationLayer.Controllers
{
    [Authorize]
    public class AccountProfileInputController : Controller
    {
        private readonly AccountProfileControl _accountProfileControl;

        public AccountProfileInputController(AccountProfileControl accountProfileControl)
        {
            _accountProfileControl = accountProfileControl;
        }

        [HttpGet]
        public IActionResult AccountProfile()
        {
            // Find the role claim
            ClaimsPrincipal claimUser = HttpContext.User;
            var roleClaim = claimUser.FindFirst(ClaimTypes.Role);
            var identifierClaim = claimUser.FindFirst(ClaimTypes.NameIdentifier);

            // Check for session
            if (claimUser.Identity.IsAuthenticated)
            {
                // Get the role value
                string role = roleClaim.Value;
                string identifier = identifierClaim.Value;

                // Retrieve the user account profile info from the database
                List<string> accountProfileInfo = _accountProfileControl.RetrieveAccountProfileInfo(identifier, role);

                // Check if the list of profile info is successfully retrieved
                if (accountProfileInfo.Count != 0)
                {
                    // Pass the profile data to the view
                    ViewData["FullName"] = accountProfileInfo[0];
                    ViewData["Nationality"] = accountProfileInfo[1];
                    ViewData["IdentityNumber"] = accountProfileInfo[2];
                    ViewData["EmailAddress"] = accountProfileInfo[3];
                    ViewData["PhoneNumber"] = accountProfileInfo[4];
                    ViewData["PreferredNotificationPlatform"] = accountProfileInfo[5];
                }

                return View();
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AccountProfile(string fullName, string emailAddress, string phoneNumber, string preferredNotificationPlatform)
        {
            // Find the role claim
            ClaimsPrincipal claimUser = HttpContext.User;
            var roleClaim = claimUser.FindFirst(ClaimTypes.Role);
            var identifierClaim = claimUser.FindFirst(ClaimTypes.NameIdentifier);

            // Check for user session
            if (claimUser.Identity.IsAuthenticated)
            {
                string role = roleClaim.Value;
                string identifier = identifierClaim.Value;

                // Update the user account profile info from the database
                _accountProfileControl.UpdateAccountProfileInfo(identifier, role, fullName, emailAddress, phoneNumber, preferredNotificationPlatform);

                // Set success message
                TempData["SuccessMessage"] = "Your account password has been successfully updated!";

                return RedirectToAction("AccountProfile", "AccountProfileInput");
            }

            return RedirectToAction("AccountProfile", "AccountProfileInput");
        }
    }
}
