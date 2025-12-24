namespace FiorelloMVC.Models
{
    public class BlogImages:BaseEntity
    {
        public string Image { get; set; }

        public int BlogId { get; set; }
        public bool IsMain { get; set; }
        public Blog Blog { get; set; }

    }
}
