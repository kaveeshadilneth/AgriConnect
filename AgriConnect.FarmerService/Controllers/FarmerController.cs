using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.Model.Entity;
using AgriConnect.FarmerService.Model.DTOs;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace AgriConnect.FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class FarmerController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public FarmerController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost("Register")]
        public async Task<IActionResult> Register(AddFarmerDTO addFarmerDTO)
        {
            var existingFarmer = await dbContext.Farmers
                .FirstOrDefaultAsync(f => f.Email == addFarmerDTO.Email);

            if (existingFarmer != null)
            {
                return BadRequest("Email already registered");
            }

            var farmer = new Farmer()
            {
                FullName = addFarmerDTO.FullName,
                Email = addFarmerDTO.Email,
                PhoneNumber = addFarmerDTO.PhoneNumber,
                Address = addFarmerDTO.Address
            };

            var passwordHasher = new PasswordHasher<Farmer>();

            farmer.PasswordHash = passwordHasher.HashPassword(
                farmer, addFarmerDTO.Password);

            await dbContext.Farmers.AddAsync(farmer);
            await dbContext.SaveChangesAsync();

            return Ok("Farmer registered successfully");
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(LoginFarmerDTO loginFarmerDTO)
        {
            var farmer = await dbContext.Farmers
                .FirstOrDefaultAsync(f => f.Email == loginFarmerDTO.Email);

            if (farmer == null)
            {
                return Unauthorized("Invalid email or password");
            }

            var passwordHasher = new PasswordHasher<Farmer>();

            var result = passwordHasher.VerifyHashedPassword(
                farmer, farmer.PasswordHash, loginFarmerDTO.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return Unauthorized("Invalid email or password");
            }

            var claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier, farmer.FarmerId.ToString()),
                new Claim(ClaimTypes.Name, farmer.FullName),
                new Claim(ClaimTypes.Email, farmer.Email),
                new Claim(ClaimTypes.Role, "Farmer")
            };

            var identity = new ClaimsIdentity(
                claims, CookieAuthenticationDefaults.AuthenticationScheme);

            await HttpContext.SignInAsync(
                CookieAuthenticationDefaults.AuthenticationScheme,
                new ClaimsPrincipal(identity));

            return Ok(new
            {
                Message = "Login successful",
                FarmerId = farmer.FarmerId
            });
        }
    }
}