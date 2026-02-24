using Microsoft.AspNetCore.Mvc;

namespace lab_7.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult Index()
        {
            return View("Productlist");
        }

        public IActionResult Product_form()
        {
            return View();
        }
        public IActionResult Save(IFormCollection fc)
        {
            ViewBag.ID = fc["productId"];
            ViewBag.Name = fc["productName"];
            ViewBag.Price = fc["price"];
            return View("Productlist");
        }
    }
}
