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
    public class InventoryController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public InventoryController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost]
        public async Task<IActionResult> AddInventory(
            AddInventoryDTO addInventoryDTO)
        {
            var supplierId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var inventory = new Inventory
            {
                SupplierId = supplierId,
                ItemName = addInventoryDTO.ItemName,
                StockQuantity = addInventoryDTO.StockQuantity,
                UnitPrice = addInventoryDTO.UnitPrice
            };

            await dbContext.Inventories.AddAsync(inventory);
            await dbContext.SaveChangesAsync();

            return Ok(inventory);
        }

        [HttpGet]
        public async Task<IActionResult> GetInventory()
        {
            var supplierId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var inventory = await dbContext.Inventories
                .Where(i => i.SupplierId == supplierId)
                .ToListAsync();

            return Ok(inventory);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateInventory(
            int id, AddInventoryDTO updateInventoryDTO)
        {
            var supplierId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var inventory = await dbContext.Inventories
                .FirstOrDefaultAsync(i =>
                    i.InventoryId == id &&
                    i.SupplierId == supplierId);

            if (inventory == null)
            {
                return NotFound("Inventory item not found");
            }

            inventory.ItemName = updateInventoryDTO.ItemName;
            inventory.StockQuantity =
                updateInventoryDTO.StockQuantity;
            inventory.UnitPrice = updateInventoryDTO.UnitPrice;

            await dbContext.SaveChangesAsync();

            return Ok(inventory);
        }

        [HttpDelete("{id}")]
        public async Task<IActionResult> DeleteInventory(int id)
        {
            var supplierId = int.Parse(
                User.FindFirstValue(ClaimTypes.NameIdentifier)!);

            var inventory = await dbContext.Inventories
                .FirstOrDefaultAsync(i =>
                    i.InventoryId == id &&
                    i.SupplierId == supplierId);

            if (inventory == null)
            {
                return NotFound("Inventory item not found");
            }

            dbContext.Inventories.Remove(inventory);
            await dbContext.SaveChangesAsync();

            return Ok("Inventory item deleted successfully");
        }
    }
}