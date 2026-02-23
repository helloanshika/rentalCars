using Microsoft.EntityFrameworkCore;

namespace RentalCars.Models
{
    public class AppDb : DbContext
    {

        // connection est 
        //TABLE
        //ADD

        protected override void OnConfiguring(DbContextOptionsBuilder optionsBuilder)
        {
            optionsBuilder.UseSqlServer("Data Source=ANSHIKA;Initial Catalog=db_cars;Integrated Security=true;TrustServerCertificate=true");
        }

        public DbSet<Car> Cars { get; set; }            
    }
}
