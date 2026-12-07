using AgriConnect.SupplierService.Data;
using AgriConnect.SupplierService.Model.DTOs;
using AgriConnect.SupplierService.Model.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AgriConnect.SupplierService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Supplier")]
    public class QuotationController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public QuotationController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost]
        public async Task<IActionResult> AddQuotation(
            AddQuotationDTO addQuotationDTO)
        {
            var supplierId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var existingQuotation = await dbContext.Quotations
                .FirstOrDefaultAsync(q =>
                    q.SupplierId == supplierId &&
                    q.SupplyRequestId ==
                    addQuotationDTO.SupplyRequestId);

            if (existingQuotation != null)
            {
                return BadRequest(
                    "You have already submitted a quotation for this request");
            }

            if (addQuotationDTO.EstimatedDeliveryDate!.Value.Date
                < DateTime.Today)
            {
                return BadRequest("Invalid delivery date");
            }

            var quotation = new Quotation
            {
                SupplierId = supplierId,
                SupplyRequestId = addQuotationDTO.SupplyRequestId,
                Price = addQuotationDTO.Price,
                StockQuantity = addQuotationDTO.StockQuantity,
                EstimatedDeliveryDate =
                    addQuotationDTO.EstimatedDeliveryDate.Value
            };

            await dbContext.Quotations.AddAsync(quotation);
            await dbContext.SaveChangesAsync();

            return Ok(quotation);
        }

        [HttpGet]
        public async Task<IActionResult> GetQuotations()
        {
            var supplierId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var quotations = await dbContext.Quotations
                .Where(q => q.SupplierId == supplierId)
                .ToListAsync();

            return Ok(quotations);
        }
    }
}