using AgriConnect.AdministrationService.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;

namespace AgriConnect.AdministrationService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class ActivityLogController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public ActivityLogController(
            ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetActivityLogs()
        {
            var activityLogs = await dbContext.ActivityLogs
                .OrderByDescending(a => a.ActivityDate)
                .ToListAsync();

            return Ok(activityLogs);
        }
    }
}