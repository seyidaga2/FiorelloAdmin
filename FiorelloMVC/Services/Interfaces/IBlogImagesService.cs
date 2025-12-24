using FiorelloMVC.Models;

namespace FiorelloMVC.Services.Interfaces
{
    public interface IBlogImagesService
    {
        Task<IEnumerable<BlogImages>> GetAllAsync();
    }
}
