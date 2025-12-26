using FiorelloMVC.Services.Interfaces;
using FiorelloMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FiorelloMVC.ViewComponents
{
    public class ProductViewComponent:ViewComponent
    {
        private readonly ICategoryService _categoryService;
        private readonly IProductService _productService;

        public ProductViewComponent(ICategoryService categoryService, IProductService productService)
        {
            
            _categoryService = categoryService;
            _productService = productService;
        }
        public async Task<IViewComponentResult> InvokeAsync()
        {
            var products = await _productService.GetAllAsync();
            var categories = await _categoryService.GetAllAsync();

            ProductVMVC model = new ProductVMVC()
            {
                Products = products,
                Categories = categories
            };

            return View(model);
        }

    }

    public class ProductVMVC
    {
        public IEnumerable<CategoryVM> Categories { get; set; }
        public IEnumerable<ProductVM> Products { get; set; }
    }
}
