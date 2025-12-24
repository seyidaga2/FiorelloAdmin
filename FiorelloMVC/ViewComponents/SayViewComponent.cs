using Microsoft.AspNetCore.Mvc;

namespace FiorelloMVC.ViewComponents
{
    public class SayViewComponent: ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            return View("Default");
        }
    }
}
