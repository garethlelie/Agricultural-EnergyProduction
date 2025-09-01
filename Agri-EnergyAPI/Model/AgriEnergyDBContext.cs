using Microsoft.EntityFrameworkCore;

namespace Agri_EnergyAPI.Model
{
    // Represents the Entity Framework Core database context for Agri-Energy
    public class AgriEnergyDBContext : DbContext
    {
        // DbSet representing the Farmers table in the database
        public DbSet<Farmer> Farmers { get; set; }

        // DbSet representing the Employees table in the database
        public DbSet<Employee> Employees { get; set; }

        // DbSet representing the Products table in the database
        public DbSet<Product> Products { get; set; }

        // Constructor that accepts DbContext options and passes them to the base constructor
        public AgriEnergyDBContext(DbContextOptions<AgriEnergyDBContext> options) : base(options) { }

        // Override this method to configure the model using Fluent API if needed
        //(Microsoft Learn, 2023)
        //(Beaulieu, 2014)
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Calls the base implementation to apply any default configurations
            base.OnModelCreating(modelBuilder);

            // Add custom configurations here if needed in the future
        }
    }
}

//References:
//Micr. (2023, March 28). Creating and Configuring a Model. https://learn.microsoft.com/en-us/ef/core/modeling/ (Accessed 5/14/2025)
//Beaulieu, D. (2014). What do I need to add into OnModelCreating(DbModelBuilder modelBuilder) function to define relations between Person and Role? https://stackoverflow.com/questions/13755163/what-do-i-need-to-add-into-onmodelcreatingdbmodelbuilder-modelbuilder-function (Accessed 5/14/2025)
//Microsoft Learn. (2023).DbContext.OnModelCreating(DbModelBuilder) Method.https://learn.microsoft.com/en-us/dotnet/api/system.data.entity.dbcontext.onmodelcreating?view=entity-framework-6.2.0 (Accessed 5/14/2025)