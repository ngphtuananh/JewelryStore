using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using JewelryStore.Data;
using JewelryStore.Models;

namespace JewelryStore.Controllers
{
    public class ProductController : Controller
    {
        private readonly AppDbContext _context;

        public ProductController(AppDbContext context)
        {
            _context = context;
        }

        public IActionResult Index(string category = "All")
        {
            var products = _context.Products
                .Where(p => p.IsActive)
                .Include(p => p.Category)
                .ToList();

            if (category != "All" && !string.IsNullOrEmpty(category))
            {
                products = products.Where(p => p.Category.Name == category).ToList();
            }

            ViewBag.CurrentCategory = category;
            return View(products);
        }

        public IActionResult Detail(int id)
        {
            var product = _context.Products
                .Include(p => p.Category)
                .FirstOrDefault(p => p.Id == id);

            if (product == null) return NotFound();

            return View(product);
        }
    }
}