using AgriConnect.FarmerService.Data;
using AgriConnect.FarmerService.Model.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace AgriConnect.FarmerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminFarmersController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IConfiguration configuration;

        public AdminFarmersController(
            ApplicationDbContext dbContext,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetFarmers()
        {
            if (!IsAuthorizedService())
            {
                return Unauthorized();
            }

            var farmers = await dbContext.Farmers
                .Select(x => new
                {
                    x.FarmerId,
                    x.FullName,
                    x.Email,
                    x.PhoneNumber,
                    x.Address
                })
                .ToListAsync();

            return Ok(farmers);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateFarmer(
            int id, UpdateFarmerDTO updateFarmerDTO)
        {
            if (!IsAuthorizedService())
            {
                return Unauthorized();
            }

            var farmer = await dbContext.Farmers.FindAsync(id);

            if (farmer == null)
            {
                return NotFound("Farmer not found.");
            }

            var emailExists = await dbContext.Farmers
                .AnyAsync(x =>
                    x.Email == updateFarmerDTO.Email &&
                    x.FarmerId != id);

            if (emailExists)
            {
                return BadRequest("Email already exists.");
            }

            farmer.FullName = updateFarmerDTO.FullName;
            farmer.Email = updateFarmerDTO.Email;
            farmer.PhoneNumber = updateFarmerDTO.PhoneNumber;
            farmer.Address = updateFarmerDTO.Address;

            await dbContext.SaveChangesAsync();

            return Ok("Farmer account updated successfully.");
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