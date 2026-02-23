using Microsoft.AspNetCore.Mvc;
using RentalCars.Models;
using System.ComponentModel.DataAnnotations.Schema;
namespace RentalCars.Controllers
{
    public class MyCarsController : Controller
    {
        private readonly IWebHostEnvironment _environment;


        public AppDb _DB;
        public MyCarsController(IWebHostEnvironment environment)
        {
            _DB = new AppDb();
            _environment = environment;
        }
        public IActionResult AddingCars()
        {
            return View();
        }

        [HttpPost]
        public IActionResult AddingCars(Car car)
        {
            if (car.ImageFile != null && car.ImageFile.Length > 0)
            {
                string folderPath = Path.Combine(_environment.WebRootPath, "Images");

                if (!Directory.Exists(folderPath))
                {
                    Directory.CreateDirectory(folderPath);
                }

                string fileName = Guid.NewGuid().ToString() + Path.GetExtension(car.ImageFile.FileName);
                string filePath = Path.Combine(folderPath, fileName);

                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    car.ImageFile.CopyTo(stream);
                }

                car.ImageUrl = "/Images/" + fileName;
            }

            _DB.Add(car);
            _DB.SaveChanges();

            return RedirectToAction("CarList");
        }

        public IActionResult CarList() {
            var res = _DB.Cars.ToList();
            return View(res);   
        }

    }
}
