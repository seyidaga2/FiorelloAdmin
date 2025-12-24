using FiorelloMVC.Data;
using FiorelloMVC.Models;
using FiorelloMVC.Services.Interfaces;
using Microsoft.EntityFrameworkCore;

namespace FiorelloMVC.Services
{
    public class BlogImagesService : IBlogImagesService
    {
        private readonly AppDbContext _context;
        public BlogImagesService(AppDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<BlogImages>> GetAllAsync()
        {
            return await _context.BlogImages.ToListAsync();
        }
    }
}
