using Microsoft.EntityFrameworkCore;
namespace StockManagementApi.Models
{
    public class AppDbContext:DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options) { }

        public DbSet<Peripheral> Peripherals { get; set; }
    }
}
