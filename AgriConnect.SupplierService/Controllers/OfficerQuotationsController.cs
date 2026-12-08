using AgriConnect.SupplierService.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace AgriConnect.SupplierService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfficerQuotationsController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IConfiguration configuration;

        public OfficerQuotationsController(
            ApplicationDbContext dbContext,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.configuration = configuration;
        }

        [HttpGet("{supplyRequestId}")]
        public async Task<IActionResult> GetQuotations(
            int supplyRequestId)
        {
            var expectedKey =
                configuration["ServiceAuthentication:OfficerApiKey"];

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

            var quotations = await dbContext.Quotations
                .Where(x => x.SupplyRequestId == supplyRequestId)
                .ToListAsync();

            return Ok(quotations);
        }
    }
}