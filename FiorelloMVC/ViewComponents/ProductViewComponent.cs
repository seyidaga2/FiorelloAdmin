using Microsoft.AspNetCore.Mvc;

namespace FiorelloMVC.ViewComponents
{
    public class ProductViewComponent:ViewComponent
    {
        public async Task<IViewComponentResult> InvokeAsync()
        {
            
            return View("Default");
        }
    }
}
