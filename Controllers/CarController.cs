using Microsoft.AspNetCore.Mvc;
using RentalCars.Models;
using System.Collections.Generic;
using System.Linq;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Http;
using System.IO;

namespace RentalCars.Controllers
{
    public class CarController : Controller
    {

        private readonly IWebHostEnvironment _environment;

        public CarController(IWebHostEnvironment environment)
        {
            _environment = environment;
        }
    
        public static List<Car> cars = new List<Car>()
        {
            new Car { Id = 1, Model="BMW X5", Rent=5000, Description="Luxury SUV with premium comfort", ImageUrl="/images/download.jpg" },
            new Car { Id = 2, Model="Audi A4", Rent=4000, Description="Premium Sedan for business class", ImageUrl="/images/download (2).jpg" },
            new Car { Id = 3, Model="Swift", Rent=1500, Description="Budget friendly hatchback", ImageUrl="/images/download (3).jpg" },
            new Car { Id = 4, Model="Hyundai Creta", Rent=2500, Description="Compact SUV with modern features", ImageUrl="/images/download (4).jpg" },
            new Car { Id = 5, Model="Toyota Fortuner", Rent=6000, Description="Powerful SUV for long drives", ImageUrl="/images/download (5).jpg" },
            new Car { Id = 6, Model="Mahindra Thar", Rent=3500, Description="Adventure ready off-road SUV", ImageUrl="/images/download (6).jpg" },
            new Car { Id = 7, Model="Honda City", Rent=3000, Description="Comfortable sedan for city rides", ImageUrl="/images/download (7).jpg" },
            new Car { Id = 8, Model="Kia Seltos", Rent=2800, Description="Stylish SUV with great mileage", ImageUrl="/images/download (8).jpg" },
            new Car { Id = 9, Model="Mercedes C-Class", Rent=8000, Description="Luxury premium class sedan", ImageUrl="/images/download (9).jpg" },
            new Car { Id = 10, Model="Skoda Octavia", Rent=3500, Description="Spacious and powerful sedan", ImageUrl="/images/download (10).jpg" },
            new Car { Id = 11, Model="Tata Nexon", Rent=2200, Description="Compact SUV with safety features", ImageUrl="/images/download (11).jpg" },
            new Car { Id = 12, Model="Renault Duster", Rent=2400, Description="Reliable SUV for highways", ImageUrl="/images/download (12).jpg" },
            new Car { Id = 13, Model="MG Hector", Rent=3200, Description="Feature loaded SUV", ImageUrl="/images/download (13).jpg" },
            new Car { Id = 14, Model="Maruti Brezza", Rent=2100, Description="Affordable SUV for daily use", ImageUrl="/images/download (14).jpg" },
            new Car { Id = 15, Model="Volkswagen Polo", Rent=1800, Description="Sporty hatchback", ImageUrl="/images/download (15).jpg" },
            new Car { Id = 16, Model="Hyundai Verna", Rent=2900, Description="Premium mid-size sedan", ImageUrl="/images/download (16).jpg" },
            new Car { Id = 17, Model="Toyota Innova", Rent=4500, Description="Perfect family MPV", ImageUrl="/images/download (17).jpg" },
            new Car { Id = 18, Model="Jeep Compass", Rent=5000, Description="Premium off-road SUV", ImageUrl="/images/download (18).jpg" },
            new Car { Id = 19, Model="Nissan Magnite", Rent=2000, Description="Compact SUV with smart design", ImageUrl="/images/download (19).jpg" },
            new Car { Id = 20, Model="Tata Harrier", Rent=3800, Description="Bold and powerful SUV", ImageUrl="/images/download (20).jpg" }
        };

        public static List<Booking> bookings = new List<Booking>();



        public IActionResult AddCar()
        {
            return View();
        }

        //[HttpPost]
        //public IActionResult AddCar(Car car)
        //{
        //    car.Id = cars.Count + 1;
        //    cars.Add(car);
        //    return RedirectToAction("CarList");
        //}

        [HttpPost]
        public IActionResult AddCar(Car car, IFormFile ImageFile)
        {
            if (ImageFile != null && ImageFile.Length > 0)
            {
                string folderPath = Path.Combine(_environment.WebRootPath, "Images");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(ImageFile.FileName);

                string filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    ImageFile.CopyTo(stream);
                }

                // FIXED PATH
                car.ImageUrl = "/Images/" + fileName;
            }

            car.Id = cars.Count + 1;
            cars.Add(car);

            return RedirectToAction("CarList");
        }

        public IActionResult CarList()
        {
            return View(cars);
        }

        public IActionResult Book(int id)
        {
            var car = cars.FirstOrDefault(c => c.Id == id);
            return View(car);
        }

        [HttpPost]
        public IActionResult ConfirmBooking(int carId, string email)
        {
            bookings.Add(new Booking
            {
                CarId = carId,
                UserEmail = email,
                Status = "Pending"
            });

            return RedirectToAction("BookingStatus");
        }

        public IActionResult BookingStatus()
        {
            return View(bookings);
        }

        public IActionResult Approve(int id)
        {
            var booking = bookings.FirstOrDefault(b => b.Id == id);
            booking.Status = "Approved";
            return RedirectToAction("BookingStatus");
        }
    }
}
