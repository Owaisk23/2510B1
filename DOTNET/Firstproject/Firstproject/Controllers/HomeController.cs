using Firstproject.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace Firstproject.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        public HomeController(ILogger<HomeController> logger)
        {
            _logger = logger;
        }

        [HttpGet]
        public IActionResult Index()
        {
            //ViewBag.Name = "Owais Ahmed Khan";
            //ViewBag.Designation = "Software Developer";
            return View();
        }

        [HttpPost]
        public IActionResult Index(string email, string pwd)
        {
            if(email == "admin@gmail.com" && pwd == "aptech")
            {
                TempData["email"] = "Hello" + email;
                TempData.Keep();

                return RedirectToAction("Privacy");
            }


            return View();
        }

        public IActionResult About()
        {
            ViewData["Company"] = "Devtrio Ltd.";
            ViewData["Address"] = "Karachi, Pakistan";
            TempData.Keep();
            return View();
        }

        public IActionResult Contact()
        {
            TempData["Mail"] = "devtrio@gmail.com";
            TempData.Keep();
            return View();
        }

        public IActionResult Privacy()
        {
            TempData.Keep();
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
