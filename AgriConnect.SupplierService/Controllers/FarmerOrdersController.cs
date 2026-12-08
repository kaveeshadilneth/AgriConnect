using AgriConnect.SupplierService.Data;
using AgriConnect.SupplierService.Model.DTOs;
using AgriConnect.SupplierService.Model.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;
using System.Data;

namespace AgriConnect.SupplierService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FarmerOrdersController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IConfiguration configuration;

        public FarmerOrdersController(
            ApplicationDbContext dbContext,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.configuration = configuration;
        }

        [HttpPost]
        public async Task<IActionResult> ReceiveOrder(
            ReceiveOrderDTO receiveOrderDTO)
        {
            if (!IsAuthorizedService())
            {
                return Unauthorized();
            }

            await using var transaction =
                await dbContext.Database.BeginTransactionAsync(
                    IsolationLevel.Serializable);

            var quotation = await dbContext.Quotations
                .FindAsync(receiveOrderDTO.QuotationId);

            if (quotation == null)
            {
                return NotFound("Quotation not found.");
            }

            var existingDelivery = await dbContext.Deliveries
                .FirstOrDefaultAsync(x =>
                    x.OrderId == receiveOrderDTO.OrderId);

            if (existingDelivery != null)
            {
                if (existingDelivery.SupplierId !=
                    quotation.SupplierId)
                {
                    return Conflict("Order details do not match.");
                }

                return Ok(existingDelivery);
            }

            var delivery = new Delivery
            {
                OrderId = receiveOrderDTO.OrderId,
                SupplierId = quotation.SupplierId,
                Status = "Pending"
            };

            await dbContext.Deliveries.AddAsync(delivery);

            await dbContext.SaveChangesAsync();

            await transaction.CommitAsync();

            return Ok(delivery);
        }

        private bool IsAuthorizedService()
        {
            var expectedKey =
                configuration["ServiceAuthentication:FarmerApiKey"];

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