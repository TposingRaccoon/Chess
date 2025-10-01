using Microsoft.AspNetCore.Mvc;

namespace Chess.Controllers
{
    public class Tournament : Controller
    {
        public IActionResult Index()
        {
            return View();
        }
    }
}
