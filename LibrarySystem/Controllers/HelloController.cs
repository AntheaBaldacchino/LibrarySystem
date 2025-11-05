using Microsoft.AspNetCore.Mvc;

namespace LibrarySystem.Controllers
{
    public class HelloController : Controller
    {
        public IActionResult Index()
        {
            ViewBag.Message = "A message from viewbag withing IActionResult";

            return View();
        }

        public IActionResult Contact()
        {

            return View();

        }
        [HttpPost]
        public IActionResult Contact(string name)
        {
            ViewBag.FormSubmit = $"Form was {name} Submitted";

            return View();

        }
    }
}
