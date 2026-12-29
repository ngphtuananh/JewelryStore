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
        private readonly ILogger<AdminController> _logger;

        public AdminController(AppDbContext context, ILogger<AdminController> logger)
        {
            _context = context;
            _logger = logger;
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
        public IActionResult AddProduct(ProductInput model)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrWhiteSpace(model.Name))
            {
                TempData["Error"] = "Tên sản phẩm không được để trống.";
                return RedirectToAction(nameof(AddProduct));
            }

            if (model.Price < 0)
            {
                TempData["Error"] = "Giá không được âm.";
                return RedirectToAction(nameof(AddProduct));
            }

            if (model.StockQuantity < 0)
            {
                TempData["Error"] = "Tồn kho không được âm.";
                return RedirectToAction(nameof(AddProduct));
            }

            if (!_context.Categories.Any(c => c.Id == model.CategoryId))
            {
                TempData["Error"] = "Danh mục không hợp lệ.";
                return RedirectToAction(nameof(AddProduct));
            }

            try
            {
                var product = new Product
                {
                    Name = model.Name.Trim(),
                    Price = model.Price,
                    Description = model.Description ?? "",
                    ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl)
                        ? "https://images.unsplash.com/photo-1515562141207-7a88fb7ce338?w=500"
                        : model.ImageUrl.Trim(),
                    ImageUrlList = "",
                    CategoryId = model.CategoryId,
                    StockQuantity = model.StockQuantity,
                    CreatedDate = DateTime.Now,
                    IsActive = true
                };

                _context.Products.Add(product);
                _context.SaveChanges();

                TempData["Success"] = "Thêm sản phẩm thành công!";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Không thể thêm sản phẩm.");
                TempData["Error"] = "Không thể thêm sản phẩm. Vui lòng thử lại.";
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
        public IActionResult EditProduct(int id, ProductInput model)
        {
            if (!IsAdmin())
            {
                return RedirectToAction("Login", "Account");
            }

            if (string.IsNullOrWhiteSpace(model.Name))
            {
                TempData["Error"] = "Tên sản phẩm không được để trống.";
                return RedirectToAction(nameof(EditProduct), new { id });
            }

            if (model.Price < 0)
            {
                TempData["Error"] = "Giá không được âm.";
                return RedirectToAction(nameof(EditProduct), new { id });
            }

            if (model.StockQuantity < 0)
            {
                TempData["Error"] = "Tồn kho không được âm.";
                return RedirectToAction(nameof(EditProduct), new { id });
            }

            if (!_context.Categories.Any(c => c.Id == model.CategoryId))
            {
                TempData["Error"] = "Danh mục không hợp lệ.";
                return RedirectToAction(nameof(EditProduct), new { id });
            }

            var product = _context.Products.Find(id);
            if (product == null)
            {
                return NotFound();
            }

            product.Name = model.Name.Trim();
            product.Price = model.Price;
            product.Description = model.Description ?? "";
            product.ImageUrl = string.IsNullOrWhiteSpace(model.ImageUrl)
                ? "https://images.unsplash.com/photo-1515562141207-7a88fb7ce338?w=500"
                : model.ImageUrl.Trim();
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