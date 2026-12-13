using Microsoft.AspNetCore.Mvc;
using DomainLayer.Control;
using DomainLayer.Entity;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace PresentationLayer.Controllers
{
    [Authorize]
    public class AuditLogInputController : Controller
    {
        private readonly AdministratorManagementControl _administratorManagementControl;

        public AuditLogInputController(AdministratorManagementControl administratorManagementControl)
        {
            _administratorManagementControl = administratorManagementControl;
        }

        [HttpGet]
        public IActionResult AuditLog(int? pageNumber)
        {
            // Find the role claim
            ClaimsPrincipal claimUser = HttpContext.User;
            var roleClaim = claimUser.FindFirst(ClaimTypes.Role);
            var identifierClaim = claimUser.FindFirst(ClaimTypes.NameIdentifier);

            // Check for session
            if (claimUser.Identity.IsAuthenticated && roleClaim != null && identifierClaim != null)
            {
                var adminRole = roleClaim.Value;

                // Check if the user in current session is an administrator
                if (adminRole == "Administrator")
                {
                    // Set default page number if not provided
                    pageNumber ??= 1;

                    // Define page size (number of items per page)
                    int pageSize = 10;

                    // Retrieve all of the audit logs from the database
                    List<Audit> auditLogs = _administratorManagementControl.RetrieveAllAuditLogsByTimestamp();

                    // Paginate the data
                    var paginatedAuditLogs = auditLogs.Skip((pageNumber.Value - 1) * pageSize).Take(pageSize);

                    // Calculate pagination metadata
                    int totalItems = auditLogs.Count(); // Total number of items
                    int totalPages = (int)Math.Ceiling(totalItems / (double)pageSize); // Total number of pages

                    // Pass the paginated data and pagination metadata to the view
                    ViewData["AuditLogs"] = paginatedAuditLogs;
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
    }
}
