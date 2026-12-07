using AgriConnect.FarmerService.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace AgriConnect.FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierRequestsController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IConfiguration configuration;

        public SupplierRequestsController(
            ApplicationDbContext dbContext,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetSupplyRequests()
        {
            var expectedKey =
                configuration["ServiceAuthentication:SupplierApiKey"];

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

            var supplyRequests = await dbContext.SupplyRequests
                .Where(x => x.Status == "Pending")
                .Select(x => new
                {
                    x.SupplyRequestId,
                    x.ItemName,
                    x.Quantity,
                    x.DeliveryLocation,
                    x.PreferredDeliveryDate,
                    x.Status
                })
                .ToListAsync();

            return Ok(supplyRequests);
        }
    }
}