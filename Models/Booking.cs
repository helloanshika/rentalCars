// Models/Booking.cs
namespace RentalCars.Models
{
    public class Booking
    {
        public int Id { get; set; }

        public int CarId { get; set; }

        public string UserEmail { get; set; }

        public string Status { get; set; } = "Pending";
    }
}

