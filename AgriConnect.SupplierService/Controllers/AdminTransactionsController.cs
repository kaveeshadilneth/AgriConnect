using AgriConnect.SupplierService.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace AgriConnect.SupplierService.Controllers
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

        [HttpGet("Quotations")]
        public async Task<IActionResult> GetQuotations()
        {
            if (!IsAuthorizedService())
            {
                return Unauthorized();
            }

            var quotations = await dbContext.Quotations
                .ToListAsync();

            return Ok(quotations);
        }

        [HttpGet("Deliveries")]
        public async Task<IActionResult> GetDeliveries()
        {
            if (!IsAuthorizedService())
            {
                return Unauthorized();
            }

            var deliveries = await dbContext.Deliveries
                .ToListAsync();

            return Ok(deliveries);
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