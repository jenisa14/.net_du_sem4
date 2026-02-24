using Microsoft.AspNetCore.Mvc;

namespace lab__6.Controllers
{
    public class StudentController : Controller
    {
        public IActionResult Index()
        {
            return View("Employee");
        }

        public IActionResult Employee_form()
        {
            return View();
        }
    }
}
