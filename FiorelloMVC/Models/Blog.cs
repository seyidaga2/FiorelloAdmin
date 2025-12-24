namespace FiorelloMVC.Models
{
    public class Blog:BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public ICollection<BlogImages> Images { get; set; }
    }
}
