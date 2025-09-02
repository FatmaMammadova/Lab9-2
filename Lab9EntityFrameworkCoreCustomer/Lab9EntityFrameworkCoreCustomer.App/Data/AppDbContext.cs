using Lab9EntityFrameworkCoreCustomer.App.Models;
using Microsoft.EntityFrameworkCore;

namespace Lab9EntityFrameworkCoreCustomer.App.Data
{
    internal class AppDbContext:DbContext
    {
        public DbSet<Customer> Customers { get; set; }
        public DbSet<Catagory> Catagory { get; set; }
        public DbSet<Product> Product { get; set; }

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Server=DESKTOP-NQM72CI\\SQLEXPRESS;Database=Lab9OrmDb;Trusted_Connection=True;TrustServerCertificate=True");
        }
    }
}
