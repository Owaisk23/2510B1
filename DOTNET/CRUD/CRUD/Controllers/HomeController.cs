using CRUD.Models;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;

namespace CRUD.Controllers
{
    public class HomeController : Controller
    {
        private readonly AirbudContext db;

        public HomeController(AirbudContext _db)
        {
            db = _db;
        }

        public IActionResult Index()
        {
            return View(db.Airbuds.ToList());
        }

        [HttpGet]
        public IActionResult AddProduct()
        {
            return View();
        }


        [HttpPost]
        public IActionResult AddProduct(Airbud airbud)
        {
            db.Airbuds.Add(airbud);
            db.SaveChanges();
            return RedirectToAction("Index");
        }

        [HttpGet]
        public IActionResult EditProduct(int id)
        {
            var product = db.Airbuds.FirstOrDefault(x => x.Id == id);
            //var product = db.Airbuds.Find(id);
            return View(product);
        }


        [HttpPost]
        public IActionResult EditProduct(Airbud airbud)
        {
            db.Airbuds.Update(airbud);
            db.SaveChanges();
            return RedirectToAction("Index");
        }
        
        [HttpGet]
        public IActionResult DeleteProduct(int id)
        {
            var product = db.Airbuds.FirstOrDefault(x => x.Id == id);
            //var product = db.Airbuds.Find(id);
            return View(product);
        }


        [HttpPost]
        public IActionResult DeleteProduct(Airbud airbud)
        {
            db.Airbuds.Remove(airbud);
            db.SaveChanges();
            return RedirectToAction("Index");
        }


        public IActionResult Details(int id)
        {
            var product = db.Airbuds.FirstOrDefault(x => x.Id == id);
            //var product = db.Airbuds.Find(id);
            return View(product);
        }

        public IActionResult Privacy()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
