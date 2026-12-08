using AgriConnect.SupplierService.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace AgriConnect.SupplierService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FarmerDeliveriesController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IConfiguration configuration;

        public FarmerDeliveriesController(
            ApplicationDbContext dbContext,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.configuration = configuration;
        }

        [HttpGet("{orderId}")]
        public async Task<IActionResult> GetDelivery(int orderId)
        {
            var expectedKey =
                configuration["ServiceAuthentication:FarmerApiKey"];

            var receivedKey =
                Request.Headers["X-Api-Key"].ToString();

            if (string.IsNullOrWhiteSpace(expectedKey) ||
                string.IsNullOrWhiteSpace(receivedKey))
            {
                return Unauthorized();
            }

            if (!CryptographicOperations.FixedTimeEquals(
                Encoding.UTF8.GetBytes(expectedKey),
                Encoding.UTF8.GetBytes(receivedKey)))
            {
                return Unauthorized();
            }

            var delivery = await dbContext.Deliveries
                .FirstOrDefaultAsync(x => x.OrderId == orderId);

            if (delivery == null)
            {
                return NotFound("Delivery not found.");
            }

            return Ok(delivery);
        }
    }
}