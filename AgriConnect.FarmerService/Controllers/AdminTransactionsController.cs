using AgriConnect.FarmerService.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace AgriConnect.FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminTransactionsController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IConfiguration configuration;

        public AdminTransactionsController(
            ApplicationDbContext dbContext,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.configuration = configuration;
        }

        [HttpGet("SupplyRequests")]
        public async Task<IActionResult> GetSupplyRequests()
        {
            if (!IsAuthorizedService())
            {
                return Unauthorized();
            }

            var supplyRequests = await dbContext.SupplyRequests
                .ToListAsync();

            return Ok(supplyRequests);
        }

        [HttpGet("Orders")]
        public async Task<IActionResult> GetOrders()
        {
            if (!IsAuthorizedService())
            {
                return Unauthorized();
            }

            var orders = await dbContext.Orders
                .ToListAsync();

            return Ok(orders);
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