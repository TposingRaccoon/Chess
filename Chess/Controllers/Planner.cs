using Microsoft.AspNetCore.Mvc;

namespace Chess.Controllers
{
    public class Planner : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
