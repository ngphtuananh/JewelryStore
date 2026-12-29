using JewelryStore.Data;
using JewelryStore.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace JewelryStore.Controllers
{
    public class AdminController : Controller
    {
        private readonly AppDbContext _context;

        public AdminController(AppDbContext context)
        {
            _context = context;
        }

        private bool IsAdmin()
        {
            return HttpContext.Session.GetString("UserRole") == "Admin";
        }

        public IActionResult Index()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var products = _context.Products.ToList();
            return View(products);
        }

        public IActionResult AddProduct()
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                // Lấy categories bằng cách khác
                var categories = _context.Set<Category>().FromSqlRaw("SELECT * FROM Categories").ToList();

                if (categories == null || categories.Count == 0)
                {
                    TempData["Error"] = "Chưa có danh mục! Vui lòng thêm danh mục trong SQL trước.";
                    return RedirectToAction("Index", "Product");
                }

                ViewBag.categories = new SelectList(categories, "Id", "Name");
            }
            catch
            {
                TempData["Error"] = "Lỗi kết nối database! Kiểm tra connection string.";
                return RedirectToAction("Index", "Product");
            }

            return View();
        }

        [HttpPost]
        public IActionResult AddProduct(Product model)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            try
            {
                model.ImageUrl = string.IsNullOrEmpty(model.ImageUrl) ? "https://images.unsplash.com/photo-1515562141207-7a88fb7ce338?w=500" : model.ImageUrl;
                model.ImageUrlList = "";
                model.CreatedDate = DateTime.Now;
                model.IsActive = true;

                _context.Products.Add(model);
                _context.SaveChanges();

                TempData["Success"] = "Thêm sản phẩm thành công!";
            }
            catch (Exception ex)
            {
                TempData["Error"] = "Lỗi: " + ex.Message;
            }

            return RedirectToAction("Index", "Product");
        }

        public IActionResult EditProduct(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var product = _context.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }

            var categories = _context.Set<Category>().FromSqlRaw("SELECT * FROM Categories").ToList();
            ViewBag.categories = new SelectList(categories, "Id", "Name");
            return View(product);
        }

        [HttpPost]
        public IActionResult EditProduct(Product model)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var product = _context.Products.Find(model.Id);
            if (product == null)
            {
                return NotFound();
            }

            product.Name = model.Name;
            product.Price = model.Price;
            product.Description = model.Description ?? "";
            product.ImageUrl = model.ImageUrl ?? "";
            product.CategoryId = model.CategoryId;
            product.StockQuantity = model.StockQuantity;

            _context.SaveChanges();
            TempData["Success"] = "Cập nhật sản phẩm thành công!";
            return RedirectToAction("Index", "Product");
        }

        [HttpPost]
        public IActionResult DeleteProduct(int id)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            var product = _context.Products.Find(id);
            if (product != null)
            {
                _context.Products.Remove(product);
                _context.SaveChanges();
                TempData["Success"] = "Xóa sản phẩm thành công!";
            }

            return RedirectToAction("Index", "Product");
        }
    }
}