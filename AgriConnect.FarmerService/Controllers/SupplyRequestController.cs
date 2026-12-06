using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.Model.Entity;
using AgriConnect.FarmerService.Model.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplyRequestController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public SupplyRequestController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost]
        public async Task<IActionResult> AddSupplyRequest(
            AddSupplyRequestDTO addSupplyRequestDTO)
        {
            var farmer = await dbContext.Farmers
                .FindAsync(addSupplyRequestDTO.FarmerId);

            if (farmer == null)
            {
                return NotFound("Farmer not found");
            }

            var supplyRequest = new SupplyRequest()
            {
                FarmerId = addSupplyRequestDTO.FarmerId,
                ItemName = addSupplyRequestDTO.ItemName,
                Quantity = addSupplyRequestDTO.Quantity,
                DeliveryLocation = addSupplyRequestDTO.DeliveryLocation,
                PreferredDeliveryDate = addSupplyRequestDTO.PreferredDeliveryDate.Value,
                Status = "Pending"
            };

            await dbContext.SupplyRequests.AddAsync(supplyRequest);
            await dbContext.SaveChangesAsync();

            return Ok(supplyRequest);

        }

        [HttpGet]
        public async Task<IActionResult> GetAllSupplyRequests()
        {
            var supplyRequests = await dbContext.SupplyRequests
                .ToListAsync();

            return Ok(supplyRequests);
        }
    }
}