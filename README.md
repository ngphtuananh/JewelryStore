# JewelryStore

Ứng dụng cửa hàng trang sức ASP.NET Core MVC, target .NET 10.

## Chức năng

- Xem danh sách và chi tiết sản phẩm theo danh mục.
- Thêm sản phẩm vào giỏ, cập nhật số lượng và xóa khỏi giỏ.
- Đăng ký, đăng nhập, đăng xuất và phân quyền Admin/Customer.
- Admin thêm, sửa, xóa sản phẩm và quản lý tồn kho.
- CSRF protection, password hashing, giới hạn đăng nhập sai và HTTPS secure cookies.

## Ảnh chụp màn hình

![Trang chủ](docs/screenshots/home.png)

![Danh sách sản phẩm](docs/screenshots/products.png)

![Giỏ hàng](docs/screenshots/cart.png)

![Quản trị sản phẩm](docs/screenshots/admin.png)

## Yêu cầu

- .NET 10 SDK
- SQL Server hoặc SQL Server LocalDB
- Visual Studio 2022/2026 hoặc VS Code

## Cấu hình database

`appsettings.json` dùng tên instance SQL Express phổ biến `SQLEXPRESS`:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=localhost\\SQLEXPRESS;Database=JewelryStoreDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
  }
}
```

Nếu máy khác dùng default instance, đổi thành `Server=localhost`. Nếu dùng SQL Express instance khác, đổi thành `Server=localhost\\<tên-instance>`. Nếu dùng LocalDB, đổi thành `Server=(localdb)\\MSSQLLocalDB`.

Trên máy hiện tại dùng instance `SQLEXPRESS08`, nên override bằng user secrets:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost\\SQLEXPRESS08;Database=JewelryStoreDB;Trusted_Connection=True;MultipleActiveResultSets=true;TrustServerCertificate=True"
```

Không commit connection string có mật khẩu hoặc thông tin nhạy cảm. Với SQL Server có mật khẩu, nên lưu connection string bằng user secrets hoặc biến môi trường:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=localhost;Database=JewelryStoreDB;User Id=...;Password=...;TrustServerCertificate=True"
```

## Cấu hình mật khẩu admin

Ứng dụng sẽ báo lỗi khi khởi động nếu thiếu `AdminPassword`. Đặt mật khẩu mạnh bằng user secrets:

```powershell
dotnet user-secrets set "AdminPassword" "<mật khẩu của bạn>"
```

`AdminPassword` phải có ít nhất 12 ký tự, gồm chữ hoa, chữ thường, số và ký tự đặc biệt.

Có thể dùng biến môi trường thay cho user secrets:

```powershell
$env:AdminPassword = "<mật khẩu của bạn>"
```

Khi chạy production, đặt `AdminPassword` trong biến môi trường hoặc secret manager của hosting provider.

## Chạy ứng dụng

```powershell
git clone https://github.com/ngphtuananh/JewelryStore.git
cd JewelryStore

dotnet restore .\JewelryStoreNew.csproj
dotnet run --project .\JewelryStoreNew.csproj --launch-profile https
```

Lệnh trên dùng profile `https` trong `Properties/launchSettings.json`, mở `https://localhost:7105`. Nếu trình duyệt báo chứng chỉ development HTTPS không tin cậy, chạy:

```powershell
dotnet dev-certs https --trust
```

## Tài khoản admin

Khi ứng dụng khởi động, admin `admin` được tạo hoặc cập nhật bằng `AdminPassword`. Password được hash bằng `PasswordHasher<User>`.

## Bảo mật

- CSRF validation toàn cục
- PasswordHasher cho mật khẩu
- Giới hạn đăng nhập sai theo username và IP
- HTTPS redirect, HSTS và cookie Secure
- Admin password từ user secrets hoặc biến môi trường
- Add-to-cart chỉ nhận product ID và lấy dữ liệu sản phẩm từ database
