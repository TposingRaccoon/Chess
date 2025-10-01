using Microsoft.AspNetCore.Mvc;

namespace Chess.Controllers
{
    public class Schedule : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
