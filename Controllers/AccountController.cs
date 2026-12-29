using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Identity;
using JewelryStore.Data;
using JewelryStore.Models;
using System.Security.Cryptography;
using System.Text;

namespace JewelryStore.Controllers
{
    public class AccountController : Controller
    {
        private readonly AppDbContext _context;
        private readonly IPasswordHasher<User> _passwordHasher;

        public AccountController(AppDbContext context, IPasswordHasher<User> passwordHasher)
        {
            _context = context;
            _passwordHasher = passwordHasher;
        }

        public IActionResult Login() => View();
        public IActionResult Register() => View();

        [HttpPost]
        public IActionResult Login(string username, string password)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin";
                return View();
            }

            var user = _context.Users.FirstOrDefault(u => u.Username == username && u.IsActive);

            if (user != null && VerifyPassword(user, password))
            {
                if (IsLegacyMd5(user.Password))
                {
                    user.Password = _passwordHasher.HashPassword(user, password);
                    _context.SaveChanges();
                }

                HttpContext.Session.SetString("UserId", user.Id.ToString());
                HttpContext.Session.SetString("Username", username);
                HttpContext.Session.SetString("UserRole", string.IsNullOrEmpty(user.Role) ? "Customer" : user.Role);
                HttpContext.Session.SetString("FullName", string.IsNullOrEmpty(user.FullName) ? username : user.FullName);
                HttpContext.Session.SetString("IsLoggedIn", "true");
                return RedirectToAction("Index", "Home");
            }

            ViewBag.Error = "Tên đăng nhập hoặc mật khẩu không đúng";
            return View();
        }

        [HttpPost]
        public IActionResult Register(string username, string email, string password, string confirmPassword, string fullName, string phone)
        {
            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(email) || string.IsNullOrEmpty(password))
            {
                ViewBag.Error = "Vui lòng nhập đầy đủ thông tin";
                return View();
            }

            if (username.ToLower() == "admin")
            {
                ViewBag.Error = "Tên đăng nhập này không được phép sử dụng";
                return View();
            }

            if (password != confirmPassword)
            {
                ViewBag.Error = "Mật khẩu xác nhận không khớp";
                return View();
            }

            if (_context.Users.Any(u => u.Username == username))
            {
                ViewBag.Error = "Tên đăng nhập đã tồn tại";
                return View();
            }

            var newUser = new User
            {
                Username = username,
                Password = _passwordHasher.HashPassword(new User(), password),
                Email = email,
                FullName = string.IsNullOrEmpty(fullName) ? username : fullName,
                PhoneNumber = string.IsNullOrEmpty(phone) ? "" : phone,
                Role = "Customer",
                CreatedDate = DateTime.Now,
                IsActive = true
            };

            _context.Users.Add(newUser);
            _context.SaveChanges();

            TempData["Success"] = "Đăng ký thành công! Vui lòng đăng nhập.";
            return RedirectToAction("Login");
        }

        [HttpPost]
        public IActionResult Logout()
        {
            HttpContext.Session.Clear();
            return RedirectToAction("Index", "Home");
        }

        private bool VerifyPassword(User user, string password)
        {
            if (IsLegacyMd5(user.Password))
            {
                return string.Equals(user.Password, HashLegacyMd5(password), StringComparison.OrdinalIgnoreCase);
            }

            try
            {
                var result = _passwordHasher.VerifyHashedPassword(user, user.Password, password);
                return result != PasswordVerificationResult.Failed;
            }
            catch (FormatException)
            {
                return false;
            }
        }

        private static bool IsLegacyMd5(string password)
        {
            return password.Length == 32 && password.All(Uri.IsHexDigit);
        }

        private static string HashLegacyMd5(string password)
        {
            using var md5 = MD5.Create();
            var inputBytes = Encoding.UTF8.GetBytes(password);
            var hashBytes = md5.ComputeHash(inputBytes);
            var sb = new StringBuilder();
            for (int i = 0; i < hashBytes.Length; i++)
                sb.Append(hashBytes[i].ToString("x2"));
            return sb.ToString();
        }
    }
}