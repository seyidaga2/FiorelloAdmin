using FiorelloMVC.Models;
using Microsoft.EntityFrameworkCore;
namespace FiorelloMVC.Data
{
    public class AppDbContext:DbContext
    {
        public DbSet<Slider> Sliders { get; set; }
        public DbSet<SliderInfo> SliderInfos { get; set; }

        public DbSet<Blog> Blogs { get; set; }
        public DbSet<BlogImages> BlogImages { get; set; }

        public DbSet<Expert> Experts { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        public AppDbContext(DbContextOptions<AppDbContext> options) :base(options)
        {
        }
    }
}
