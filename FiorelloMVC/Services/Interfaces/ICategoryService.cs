using FiorelloMVC.Models;
using FiorelloMVC.ViewModels;

namespace FiorelloMVC.Services.Interfaces
{
    public interface ICategoryService
    {
        Task<IEnumerable<CategoryVM>> GetAllAsync();
    }
}
