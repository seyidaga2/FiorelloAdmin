using FiorelloMVC.Models;

namespace FiorelloMVC.Services.Interfaces
{
    public interface ISliderInfoService
    {
        Task<IEnumerable<SliderInfo>> GetAllAsync();
    }
}
