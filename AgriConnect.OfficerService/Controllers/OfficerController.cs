using AgriConnect.OfficerService.Data;
using AgriConnect.OfficerService.Model.DTOs;
using AgriConnect.OfficerService.Model.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace AgriConnect.OfficerService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class OfficerController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public OfficerController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(
            LoginOfficerDTO loginOfficerDTO)
        {
            var officer = await dbContext.AgricultureOfficers
                .FirstOrDefaultAsync(o =>
                    o.Email == loginOfficerDTO.Email);

            if (officer == null)
            {
                return Unauthorized("Invalid email or password");
            }

            var passwordHasher =
                new PasswordHasher<AgricultureOfficer>();

            var result = passwordHasher.VerifyHashedPassword(
                officer,
                officer.PasswordHash,
                loginOfficerDTO.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return Unauthorized("Invalid email or password");
            }

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    officer.OfficerId.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    officer.FullName),

                new Claim(
                    ClaimTypes.Email,
                    officer.Email),

                new Claim(
                    ClaimTypes.Role,
                    "Officer")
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
                OfficerId = officer.OfficerId,
                FullName = officer.FullName
            });
        }
    }
}