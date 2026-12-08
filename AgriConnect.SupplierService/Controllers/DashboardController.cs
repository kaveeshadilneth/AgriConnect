using AgriConnect.SupplierService.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Authorization;
using System.Security.Claims;

namespace AgriConnect.SupplierService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Supplier")]
    public class DashboardController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public DashboardController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet("{supplierId}")]
        public async Task<IActionResult> GetDashboard(int supplierId)
        {
            var loggedInSupplierId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            if (loggedInSupplierId != supplierId)
            {
                return Forbid();
            }

            var supplier = await dbContext.Suppliers
                .FindAsync(supplierId);

            if (supplier == null)
            {
                return NotFound("Supplier not found");
            }

            var dashboard = new
            {
                TotalInventoryItems = await dbContext.Inventories
                    .CountAsync(i => i.SupplierId == supplierId),

                TotalQuotations = await dbContext.Quotations
                    .CountAsync(q => q.SupplierId == supplierId),

                TotalDeliveries = await dbContext.Deliveries
                    .CountAsync(d => d.SupplierId == supplierId),

                PendingDeliveries = await dbContext.Deliveries
                    .CountAsync(d => d.SupplierId == supplierId &&
                                     d.Status == "Pending"),

                DispatchedDeliveries = await dbContext.Deliveries
                    .CountAsync(d => d.SupplierId == supplierId &&
                                     d.Status == "Dispatched"),

                CompletedDeliveries = await dbContext.Deliveries
                    .CountAsync(d => d.SupplierId == supplierId &&
                                     d.Status == "Delivered")
            };

            return Ok(dashboard);
        }
    }
}