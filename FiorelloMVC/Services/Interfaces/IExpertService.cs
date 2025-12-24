using FiorelloMVC.Models;

namespace FiorelloMVC.Services.Interfaces
{
    public interface IExpertService
    {
        Task<IEnumerable<Expert>> GetAllAsync();
    }
}
