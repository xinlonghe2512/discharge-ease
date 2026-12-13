using DomainLayer.Entity;
using Microsoft.AspNetCore.Mvc;
using DomainLayer.Control;
using System.Security.Claims;

namespace PresentationLayer.Controllers
{
    public class AccountRegistrationInputController : Controller
    {
        private readonly AccountFactory _accountFactory;

        public AccountRegistrationInputController(AccountFactory accountFactory)
        {
            _accountFactory = accountFactory;
        }

        [HttpGet]
        public IActionResult AccountRegistration()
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
        public IActionResult AccountRegistration(string identifier, string password, string confirmPassword, string selectedRole, string fullName, string nationality, string identityNumber, string emailAddress, string phoneNumber, string preferredNotificationPlatform)
        {
            if (identifier != null && password != null && confirmPassword != null && selectedRole != null && fullName != null && nationality != null & identityNumber != null & emailAddress != null & phoneNumber != null & preferredNotificationPlatform != null)
            {
                // Check if password is equal to the confirmPassword
                if (password == confirmPassword)
                {
                    // Create an account using the account factory control class in the database
                    Account account = _accountFactory.MakeAccount(selectedRole, identifier, password, fullName, nationality, identityNumber, phoneNumber, emailAddress, preferredNotificationPlatform);

                    // Set success message
                    TempData["SuccessMessage"] = "An " + account.GetAccountType() + " account (" + identifier + ") has been created successfully.!";

                    return RedirectToAction("AccountLogin", "AccountLoginInput");
                }

                else
                {
                    // Maintain form field values in TempData
                    TempData["Identifier"] = identifier;
                    TempData["FullName"] = fullName;
                    TempData["Nationality"] = nationality;
                    TempData["IdentityNumber"] = identityNumber;
                    TempData["EmailAddress"] = emailAddress;
                    TempData["PhoneNumber"] = phoneNumber;

                    // Set failure message
                    TempData["FailureMessage"] = "Please check that your password matches!";

                    return View();
                }
            }

            // Set failure message
            TempData["FailureMessage"] = "Incompleted form submitted!";

            return View();
        }
    }
}
