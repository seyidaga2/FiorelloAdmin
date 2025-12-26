using FiorelloMVC.Models;

namespace FiorelloMVC.ViewModels
{
    public class HomeVM
    {
        public IEnumerable<Slider> Sliders { get; set; }
        public SliderInfo SliderInfo { get; set; }

        public IEnumerable<BlogImages> BlogImages { get; set; }

        

    }
}
