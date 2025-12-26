using FiorelloMVC.Models;

namespace FiorelloMVC.ViewModels
{
    public class ProductVM
    {
        public int Id { get; set; }
        public string Title { get; set; }
        public decimal Price { get; set; }
        public int CategoryId { get; set; }
        public Category Category { get; set; }
        public string Images { get; set; }
    }
}
