using Microsoft.AspNetCore.Mvc;

namespace ToursAndTravels.Controllers
{
    public class ToursController : Controller
    {
        public IActionResult Domestic()
        {
            return View();
        }
        public IActionResult International()
        {
            return View();
        }
    }
}
