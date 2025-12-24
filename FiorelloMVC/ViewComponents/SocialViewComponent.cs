using Microsoft.AspNetCore.Mvc;

namespace FiorelloMVC.ViewComponents
{
    public class SocialViewComponent:ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("Default");
        }
    }
}
