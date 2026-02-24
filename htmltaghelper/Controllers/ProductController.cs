using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace htmltaghelper.Controllers
{
    public class ProductController : Controller
    {
        public IActionResult ProductForm()
        {
            ViewBag.ProductCompanies = new List<SelectListItem>
                {
                    new SelectListItem { Value = "Apple", Text = "Apple" },
                    new SelectListItem { Value = "Samsung", Text = "Samsung" },
                    new SelectListItem { Value = "Sony", Text = "Sony" }
                };
            return View();
        }
    }
}
