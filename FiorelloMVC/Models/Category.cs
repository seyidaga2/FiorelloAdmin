using Microsoft.EntityFrameworkCore;

namespace FiorelloMVC.Models
{
    [Index(nameof(Name), IsUnique = true)]

    public class Category:BaseEntity
    {
        public string Name { get; set; }
    }
}
