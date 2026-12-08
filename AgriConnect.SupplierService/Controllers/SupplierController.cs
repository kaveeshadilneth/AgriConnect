using AgriConnect.SupplierService.Data;
using AgriConnect.SupplierService.Model.DTOs;
using AgriConnect.SupplierService.Model.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace AgriConnect.SupplierService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class SupplierController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public SupplierController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(
            AddSupplierDTO addSupplierDTO)
        {
            var existingSupplier = await dbContext.Suppliers
                .FirstOrDefaultAsync(s =>
                    s.Email == addSupplierDTO.Email);

            if (existingSupplier != null)
            {
                return BadRequest("Email already registered");
            }

            var supplier = new Supplier
            {
                CompanyName = addSupplierDTO.CompanyName,
                Email = addSupplierDTO.Email,
                PhoneNumber = addSupplierDTO.PhoneNumber,
                Address = addSupplierDTO.Address
            };

            var passwordHasher = new PasswordHasher<Supplier>();

            supplier.PasswordHash = passwordHasher.HashPassword(
                supplier, addSupplierDTO.Password);

            await dbContext.Suppliers.AddAsync(supplier);
            await dbContext.SaveChangesAsync();

            return Ok("Supplier registered successfully");
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(
            LoginSupplierDTO loginSupplierDTO)
        {
            var supplier = await dbContext.Suppliers
                .FirstOrDefaultAsync(s =>
                    s.Email == loginSupplierDTO.Email);

            if (supplier == null)
            {
                return Unauthorized("Invalid email or password");
            }

            var passwordHasher = new PasswordHasher<Supplier>();

            var result = passwordHasher.VerifyHashedPassword(
                supplier,
                supplier.PasswordHash,
                loginSupplierDTO.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return Unauthorized("Invalid email or password");
            }

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    supplier.SupplierId.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    supplier.CompanyName),

                new Claim(
                    ClaimTypes.Email,
                    supplier.Email),

                new Claim(
                    ClaimTypes.Role,
                    "Supplier")
            };

            var claimsIdentity = new ClaimsIdentity(
                claims,
                CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(claimsIdentity));

            return Ok(new
            {
                Message = "Login successful",
                SupplierId = supplier.SupplierId,
                CompanyName = supplier.CompanyName
            });
        }
    }
}