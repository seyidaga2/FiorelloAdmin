using FiorelloMVC.Models;
using FiorelloMVC.ViewModels;

namespace FiorelloMVC.Services.Interfaces
{
    public interface IProductService
    {        
        Task<IEnumerable<ProductVM>> GetAllAsync();
        Task<ProductDetailVM?> GetByIdAsync(int id);
    }
}
