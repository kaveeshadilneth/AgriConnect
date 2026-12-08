using AgriConnect.AdministrationService.Data;
using AgriConnect.AdministrationService.Model.DTOs;
using AgriConnect.AdministrationService.Model.Entity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using System.Security.Claims;

namespace AgriConnect.AdministrationService.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AdminController : ControllerBase
    {
        private readonly ApplicationDbContext dbContext;

        public AdminController(ApplicationDbContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpPost("Login")]
        public async Task<IActionResult> Login(
            LoginAdminDTO loginAdminDTO)
        {
            var admin = await dbContext.Administrators
                .FirstOrDefaultAsync(a =>
                    a.Email == loginAdminDTO.Email);

            if (admin == null)
            {
                return Unauthorized("Invalid email or password");
            }

            var passwordHasher =
                new PasswordHasher<Administrator>();

            var result = passwordHasher.VerifyHashedPassword(
                admin,
                admin.PasswordHash,
                loginAdminDTO.Password);

            if (result == PasswordVerificationResult.Failed)
            {
                return Unauthorized("Invalid email or password");
            }

            var claims = new List<Claim>
            {
                new Claim(
                    ClaimTypes.NameIdentifier,
                    admin.AdministratorId.ToString()),

                new Claim(
                    ClaimTypes.Name,
                    admin.FullName),

                new Claim(
                    ClaimTypes.Email,
                    admin.Email),

                new Claim(
                    ClaimTypes.Role,
                    "Admin")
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
                AdministratorId = admin.AdministratorId,
                FullName = admin.FullName
            });
        }
    }
}