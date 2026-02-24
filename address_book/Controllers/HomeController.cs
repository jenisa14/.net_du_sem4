//using System.Data.SqlClient;
//using System.Data;
//using System.Diagnostics;
//using address_book.Models;
//using Microsoft.AspNetCore.Mvc;
//using Microsoft.Extensions.Configuration;

//namespace address_book.Controllers
//{
//    public class HomeController : Controller
//    {
//        private readonly ILogger<HomeController> _logger;
//        private object configuration;

//        public HomeController(ILogger<HomeController> logger)
//        {
//            _logger = logger;
//            //_configuration = configuration;


//        }

//        public IActionResult Index()
//        {
//            return View();
//            //return RedirectToAction("Dashboard", "Dashboard");

//        }

//        public IActionResult Privacy()
//        {
//            return View();
//        }

//        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
//        public IActionResult Error()
//        {
//            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
//        }
//    }
//}
using Microsoft.AspNetCore.Mvc;

namespace address_book.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return RedirectToAction("Dashboard", "Dashboard");
        }

        public IActionResult Privacy()
        {
            return View();
        }
    }
}