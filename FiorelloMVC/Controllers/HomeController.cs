using System.Diagnostics;
using FiorelloMVC.Data;
using FiorelloMVC.Models;
using FiorelloMVC.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using FiorelloMVC.Services.Interfaces;

namespace FiorelloMVC.Controllers
{
    public class HomeController : Controller
    {
        private readonly ILogger<HomeController> _logger;

        private readonly ISliderInfoService _sliderInfoService;
        private readonly IBlogImagesService _blogImagesService;
        private readonly ISliderService _sliderService;

        public HomeController(
            ILogger<HomeController> logger,
            ISliderInfoService sliderInfoService,
            IBlogImagesService blogImagesService,
            ISliderService sliderService)
        {
            _logger = logger;
            _sliderInfoService = sliderInfoService;
            _blogImagesService = blogImagesService;
            _sliderService = sliderService;
        }

        public async Task<IActionResult> Index()
        {
            var sliderInfo = await _sliderInfoService.GetAllAsync();

            var blogImages = await _blogImagesService.GetAllAsync();

            var sliders = await _sliderService.GetAllAsync();

            HomeVM model = new HomeVM()
            {
                SliderInfo = sliderInfo.FirstOrDefault(),
                BlogImages = blogImages,
                Sliders = sliders
            };

            return View(model);
        }


        public IActionResult Shop()
        {
            return View();
        }

        [ResponseCache(Duration = 0, Location = ResponseCacheLocation.None, NoStore = true)]
        public IActionResult Error()
        {
            return View(new ErrorViewModel { RequestId = Activity.Current?.Id ?? HttpContext.TraceIdentifier });
        }
    }
}
