using Microsoft.AspNetCore.Mvc;
using JewelryStore.Models;
using System.Text.Json;

namespace JewelryStore.Controllers
{
    public class CartController : Controller
    {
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
        public IActionResult AddToCart(int productId, string name, decimal price, string image, int stockQty)
        {
            var cart = GetCartItems();

            // Lấy số lượng hiện có của sản phẩm này trong giỏ
            var existingItem = cart.FirstOrDefault(x => x.ProductId == productId);
            var currentQtyInCart = existingItem != null ? existingItem.Quantity : 0;

            // KIỂM TRA: Nếu vượt quá tồn kho
            if ((currentQtyInCart + 1) > stockQty)
            {
                return Json(new
                {
                    success = false,
                    message = "Không còn đủ sản phẩm trong kho! Chỉ còn " + stockQty + " sản phẩm.",
                    cartCount = cart.Sum(x => x.Quantity)
                });
            }

            // Thêm sản phẩm
            if (existingItem != null)
            {
                existingItem.Quantity++;
            }
            else
            {
                cart.Add(new CartItem
                {
                    ProductId = productId,
                    ProductName = name,
                    ProductPrice = price,
                    ProductImage = image,
                    Quantity = 1
                });
            }

            SaveCartItems(cart);

            return Json(new
            {
                success = true,
                message = "Đã thêm '" + name + "' vào giỏ hàng!",
                cartCount = cart.Sum(x => x.Quantity)
            });
        }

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
            if (item != null && quantity > 0)
            {
                item.Quantity = quantity;
                SaveCartItems(cart);
            }
            return RedirectToAction("Index");
        }
    }
}