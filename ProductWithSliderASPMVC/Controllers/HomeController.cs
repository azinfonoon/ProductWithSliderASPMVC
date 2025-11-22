using System.Diagnostics;
using Microsoft.AspNetCore.Mvc;
using ProductWithSliderASPMVC.Data;
using ProductWithSliderASPMVC.Models;
using ProductWithSliderASPMVC.Models.Dtos;
using ProductWithSliderASPMVC.Models.ViewModel;

namespace ProductWithSliderASPMVC.Controllers
{
    public class HomeController : Controller
    {
        public readonly ApplicationDbContext _context;

        public HomeController(ApplicationDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            var products=_context.Products.ToList();
            var sliders = products.Where(p => p.IsSlider ==true)
                .Select(p => new ProductSliderDto()
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    PhotoUrl = p.PhotoUrl,
                    Price = p.Price,
                    Rating=p.Rating,
                })
                .ToList();
            var featureProduct=products.Where(p =>p.IsFeature==true)
                .Select(p => new ProductFeatureDto()
                {
                    Id = p.Id,
                    Name = p.Name,
                    Description = p.Description,
                    PhotoUrl = p.PhotoUrl,
                    Price = p.Price,
                    Rating = p.Rating,
                })
                .ToList();


            ProductIndexViewModel viewModel = new ProductIndexViewModel()
            {
                Sliders = sliders,
                FeaturProduct = featureProduct
            };
            return View(viewModel);
        }

        public IActionResult Privacy()
        {
            return View();
        }

       
    }
}
