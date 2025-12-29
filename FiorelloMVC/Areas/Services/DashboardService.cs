using FiorelloMVC.Areas.Services.Interfaces;
using FiorelloMVC.Areas.ViewModels;
using FiorelloMVC.Data;
using Microsoft.EntityFrameworkCore;

namespace FiorelloMVC.Areas.Services
{
    public class DashboardService:IDashboardService
    {
        private readonly AppDbContext _context;

        public DashboardService(AppDbContext context)
        {
            _context= context;
        }

        public async Task<DashboardVM> GetAllAsync()
        {
            var dashboardVM = new DashboardVM
            {
                Products = await _context.Products.ToListAsync(),
                Categories = await _context.Categories.ToListAsync(),
                Sliders = await _context.SliderInfos.ToListAsync(),
                Blogs = await _context.Blogs.Include(b => b.Images).ToListAsync(),
                Experts = await _context.Experts.ToListAsync()
            };

            return dashboardVM;
        }

        public async Task<DashboardVM> GetByIdAsync(int id)
        {
            throw new NotImplementedException();
        }
    }
}
