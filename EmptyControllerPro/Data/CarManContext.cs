using EmptyControllerPro.Models;
using Microsoft.EntityFrameworkCore;

namespace EmptyControllerPro.Data
{
    public class CarManContext : DbContext
    {
        //public CarManContext(DbContextOptions<CarManContext> options) : base(options)
        //{
        //}
        public DbSet<Car> Cars { get; set; }
        public DbSet<Manufacturer> Manufacturers { get; set; }
        public CarManContext(DbContextOptions<CarManContext>options):base(options)
        {
        }
        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            //Connection string
            optionsBuilder.UseSqlServer("data source=VIJIT_SHETTY;database=EFCoreBasicsAssignment;integrated security=true;trustservercertificate=true");
        }
        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            //Model Setup
            modelBuilder.Entity<Car>()
                .HasData(

                new Car { CarId = 1, Name = "Model S", Price = 79999.99M, Year = 2020, ManufacturerId = 1 },
                new Car { CarId = 2, Name = "Mustang", Price = 55999.99M, Year = 2019, ManufacturerId = 2 },
                new Car { CarId = 3, Name = "Civic", Price = 24999.99M, Year = 2021, ManufacturerId = 3 }
                );
            modelBuilder.Entity<Manufacturer>()
                .HasData(
                new Manufacturer { ManufacturerId = 1, Name = "Tesla", Country = "USA" },
                new Manufacturer { ManufacturerId = 2, Name = "Ford", Country = "USA" },
                new Manufacturer { ManufacturerId = 3, Name = "Honda", Country = "Japan" }
                );
        }
    }
}
