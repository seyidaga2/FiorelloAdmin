using Microsoft.AspNetCore.Mvc;

namespace FiorelloMVC.ViewComponents
{
    public class AboutViewComponent : ViewComponent
    {

        
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("Default");
        }
    }
}
