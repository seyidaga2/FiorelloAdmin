using FiorelloMVC.Models;

namespace FiorelloMVC.Areas.ViewModels
{
    public class DashboardVM
    {
        public List<Product> Products { get; set; }
        public List<Category> Categories { get; set; }
        public List<Blog> Blogs { get; set; }
        public List<SliderInfo> Sliders { get; set; }
        public List<Expert> Experts { get; set; }
    }
}
