using AgriConnect.OfficerService.Model.Entity;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.OfficerService.Data
{
    public static class DbInitializer
    {
        public static async Task SeedAsync(
            ApplicationDbContext dbContext,
            IConfiguration configuration)
        {
            var email = "officer@example.com";

            var existingOfficer = await dbContext.AgricultureOfficers
                .FirstOrDefaultAsync(o => o.Email == email);

            if (existingOfficer != null)
            {
                return;
            }

            var password = configuration["InitialOfficer:Password"];

            if (string.IsNullOrWhiteSpace(password))
            {
                return;
            }

            var officer = new AgricultureOfficer
            {
                FullName = "Nimal Perera",
                Email = email,
                PhoneNumber = "0773456789",
                Region = "Kurunegala"
            };

            var passwordHasher =
                new PasswordHasher<AgricultureOfficer>();

            officer.PasswordHash = passwordHasher.HashPassword(
                officer, password);

            await dbContext.AgricultureOfficers.AddAsync(officer);
            await dbContext.SaveChangesAsync();
        }
    }
}