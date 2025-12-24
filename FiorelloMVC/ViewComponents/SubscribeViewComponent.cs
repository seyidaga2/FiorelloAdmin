using Microsoft.AspNetCore.Mvc;

namespace FiorelloMVC.ViewComponents
{
    public class SubscribeViewComponent:ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("Default");
        }
    }
}
