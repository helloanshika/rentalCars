// Models/Car.cs
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace RentalCars.Models
{
    public class Car
    {
        [Key]
        public int Id { get; set; }

        public string Model { get; set; }

        public decimal Rent { get; set; }

        public string Description { get; set; }

       // public bool IsBooked { get; set; }

        public string ImageUrl { get; set; }
        [NotMapped]
        public IFormFile ImageFile { get; set; }

    }
}

