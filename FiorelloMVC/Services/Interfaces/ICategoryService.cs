using FiorelloMVC.Models;
using FiorelloMVC.ViewModels;

namespace FiorelloMVC.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryVM>> GetAllAsync();
        Task<CategoryVM> GetByIdAsync(int id);
        Task UpdateAsync(int id, string name);
        Task<bool> ExistsAsync(string name, int? excludeId = null);

    }
}
