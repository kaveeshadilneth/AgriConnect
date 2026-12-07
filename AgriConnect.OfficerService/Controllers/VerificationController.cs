using AgriConnect.OfficerService.Data;
using AgriConnect.OfficerService.Model.DTOs;
using AgriConnect.OfficerService.Model.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AgriConnect.OfficerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Officer")]
    public class VerificationController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public VerificationController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost]
        public async Task<IActionResult> AddVerification(
            AddVerificationDTO addVerificationDTO)
        {
            var officerId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var existingVerification = await dbContext.Verifications
                .FirstOrDefaultAsync(v =>
                    v.SupplyRequestId ==
                    addVerificationDTO.SupplyRequestId);

            if (existingVerification != null)
            {
                return BadRequest(
                    "This supply request has already been verified");
            }

            if (addVerificationDTO.Status != "Approved" &&
                addVerificationDTO.Status != "Rejected")
            {
                return BadRequest("Invalid verification status");
            }

            if (addVerificationDTO.Status == "Approved" &&
                (addVerificationDTO.IsCompliant != true ||
                 addVerificationDTO.IsSuitable != true))
            {
                return BadRequest(
                    "Request must be compliant and suitable for approval");
            }

            var verification = new Verification
            {
                OfficerId = officerId,
                SupplyRequestId =
                    addVerificationDTO.SupplyRequestId,

                IsCompliant =
                    addVerificationDTO.IsCompliant!.Value,

                IsSuitable =
                    addVerificationDTO.IsSuitable!.Value,

                Status = addVerificationDTO.Status,

                Recommendations =
                    addVerificationDTO.Recommendations,

                VerificationDate = DateTime.UtcNow
            };

            await dbContext.Verifications.AddAsync(verification);
            await dbContext.SaveChangesAsync();

            return Ok(verification);
        }

        [HttpGet]
        public async Task<IActionResult> GetVerifications()
        {
            var officerId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var verifications = await dbContext.Verifications
                .Where(v => v.OfficerId == officerId)
                .ToListAsync();

            return Ok(verifications);
        }
    }
}