using AgriConnect.AdministrationService.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AgriConnect.AdministrationService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public DashboardController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet("{administratorId}")]
        public async Task<IActionResult> GetDashboard(
            int administratorId)
        {
            var loggedInAdminId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (loggedInAdminId != administratorId)
            {
                return Forbid();
            }

            var admin = await dbContext.Administrators
                .FindAsync(administratorId);

            if (admin == null)
            {
                return NotFound("Administrator not found");
            }

            var dashboard = new
            {
                TotalAdministrators = await dbContext.Administrators
                    .CountAsync(),

                TotalActivities = await dbContext.ActivityLogs
                    .CountAsync(),

                FarmerActivities = await dbContext.ActivityLogs
                    .CountAsync(a => a.UserRole == "Farmer"),

                SupplierActivities = await dbContext.ActivityLogs
                    .CountAsync(a => a.UserRole == "Supplier"),

                OfficerActivities = await dbContext.ActivityLogs
                    .CountAsync(a => a.UserRole == "Officer"),

                AdminActivities = await dbContext.ActivityLogs
                    .CountAsync(a => a.UserRole == "Admin")
            };

            return Ok(dashboard);
        }
    }
}