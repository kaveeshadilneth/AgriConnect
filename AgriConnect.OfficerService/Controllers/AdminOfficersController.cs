using AgriConnect.OfficerService.Data;
using AgriConnect.OfficerService.Model.DTOs;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using System.Security.Cryptography;
using System.Text;

namespace AgriConnect.OfficerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminOfficersController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;
        private readonly IConfiguration configuration;

        public AdminOfficersController(
            ApplicationDbContext dbContext,
            IConfiguration configuration)
        {
            this.dbContext = dbContext;
            this.configuration = configuration;
        }

        [HttpGet]
        public async Task<IActionResult> GetOfficers()
        {
            if (!IsAuthorizedService())
            {
                return Unauthorized();
            }

            var officers = await dbContext.AgricultureOfficers
                .Select(x => new
                {
                    x.OfficerId,
                    x.FullName,
                    x.Email,
                    x.PhoneNumber,
                    x.Region
                })
                .ToListAsync();

            return Ok(officers);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> UpdateOfficer(
            int id, UpdateOfficerDTO updateOfficerDTO)
        {
            if (!IsAuthorizedService())
            {
                return Unauthorized();
            }

            var officer = await dbContext.AgricultureOfficers
                .FindAsync(id);

            if (officer == null)
            {
                return NotFound("Officer not found.");
            }

            var emailExists = await dbContext.AgricultureOfficers
                .AnyAsync(x =>
                    x.Email == updateOfficerDTO.Email &&
                    x.OfficerId != id);

            if (emailExists)
            {
                return BadRequest("Email already exists.");
            }

            officer.FullName = updateOfficerDTO.FullName;
            officer.Email = updateOfficerDTO.Email;
            officer.PhoneNumber = updateOfficerDTO.PhoneNumber;
            officer.Region = updateOfficerDTO.Region;

            await dbContext.SaveChangesAsync();

            return Ok("Officer account updated successfully.");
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