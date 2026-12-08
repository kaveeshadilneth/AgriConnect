using AgriConnect.SupplierService.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace AgriConnect.SupplierService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FarmerQuotationsController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IConfiguration configuration;

        public FarmerQuotationsController(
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
            if (!IsAuthorizedService())
            {
                return Unauthorized();
            }

            var quotations = await (
                from quotation in dbContext.Quotations
                join supplier in dbContext.Suppliers
                on quotation.SupplierId equals supplier.SupplierId
                where quotation.SupplyRequestId == supplyRequestId
                orderby quotation.Price
                select new
                {
                    quotation.QuotationId,
                    quotation.SupplierId,
                    supplier.CompanyName,
                    quotation.SupplyRequestId,
                    quotation.Price,
                    quotation.StockQuantity,
                    quotation.EstimatedDeliveryDate
                }
            ).ToListAsync();

            return Ok(quotations);
        }

        [HttpGet("Details/{quotationId}")]
        public async Task<IActionResult> GetQuotationDetails(
            int quotationId)
        {
            if (!IsAuthorizedService())
            {
                return Unauthorized();
            }

            var quotation = await dbContext.Quotations
                .FindAsync(quotationId);

            if (quotation == null)
            {
                return NotFound("Quotation not found.");
            }

            return Ok(quotation);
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