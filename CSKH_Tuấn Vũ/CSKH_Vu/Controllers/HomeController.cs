using Microsoft.AspNetCore.Mvc;

namespace CSKH_Vu.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
