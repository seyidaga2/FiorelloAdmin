using FiorelloMVC.Data;
using FiorelloMVC.Models;
using FiorelloMVC.Services.Interfaces;
using FiorelloMVC.ViewModels;
using Microsoft.EntityFrameworkCore;

namespace FiorelloMVC.Services
{
    public class ProductService:IProductService
    {
        private readonly AppDbContext _context;

        public ProductService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ProductVM>> GetAllAsync()
        {
            var products = await _context.Products
                .Include(p => p.ProductImages)
                .ToListAsync();
            return products.Select(p => new ProductVM { Id = p.Id, Title = p.Title, Price = p.Price, CategoryId = p.CategoryId, Category = p.Category, Images =  p.ProductImages.FirstOrDefault(p=>p.IsMain).ImageUrl});
        }

        public async Task<ProductDetailVM?> GetByIdAsync(int id)
        {
            var product = await _context.Products
                .Include(p => p.ProductImages)
                .FirstOrDefaultAsync(p => p.Id == id);

            if (product == null) return null;

            return new ProductDetailVM
            {
                Id = product.Id,
                Title = product.Title,
                Description = product.Description,
                Price = product.Price,
                Images = product.ProductImages.Select(pi => pi.ImageUrl).ToList()
            };
        }
    }

}
