using FiorelloMVC.Areas.ViewModels;

namespace FiorelloMVC.Areas.Services.Interfaces
{
    public interface IDashboardService
    {
        Task<DashboardVM> GetAllAsync();
        Task<DashboardVM> GetByIdAsync(int id);
    }
}
