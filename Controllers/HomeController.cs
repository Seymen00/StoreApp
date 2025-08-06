namespace StoreApp.Controllers
{
    using Microsoft.AspNetCore.Mvc;

    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Title"] = "Home Page";
            return View("Index");
        }

        // public IActionResult About()
        // {
        //     return View();
        // }
    }
}