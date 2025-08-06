using Entities.RequestParameters;
using Microsoft.AspNetCore.Mvc;
using Services.Contracts;
using StoreApp.Models;

namespace StoreApp.Controllers
{
    public class ProductController : Controller
    {
        private readonly IServiceManager _manager;

        public ProductController(IServiceManager manager)
        {
            _manager = manager;
        }

        public IActionResult Index(ProductRequestParameters productRequest)
        {
             ViewData["Title"] = "Products";
            var products = _manager.ProductService.GetAllProductsWithDetails(productRequest);
            var pagination = new Pagination()
            {
                CurrentPage = productRequest.PageNumber,
                ItemsPerPage = productRequest.PageSize,
                TotalItems = _manager.ProductService.GetAllProducts(false).Count()
            };
            return View(new ProductListViewModel()
            {
                Products = products,
                Pagination = pagination
            });
        }
        public IActionResult Get([FromRoute(Name = "id")] int id)
        {
            var product = _manager.ProductService.GetProductById(id, false);
            ViewData["Title"] = product?.ProductName;
            return View(product);
        }
    }
}