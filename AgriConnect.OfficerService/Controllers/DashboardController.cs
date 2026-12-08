using AgriConnect.OfficerService.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AgriConnect.OfficerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Officer")]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public DashboardController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet("{officerId}")]
        public async Task<IActionResult> GetDashboard(int officerId)
        {
            var loggedInOfficerId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (loggedInOfficerId != officerId)
            {
                return Forbid();
            }

            var officer = await dbContext.AgricultureOfficers
                .FindAsync(officerId);

            if (officer == null)
            {
                return NotFound("Officer not found");
            }

            var dashboard = new
            {
                TotalVerifications = await dbContext.Verifications
                    .CountAsync(v => v.OfficerId == officerId),

                ApprovedRequests = await dbContext.Verifications
                    .CountAsync(v => v.OfficerId == officerId &&
                                     v.Status == "Approved"),

                RejectedRequests = await dbContext.Verifications
                    .CountAsync(v => v.OfficerId == officerId &&
                                     v.Status == "Rejected"),

                TotalRecommendations = await dbContext.Verifications
                    .CountAsync(v => v.OfficerId == officerId &&
                                     v.Recommendations.Trim() != "")
            };

            return Ok(dashboard);
        }
    }
}