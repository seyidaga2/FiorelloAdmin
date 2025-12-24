using FiorelloMVC.Services.Interfaces;
using FiorelloMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;

namespace FiorelloMVC.Controllers
{
    public class BlogController : Controller
    {
        private readonly IBlogService _blogService;

        public BlogController(IBlogService blogService)
        {
            _blogService = blogService;
        }

        public async Task<IActionResult> Index()
        {
            var blogs = await _blogService.GetAllAsync();

            BlogVM model = new BlogVM()
            {
                Blogs = blogs
            };

            return View(model);
        }

        public async Task<IActionResult> Details(int id)
        {
            var blog = await _blogService.GetByIdAsync(id);
            if (blog == null) return NotFound();

            return View(blog);
        }
    }

}
