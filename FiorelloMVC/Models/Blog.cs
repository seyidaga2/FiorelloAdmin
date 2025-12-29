namespace FiorelloMVC.Models
{
    public class Blog:BaseEntity
    {
        public string Title { get; set; }
        public string Description { get; set; }
        public List<BlogImages> Images { get; set; }
    }
}
