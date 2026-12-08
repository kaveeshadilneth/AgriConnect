using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.Model.DTOs;
using AgriConnect.FarmerService.Model.Entity;
using AgriConnect.FarmerService.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Claims;

namespace AgriConnect.FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Farmer")]
    public class SupplyRequestController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly ActivityLogger activityLogger;

        public SupplyRequestController(
            ApplicationDbContext dbContext,
            ActivityLogger activityLogger)
        {
            this.dbContext = dbContext;
            this.activityLogger = activityLogger;
        }

        [HttpPost]
        public async Task<IActionResult> AddSupplyRequest(
            AddSupplyRequestDTO addSupplyRequestDTO)
        {
            var farmerId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (farmerId != addSupplyRequestDTO.FarmerId)
            {
                return Forbid();
            }

            var farmer = await dbContext.Farmers
                .FindAsync(farmerId);

            if (farmer == null)
            {
                return NotFound("Farmer not found.");
            }

            var supplyRequest = new SupplyRequest
            {
                FarmerId = farmerId,
                ItemName = addSupplyRequestDTO.ItemName,
                Quantity = addSupplyRequestDTO.Quantity,
                DeliveryLocation = addSupplyRequestDTO.DeliveryLocation,
                PreferredDeliveryDate =
                    addSupplyRequestDTO.PreferredDeliveryDate!.Value,
                Status = "Pending"
            };

            await dbContext.SupplyRequests.AddAsync(supplyRequest);
            await dbContext.SaveChangesAsync();

            await activityLogger.LogActivity(
                farmerId,
                $"Submitted supply request #{supplyRequest.SupplyRequestId}");

            return Ok(supplyRequest);
        }

        [HttpGet]
        public async Task<IActionResult> GetSupplyRequests()
        {
            var farmerId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var supplyRequests = await dbContext.SupplyRequests
                .Where(x => x.FarmerId == farmerId)
                .ToListAsync();

            return Ok(supplyRequests);
        }
    }
}