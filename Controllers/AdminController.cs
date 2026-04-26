using Microsoft.AspNetCore.Mvc;

namespace Coaching_Management_System.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
