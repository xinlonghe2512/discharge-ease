using DomainLayer.Control;
using DomainLayer.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using System.Security.Claims;

namespace PresentationLayer.Controllers
{
    [Authorize]
    public class AccountPasswordResetInputController : Controller
    {
        private readonly AdministratorManagementControl _administratorManagementControl;

        public AccountPasswordResetInputController(AdministratorManagementControl administratorManagementControl)
        {
            _administratorManagementControl = administratorManagementControl;
        }

        [HttpGet]
        public IActionResult AccountPasswordReset(int? pageNumber)
        {
            // Find the role claim
            ClaimsPrincipal claimUser = HttpContext.User;
            var roleClaim = claimUser.FindFirst(ClaimTypes.Role);
            var identifierClaim = claimUser.FindFirst(ClaimTypes.NameIdentifier);

            // Check for session
            if (claimUser.Identity.IsAuthenticated && roleClaim != null && identifierClaim != null)
            {
                var adminRole = roleClaim.Value;
                var adminIdentifier = identifierClaim.Value;

                // Check if the user in current session is an administrator
                if (adminRole == "Administrator")
                {
                    // Set default page number if not provided
                    pageNumber ??= 1;

                    // Define page size (number of items per page)
                    int pageSize = 5;

                    // Retrieve all of the existing account from the database
                    List<KeyValuePair<string, Account>> accountsByType = _administratorManagementControl.RetrieveAllAccounts(adminIdentifier);

                    // Paginate the data
                    var paginatedAccounts = accountsByType.Skip((pageNumber.Value - 1) * pageSize).Take(pageSize);

                    // Calculate pagination metadata
                    int totalItems = accountsByType.Count(); // Total number of items
                    int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize); // Total number of pages

                    // Pass the paginated data and pagination metadata to the view
                    ViewData["Accounts"] = paginatedAccounts;
                    ViewData["PageNumber"] = pageNumber.Value;
                    ViewData["TotalPages"] = totalPages;
                    ViewData["HasPreviousPage"] = pageNumber > 1;
                    ViewData["HasNextPage"] = pageNumber < totalPages;

                    return View();
                }

                return View();
            }

            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult AccountPasswordReset(string searchString)
        {
            // Retrieve all of the existing account from the database based on the searched result
            List<KeyValuePair<string, Account>> searchedAccountsByType = _administratorManagementControl.RetrieveAccountsByIdentifier(searchString);

            if (searchedAccountsByType == null || searchedAccountsByType.Count == 0)
            {
                ViewData["Accounts"] = null;

                // Set failure message
                TempData["FailureMessage"] = "The user account with '" + searchString + "' does not exist.";
            }
            else if (searchedAccountsByType.Count == 1)
            {
                // Set success message
                TempData["SuccessMessage"] = "An user account with '" + searchString + "' has been found.";
            }
            else if (searchedAccountsByType.Count > 1)
            {
                // Set success message
                TempData["SuccessMessage"] = searchedAccountsByType.Count + " user accounts with '" + searchString + "' have been found.";
            }

            // Pass the searched account to the view
            ViewData["Accounts"] = searchedAccountsByType;
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult ResetAnAccountPassword(string identifier, string role)
        {
            // Find the role claim
            ClaimsPrincipal claimUser = HttpContext.User;
            var roleClaim = claimUser.FindFirst(ClaimTypes.Role);
            var identifierClaim = claimUser.FindFirst(ClaimTypes.NameIdentifier);

            // Check for user session
            if (claimUser.Identity.IsAuthenticated && roleClaim != null && identifierClaim != null)
            {
                var adminRole = roleClaim.Value;
                var adminIdentifier = identifierClaim.Value;

                // Check if the user is an administrator
                if (adminRole == "Administrator" && identifier != null && role != null && adminIdentifier != null)
                {
                    // Based on role to access database table and reset password of that account from the specific table
                    _administratorManagementControl.ResetAccountPassword(identifier, role, adminIdentifier);

                    // Set success message
                    TempData["SuccessMessage"] = "The " + role + " account's password (" + identifier + ") has been successfully reset. An email has been sent to the account owner.";

                    return RedirectToAction("AccountPasswordReset", "AccountPasswordResetInput");
                }

                // Set failure message
                TempData["FailureMessage"] = "Authorization Denied!";

                return RedirectToAction("AccountPasswordReset", "AccountPasswordResetInput");
            }

            return RedirectToAction("AccountPasswordReset", "AccountPasswordResetInput");
        }
    }
}
