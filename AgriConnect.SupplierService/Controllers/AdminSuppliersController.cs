using AgriConnect.SupplierService.Data;
using AgriConnect.SupplierService.Model.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace AgriConnect.SupplierService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminSuppliersController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IConfiguration configuration;

        public AdminSuppliersController(
            ApplicationDbContext dbContext,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetSuppliers()
        {
            if (!IsAuthorizedService())
            {
                return Unauthorized();
            }

            var suppliers = await dbContext.Suppliers
                .Select(x => new
                {
                    x.SupplierId,
                    x.CompanyName,
                    x.Email,
                    x.PhoneNumber,
                    x.Address
                })
                .ToListAsync();

            return Ok(suppliers);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateSupplier(
            int id, UpdateSupplierDTO updateSupplierDTO)
        {
            if (!IsAuthorizedService())
            {
                return Unauthorized();
            }

            var supplier = await dbContext.Suppliers.FindAsync(id);

            if (supplier == null)
            {
                return NotFound("Supplier not found.");
            }

            var emailExists = await dbContext.Suppliers
                .AnyAsync(x =>
                    x.Email == updateSupplierDTO.Email &&
                    x.SupplierId != id);

            if (emailExists)
            {
                return BadRequest("Email already exists.");
            }

            supplier.CompanyName = updateSupplierDTO.CompanyName;
            supplier.Email = updateSupplierDTO.Email;
            supplier.PhoneNumber = updateSupplierDTO.PhoneNumber;
            supplier.Address = updateSupplierDTO.Address;

            await dbContext.SaveChangesAsync();

            return Ok("Supplier account updated successfully.");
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