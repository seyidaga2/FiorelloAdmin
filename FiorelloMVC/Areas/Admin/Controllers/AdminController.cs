using FiorelloMVC.Areas.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;
using FiorelloMVC.ViewModels;

namespace FiorelloMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminController : Controller
    {
        private readonly IDashboardService _dashboardService;
        private readonly FiorelloMVC.Services.Interfaces.ICategoryService _categoryService;

        public AdminController(IDashboardService dashboardService, FiorelloMVC.Services.Interfaces.ICategoryService categoryService)
        {
            _dashboardService = dashboardService;
            _categoryService = categoryService;
        }

        public async Task<IActionResult> Product()
        {
            var dashboard = await _dashboardService.GetAllAsync();
            return View(dashboard);
        }

        public async Task<IActionResult> Category()
        {
            var categories = await _categoryService.GetAllAsync();
            return View(categories);
        }

        [HttpGet]
        public async Task<IActionResult> EditCategory(int id)
        {
            var category = await _categoryService.GetByIdAsync(id);
            if (category == null) return NotFound();
            return View(category);
        }

        [HttpPost]
        public async Task<IActionResult> UpdateCategory(CategoryVM model)
        {
            if (!ModelState.IsValid)
                return View("EditCategory", model);

            var exists = await _categoryService.ExistsAsync(model.Name, model.Id);

            if (exists)
            {
                ModelState.AddModelError("Name", "This category name already exists.");
                return View("EditCategory", model);
            }

            await _categoryService.UpdateAsync(model.Id, model.Name);
            return RedirectToAction(nameof(Category));
        }


        public async Task<IActionResult> Blogs()
        {
            var dashboard = await _dashboardService.GetAllAsync();
            return View(dashboard);
        }

        public async Task<IActionResult> Experts()
        {
            var dashboard = await _dashboardService.GetAllAsync();
            return View(dashboard);
        }

        public async Task<IActionResult> Sliders()
        {
            var dashboard = await _dashboardService.GetAllAsync();
            return View(dashboard);
        }
    }
}
