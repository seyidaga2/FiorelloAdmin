using FiorelloMVC.Areas.Services.Interfaces;
using Microsoft.AspNetCore.Mvc;

namespace FiorelloMVC.Areas.Admin.Controllers
{
    [Area("Admin")]
    public class AdminController : Controller
    {
        private readonly IDashboardService _dashboardService;

        public AdminController(IDashboardService dashboardService)
        {
            _dashboardService = dashboardService;
        }

        public async Task<IActionResult> Product()
        {
            var dashboard = await _dashboardService.GetAllAsync();
            return View(dashboard);
        }

        public async Task<IActionResult> Category()
        {
            var dashboard = await _dashboardService.GetAllAsync();
            return View(dashboard);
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
