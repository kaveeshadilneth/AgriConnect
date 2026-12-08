using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.Model.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace AgriConnect.FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfficerRequestsController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IConfiguration configuration;

        public OfficerRequestsController(
            ApplicationDbContext dbContext,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetSupplyRequests()
        {
            if (!IsAuthorizedService())
            {
                return Unauthorized();
            }

            var supplyRequests = await dbContext.SupplyRequests
                .Where(x => x.Status == "Pending")
                .ToListAsync();

            return Ok(supplyRequests);
        }

        [HttpPut("{id}/Status")]
        public async Task<IActionResult> UpdateStatus(
            int id,
            UpdateRequestStatusDTO updateRequestStatusDTO)
        {
            if (!IsAuthorizedService())
            {
                return Unauthorized();
            }

            var supplyRequest =
                await dbContext.SupplyRequests.FindAsync(id);

            if (supplyRequest == null)
            {
                return NotFound("Supply request not found.");
            }

            if (updateRequestStatusDTO.Status != "Approved" &&
                updateRequestStatusDTO.Status != "Rejected")
            {
                return BadRequest("Invalid status.");
            }

            if (supplyRequest.Status ==
                updateRequestStatusDTO.Status)
            {
                return Ok(supplyRequest);
            }

            if (supplyRequest.Status != "Pending")
            {
                return BadRequest(
                    "This request has already been reviewed.");
            }

            supplyRequest.Status =
                updateRequestStatusDTO.Status;

            await dbContext.SaveChangesAsync();

            return Ok(supplyRequest);
        }

        private bool IsAuthorizedService()
        {
            var expectedKey =
                configuration["ServiceAuthentication:OfficerApiKey"];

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