using AgriConnect.SupplierService.Data;
using AgriConnect.SupplierService.Model.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AgriConnect.SupplierService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Supplier")]
    public class DeliveryController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public DeliveryController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> GetDeliveries()
        {
            var supplierId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var deliveries = await dbContext.Deliveries
                .Where(d => d.SupplierId == supplierId)
                .ToListAsync();

            return Ok(deliveries);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateDelivery(
            int id, UpdateDeliveryDTO updateDeliveryDTO)
        {
            var supplierId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var delivery = await dbContext.Deliveries
                .FirstOrDefaultAsync(d =>
                    d.DeliveryId == id &&
                    d.SupplierId == supplierId);

            if (delivery == null)
            {
                return NotFound("Delivery not found");
            }

            var validTransition =
                (delivery.Status == "Pending" &&
                 updateDeliveryDTO.Status == "Dispatched")
                ||
                (delivery.Status == "Dispatched" &&
                 updateDeliveryDTO.Status == "Delivered");

            if (!validTransition)
            {
                return BadRequest("Invalid delivery status update");
            }

            delivery.Status = updateDeliveryDTO.Status;

            await dbContext.SaveChangesAsync();

            return Ok(delivery);
        }
    }
}