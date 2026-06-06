using JewelryStore.Models;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Reflection.Emit;

namespace JewelryStore.Data
{
    public class AppDbContext : DbContext
    {
        public AppDbContext(DbContextOptions<AppDbContext> options) : base(options)
        {
        }

        public DbSet<User> Users { get; set; }
        public DbSet<Product> Products { get; set; }
        public DbSet<Category> Categories { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<User>().HasData(
                new User
                {
                    Id = 1,
                    Username = "admin",
                    Password = "202cb962ac59075b964b07152d234b70",
                    Email = "admin@luxury.com",
                    FullName = "Quản trị viên",
                    Role = "Admin",
                    CreatedDate = new DateTime(2024, 1, 1),
                    IsActive = true
                }
            );

            modelBuilder.Entity<Category>().HasData(
                new Category { Id = 1, Name = "Nhẫn", Description = "Nhẫn kim cương, vàng, bạc" },
                new Category { Id = 2, Name = "Vòng tay", Description = "Vòng tay, lắc tay" },
                new Category { Id = 3, Name = "Dây chuyền", Description = "Dây chuyền, ngọc trai" },
                new Category { Id = 4, Name = "Bông tai", Description = "Bông tai, hoa tai" }
            );

            modelBuilder.Entity<Product>().HasData(
                new Product { Id = 1, Name = "Nhẫn Kim Cương Rose Love", CategoryId = 1, Price = 15000000, Description = "Nhẫn kim cương 18K cao cấp", ImageUrl = "https://images.unsplash.com/photo-1605100804763-247f67b3557e?w=500", StockQuantity = 10, IsActive = true },
                new Product { Id = 2, Name = "Vòng Tay Vàng 18K", CategoryId = 2, Price = 8500000, Description = "Vòng tay vàng 18K", ImageUrl = "https://images.unsplash.com/photo-1611591437281-460bfbe1220a?w=500", StockQuantity = 15, IsActive = true },
                new Product { Id = 3, Name = "Dây Chuyền Ngọc Trai Akoya", CategoryId = 3, Price = 12000000, Description = "Ngọc trai Akoya", ImageUrl = "https://images.unsplash.com/photo-1599643478518-a784e5dc4c8f?w=500", StockQuantity = 5, IsActive = true },
                new Product { Id = 4, Name = "Bông Tai Kim Cương Drop", CategoryId = 4, Price = 9500000, Description = "Bông tai kim cương", ImageUrl = "https://images.unsplash.com/photo-1535632066927-ab7c9ab60908?w=500", StockQuantity = 8, IsActive = true },
                new Product { Id = 5, Name = "Lắc Tay Bạc Thái", CategoryId = 2, Price = 1500000, Description = "Lắc tay bạc Thái", ImageUrl = "https://images.unsplash.com/photo-1570308327226-00c5ec4a3d44?w=500", StockQuantity = 20, IsActive = true },
                new Product { Id = 6, Name = "Nhẫn Vàng 24K Cá Chép", CategoryId = 1, Price = 5500000, Description = "Nhẫn vàng 24K", ImageUrl = "https://images.unsplash.com/photo-1603974372039-adc49044b6bd?w=500", StockQuantity = 12, IsActive = true }
            );
        }
    }
}