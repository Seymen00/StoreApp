using Microsoft.AspNetCore.Mvc;
using Repositories.Contracts;

namespace StoreApp
{
    public class CategoryController : Controller
    {
        private IRepoManager _manager;

        public CategoryController(IRepoManager manager)
        {
            _manager = manager;
        }

        public IActionResult Index()
        {
            var categories = _manager.CategoryRepo.FindAll(false);
            ViewData["Title"] = "Categories";
            return View(categories);
        }
    }
}