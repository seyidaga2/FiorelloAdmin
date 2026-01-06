using FiorelloMVC.Data;
using FiorelloMVC.Models;
using FiorelloMVC.Services.Interfaces;
using FiorelloMVC.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FiorelloMVC.Services
{
    public class CategoryService : ICategoryService
    {
        private readonly AppDbContext _context;

        public CategoryService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<CategoryVM>> GetAllAsync()
        {
            var categories = await _context.Categories.ToListAsync();
            return categories.Select(c => new CategoryVM { Id = c.Id, Name = c.Name });
        }

        public async Task<CategoryVM> GetByIdAsync(int id)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category == null) return null;
            
            return new CategoryVM { Id = category.Id, Name = category.Name };
        }

        public async Task UpdateAsync(int id, string name)
        {
            var category = await _context.Categories.FirstOrDefaultAsync(c => c.Id == id);
            if (category == null) return;

            category.Name = name;
            _context.Categories.Update(category);
            await _context.SaveChangesAsync();
        }

        public async Task<bool> ExistsAsync(string name, int? excludeId = null)
        {
            return await _context.Categories.AnyAsync(c =>
                c.Name.ToLower() == name.ToLower() &&
                (!excludeId.HasValue || c.Id != excludeId)
            );
        }

    }
}
