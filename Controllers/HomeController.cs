using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JewelryStore.Data;
using JewelryStore.Models;

namespace JewelryStore.Controllers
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
            // Lấy 1 sản phẩm đại diện cho mỗi danh mục
            var featuredProducts = new List<Product>();

            var categories = _context.Categories.ToList();

            foreach (var category in categories)
            {
                // Lấy sản phẩm đầu tiên của mỗi danh mục
                var product = _context.Products
                    .Where(p => p.CategoryId == category.Id && p.IsActive)
                    .OrderBy(p => p.Id) // Lấy sản phẩm đầu tiên theo ID
                    .FirstOrDefault();

                if (product != null)
                {
                    featuredProducts.Add(product);
                }
            }

            ViewBag.FeaturedProducts = featuredProducts;
            return View();
        }

        public IActionResult About() => View();
        public IActionResult Contact() => View();
    }
}