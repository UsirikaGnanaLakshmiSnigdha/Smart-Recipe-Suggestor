using Microsoft.AspNetCore.Mvc;

namespace SmartRecipeSuggestor.Controllers
{
    public class AdminController : Controller
    {
        public IActionResult Dashboard()
        {
            return View();
        }
    }
}