using AgriConnect.AdministrationService.Model.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.AdministrationService.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(
            ApplicationDbContext dbContext,
            IConfiguration configuration)
        {
            var email = "admin@example.com";

            var existingAdmin = await dbContext.Administrators
                .FirstOrDefaultAsync(a => a.Email == email);

            if (existingAdmin != null)
            {
                return;
            }

            var password = configuration["InitialAdmin:Password"];

            if (string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            var admin = new Administrator
            {
                FullName = "System Administrator",
                Email = email
            };

            var passwordHasher =
                new PasswordHasher<Administrator>();

            admin.PasswordHash = passwordHasher.HashPassword(
                admin, password);

            await dbContext.Administrators.AddAsync(admin);
            await dbContext.SaveChangesAsync();
        }
    }
}