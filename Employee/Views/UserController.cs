using Microsoft.AspNetCore.Mvc;

namespace Employee.Views
{
    public class UserController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
