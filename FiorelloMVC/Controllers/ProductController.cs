using FiorelloMVC.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FiorelloMVC.Controllers
{
    public class ProductController : Controller
    {
        private readonly IProductService _productService;

        public ProductController(IProductService productService)
        {
            _productService = productService;
        }

        public async Task<IActionResult> Details(int id)
        {
            var vm = await _productService.GetByIdAsync(id);
            if (vm == null) return NotFound();
            return View(vm);
        }
    }
}