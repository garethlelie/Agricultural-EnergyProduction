using Agri_EnergyMVC.Models;
using Microsoft.EntityFrameworkCore;

namespace Agri_EnergyAPI.Model
{
    // The EF Core database context for the Agri-Energy system
    public class AgriEnergyDBContext : DbContext
    {
        // Represents the Farmers table in the database
        public DbSet<Farmer> Farmers { get; set; }

        // Represents the Employees table in the database
        public DbSet<Employee> Employees { get; set; }

        // Represents the Products table in the database
        public DbSet<Product> Products { get; set; }

        // Constructor accepting DbContextOptions, passed to the base constructor
        public AgriEnergyDBContext(DbContextOptions<AgriEnergyDBContext> options)
            : base(options)
        {
        }

        // Configures the entity relationships and model settings using Fluent API
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Add Fluent API configurations here if needed in future.
            // Example: modelBuilder.Entity<Product>().HasIndex(p => p.ProductCategory);
        }
    }
}
