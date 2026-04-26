using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using WebApplication2.DAL;
using WebApplication2.Models;
using WebApplication2.Models.ViewModels;

namespace WebApplication2.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
    
            List<Slider> sliders = new List<Slider>
            {
                new Slider { Id = 1, Title = "Xüsusi İçkilər", Description = "Keyfiyyətin tək ünvanı", ImageUrl = "bg_1.jpg" },
                new Slider { Id = 2, Title = "Yeni Dadlar", Description = "Bizimlə kəşf edin", ImageUrl = "bg_2.jpg" }
            };

          
            List<Product> products = new List<Product>
            {
                new Product { Id = 1, Name = "Vodka", Price = 49.0, ImageUrl = "prod-1.jpg" },
                new Product { Id = 2, Name = "Whiskey", Price = 85.0, ImageUrl = "prod-2.jpg" },
                new Product { Id = 3, Name = "Red Wine", Price = 30.0, ImageUrl = "prod-3.jpg" }
            };

     
            HomeVM homeVM = new HomeVM
            {
                Sliders = sliders,
                Products = products
            };

            return View(homeVM);
        }
    }
}