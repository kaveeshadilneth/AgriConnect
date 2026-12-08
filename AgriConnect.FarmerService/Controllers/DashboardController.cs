using AgriConnect.FarmerService.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AgriConnect.FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public DashboardController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [Authorize(Roles = "Farmer")]
        [HttpGet("{farmerId}")]
        public async Task<IActionResult> GetDashboard(int farmerId)
        {
            var loggedInFarmerId = User.FindFirstValue(
                ClaimTypes.NameIdentifier);

            if (loggedInFarmerId != farmerId.ToString())
            {
                return Forbid();
            }
            var farmer = await dbContext.Farmers.FindAsync(farmerId);

            if (farmer == null)
            {
                return NotFound("Farmer not found");
            }

            var dashboard = new
            {
                TotalSupplyRequests = await dbContext.SupplyRequests
                    .CountAsync(s => s.FarmerId == farmerId),

                PendingRequests = await dbContext.SupplyRequests
                    .CountAsync(s => s.FarmerId == farmerId && s.Status == "Pending"),

                ApprovedRequests = await dbContext.SupplyRequests
                    .CountAsync(s => s.FarmerId == farmerId && s.Status == "Approved"),

                RejectedRequests = await dbContext.SupplyRequests
                    .CountAsync(s => s.FarmerId == farmerId && s.Status == "Rejected"),

                TotalCropListings = await dbContext.CropListings
                    .CountAsync(c => c.FarmerId == farmerId),

                TotalConfirmedOrders = await dbContext.Orders
                    .CountAsync(o => o.FarmerId == farmerId && o.Status == "Confirmed")
            };

            return Ok(dashboard);
        }
    }
}