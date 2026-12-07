using AgriConnect.AdministrationService.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.AdministrationService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Administrator> Administrators { get; set; }

        public DbSet<ActivityLog> ActivityLogs { get; set; }
    }
}