using Microsoft.AspNetCore.Mvc;
using RentalCars.Models;
using System.Collections.Generic;

namespace RentalCars.Controllers
{
    public class AccountController : Controller
    {
        public static List<User> users = new List<User>();

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        public IActionResult Register(User user)
        {
            users.Add(user);
            return RedirectToAction("AddCar", "Car");
        }
    }
}
