using DomainLayer.Control;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PresentationLayer.Controllers
{
    [Authorize]
    public class AccountChangePasswordInputController : Controller
    {
        private readonly AccountCredentialControl _accountCredentialControl;

        public AccountChangePasswordInputController(AccountCredentialControl accountCredentialControl)
        {
            _accountCredentialControl = accountCredentialControl;
        }

        [HttpGet]
        public IActionResult AccountChangePassword()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AccountChangePassword(string currentPassword, string newPassword, string confirmNewPassword)
        {
            // Find the role claim
            ClaimsPrincipal claimUser = HttpContext.User;
            var roleClaim = claimUser.FindFirst(ClaimTypes.Role);
            var identifierClaim = claimUser.FindFirst(ClaimTypes.NameIdentifier);

            // Check for user session
            if (claimUser.Identity.IsAuthenticated)
            {
                // Check if data is null
                if (currentPassword != null && newPassword != null && confirmNewPassword != null && roleClaim != null)
                {
                    // Check that new password is different from the old password
                    // Check if the new password and confirm new password matches before proceeding to update
                    if (currentPassword != newPassword || newPassword == confirmNewPassword)
                    {
                        // Get the role value
                        string role = roleClaim.Value;
                        string identifier = identifierClaim.Value;

                        // Check if the account exist in the respective table based on role by checking the currentPassword with the identifier
                        if (_accountCredentialControl.AuthenticateUsingAccount(identifier, currentPassword, role))
                        {
                            // Update the password of the account in the respective table based on role
                            _accountCredentialControl.UpdateAccountPassword(identifier, role, newPassword);

                            // Set success message
                            TempData["SuccessMessage"] = "Your account password has been successfully updated!";
                        }
                        else {

                            // Set failure message
                            TempData["FailureMessage"] = "Please check that the current password is correct!";

                        }

                        return View();
                    }

                    // Set failure message
                    TempData["FailureMessage"] = "Please check that the new password is not the same as your current one and the new password matches!";

                    return View();

                }

                // Set failure message
                TempData["FailureMessage"] = "Incomplete form submitted!";

                return View();

            }

            return RedirectToAction("AccountLogin", "AccountLoginInput");
        }
    }
}
