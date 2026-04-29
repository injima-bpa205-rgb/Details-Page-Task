using LiquorShop.DAL.Contexts;
using LiquorShop.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.Tokens;

namespace LiquorShop.Controllers
{
    public class HomeController : Controller
    {
        private readonly AppDbContext _context;

        public HomeController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index()
        {
            Product product = new Product
            {
                Brand = "Brand A",
                Name = "Product A",
                Image = "product-a.jpg",
                Price = 10.99m
            };


            return View(product);
        }

        public IActionResult Details(int id)
        {
            Contexts.Product product = _context.Products.FirstOrDefault(p => p.Id == id);
            return View();
        }

    }
}

