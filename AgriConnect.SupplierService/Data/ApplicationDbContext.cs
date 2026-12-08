using AgriConnect.SupplierService.Model.Entity;
using Microsoft.EntityFrameworkCore;

namespace AgriConnect.SupplierService.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(
            DbContextOptions<ApplicationDbContext> options)
            : base(options)
        {
        }

        public DbSet<Supplier> Suppliers { get; set; }
        public DbSet<Inventory> Inventories { get; set; }
        public DbSet<Quotation> Quotations { get; set; }
        public DbSet<Delivery> Deliveries { get; set; }
    }
}