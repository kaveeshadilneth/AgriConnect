using Microsoft.EntityFrameworkCore;
using AgriConnect.FarmerService.Model.Entity;

namespace AgriConnect.FarmerService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Farmer> Farmers { get; set; }

        public DbSet<SupplyRequest> SupplyRequests { get; set; }

        public DbSet<CropListing> CropListings { get; set; }

        public DbSet<Order> Orders { get; set; }
    }
}