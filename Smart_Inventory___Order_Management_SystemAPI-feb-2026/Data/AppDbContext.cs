using Microsoft.EntityFrameworkCore;
using Smart_Inventory___Order_Management_SystemAPI_feb_2026.Models;

namespace Smart_Inventory___Order_Management_SystemAPI_feb_2026.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options)
            : base(options) { }

        public DbSet<Catagory> catagories { get; set; }
        public DbSet<Product> products { get; set; }



        public DbSet<Order> orders { get; set; }
        public DbSet<OrderItems> orderItems { get; set; }
    }
}
