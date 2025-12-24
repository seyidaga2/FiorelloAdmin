using FiorelloMVC.Models;

namespace FiorelloMVC.Services.Interfaces
{
    public interface IBlogService
    {
        Task<IEnumerable<Blog>> GetAllAsync();
        Task<Blog?> GetByIdAsync(int id);
    }
}
