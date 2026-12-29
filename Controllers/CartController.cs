using Microsoft.AspNetCore.Mvc;
using JewelryStore.Data;
using JewelryStore.Models;
using System.Text.Json;

namespace JewelryStore.Controllers
{
    public class CartController : Controller
    {
        private readonly AppDbContext _context;

        public CartController(AppDbContext context)
        {
            _context = context;
        }

        private List<CartItem> GetCartItems()
        {
            var cartJson = HttpContext.Session.GetString("Cart");
            if (string.IsNullOrEmpty(cartJson)) return new List<CartItem>();
            try
            {
                return JsonSerializer.Deserialize<List<CartItem>>(cartJson) ?? new List<CartItem>();
            }
            catch
            {
                return new List<CartItem>();
            }
        }

        private void SaveCartItems(List<CartItem> items)
        {
            var cartJson = JsonSerializer.Serialize(items);
            HttpContext.Session.SetString("Cart", cartJson);
        }

        public IActionResult Index()
        {
            var cartItems = GetCartItems();
            ViewBag.Total = cartItems.Sum(x => x.TotalPrice);
            return View(cartItems);
        }

        [HttpPost]
        public IActionResult AddToCart(int productId)
        {
            var product = _context.Products.FirstOrDefault(p => p.Id == productId && p.IsActive);
            if (product == null)
            {
                return Json(new
                {
                    success = false,
                    message = "Sản phẩm không tồn tại hoặc đã ngừng kinh doanh.",
                    cartCount = GetCartItems().Sum(x => x.Quantity)
                });
            }

            var cart = GetCartItems();

            // Lấy số lượng hiện có của sản phẩm này trong giỏ
            var existingItem = cart.FirstOrDefault(x => x.ProductId == productId);
            var currentQtyInCart = existingItem != null ? existingItem.Quantity : 0;

            // KIỂM TRA: Nếu vượt quá tồn kho
            if ((currentQtyInCart + 1) > product.StockQuantity)
            {
                return Json(new
                {
                    success = false,
                    message = "Không còn đủ sản phẩm trong kho! Chỉ còn " + product.StockQuantity + " sản phẩm.",
                    cartCount = cart.Sum(x => x.Quantity)
                });
            }

            // Thêm sản phẩm
            if (existingItem != null)
            {
                existingItem.Quantity++;
                existingItem.ProductName = product.Name;
                existingItem.ProductPrice = product.Price;
                existingItem.ProductImage = product.ImageUrl;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = productId,
                    ProductName = product.Name,
                    ProductPrice = product.Price,
                    ProductImage = product.ImageUrl,
                    Quantity = 1
                });
            }

            SaveCartItems(cart);

            return Json(new
            {
                success = true,
                message = "Đã thêm '" + product.Name + "' vào giỏ hàng!",
                cartCount = cart.Sum(x => x.Quantity)
            });
        }

        [HttpPost]
        public IActionResult Remove(int productId)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(x => x.ProductId == productId);
            if (item != null)
            {
                cart.Remove(item);
                SaveCartItems(cart);
            }
            return RedirectToAction("Index");
        }

        [HttpPost]
        public IActionResult UpdateQuantity(int productId, int quantity)
        {
            var cart = GetCartItems();
            var item = cart.FirstOrDefault(x => x.ProductId == productId);
            var product = _context.Products.FirstOrDefault(p => p.Id == productId && p.IsActive);
            if (item == null)
            {
                return RedirectToAction("Index");
            }

            if (quantity <= 0)
            {
                cart.Remove(item);
                SaveCartItems(cart);
                return RedirectToAction("Index");
            }

            if (product == null)
            {
                TempData["CartError"] = "Sản phẩm không tồn tại hoặc đã ngừng kinh doanh.";
                return RedirectToAction("Index");
            }

            if (quantity > product.StockQuantity)
            {
                TempData["CartError"] = "Không thể cập nhật. Chỉ còn " + product.StockQuantity + " sản phẩm trong kho.";
                return RedirectToAction("Index");
            }

            if (quantity <= product.StockQuantity)
            {
                item.Quantity = quantity;
                SaveCartItems(cart);
            }
            return RedirectToAction("Index");
        }
    }
}