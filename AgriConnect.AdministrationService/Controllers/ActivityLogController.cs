using AgriConnect.AdministrationService.Data;
using AgriConnect.AdministrationService.Model.DTOs;
using AgriConnect.AdministrationService.Model.Entity;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace AgriConnect.AdministrationService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class ActivityLogController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IConfiguration configuration;

        public ActivityLogController(
            ApplicationDbContext dbContext,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.configuration = configuration;
        }

        [HttpGet]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> GetActivityLogs()
        {
            var activityLogs = await dbContext.ActivityLogs
                .OrderByDescending(x => x.ActivityDate)
                .ToListAsync();

            return Ok(activityLogs);
        }

        [HttpPost]
        public async Task<IActionResult> AddActivityLog(
            AddActivityLogDTO addActivityLogDTO)
        {
            if (!IsAuthorizedService())
            {
                return Unauthorized();
            }

            var activityLog = new ActivityLog
            {
                ServiceName = addActivityLogDTO.ServiceName,
                UserId = addActivityLogDTO.UserId,
                UserRole = addActivityLogDTO.UserRole,
                Activity = addActivityLogDTO.Activity,
                ActivityDate = DateTime.UtcNow
            };

            await dbContext.ActivityLogs.AddAsync(activityLog);
            await dbContext.SaveChangesAsync();

            return Ok("Activity recorded successfully.");
        }

        private bool IsAuthorizedService()
        {
            var expectedKey =
                configuration["ServiceAuthentication:AdminApiKey"];

            var receivedKey =
                Request.Headers["X-Api-Key"].ToString();

            if (string.IsNullOrWhiteSpace(expectedKey) ||
                string.IsNullOrWhiteSpace(receivedKey))
            {
                return false;
            }

            return CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(expectedKey),
                Encoding.UTF8.GetBytes(receivedKey));
        }
    }
}