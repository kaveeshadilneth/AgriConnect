using AgriConnect.OfficerService.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.OfficerService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<AgricultureOfficer> AgricultureOfficers { get; set; }

        public DbSet<Verification> Verifications { get; set; }
    }
}