# Vương Anh Cinema

**Thông tin sinh viên:** 31241025843 - Vương Thị Anh  
**Mục đích:** Dự án học tập/đồ án môn ASP.NET Core MVC.

## 1. Mục tiêu website

Vương Anh Cinema là website giới thiệu và quản lý phim, hỗ trợ người dùng chọn phim, thêm phim vào giỏ hàng và gửi thông tin đặt vé/thanh toán. Dự án được xây dựng để thực hành ASP.NET Core MVC, Entity Framework Core, quản lý dữ liệu và xác thực tài khoản.

## 2. Công nghệ sử dụng

- **.NET 10** (`net10.0`) và **ASP.NET Core MVC** với Razor Views; Identity UI được cung cấp qua Razor Pages.
- **Entity Framework Core 10** và các migration để ánh xạ, cập nhật cấu trúc dữ liệu.
- **Microsoft SQL Server** qua `Microsoft.EntityFrameworkCore.SqlServer`. Cấu hình hiện tại dùng SQL Server từ xa (Somee); ứng dụng không cấu hình SQLite. Tệp `app.db` có trong dự án nhưng không được dùng làm cơ sở dữ liệu khi chạy.
- **ASP.NET Core Identity** và Entity Framework stores để đăng ký, đăng nhập và lưu dữ liệu tài khoản.
- **Bootstrap**, HTML, CSS và JavaScript cho giao diện; jQuery cùng jQuery Validation/Unobtrusive hỗ trợ tương tác và kiểm tra biểu mẫu.
- **Newtonsoft.Json** để tuần tự hóa dữ liệu giỏ hàng trong session.
- **SMTP Gmail** qua `System.Net.Mail` để gửi email nội dung đơn hàng khi checkout. Dự án không dùng MailKit.
- **.NET CLI** và EF Core Tools để restore, build, chạy ứng dụng và áp dụng migration.

## 3. Chức năng chính

- Trang chủ `/` hiển thị thương hiệu và hướng dẫn khám phá rạp; trang `/Movies` là danh mục đầy đủ, hỗ trợ tìm theo tên và lọc theo thể loại.
- Hiển thị danh sách phim cùng thông tin giá, thể loại, xếp hạng, ngày phát hành và tóm tắt.
- Menu **Quản lý** mở trang quản lý phim dạng bảng và trang quản lý thể loại; hỗ trợ CRUD. Thêm/sửa phim cho phép tải poster lên `wwwroot/images`.
- Mở trang chi tiết bằng poster/tiêu đề/thẻ phim; xem thông tin phim, lọc các cụm rạp mô phỏng theo khu vực và chọn suất chiếu. Có thể cho phép Geolocation của trình duyệt để sắp xếp rạp theo khoảng cách; nếu không cấp quyền, danh sách mặc định vẫn sử dụng được.
- Thêm phim vào giỏ, chỉnh số lượng vé theo từng phim, xóa vé và xem thành tiền/tổng tiền. Giỏ hàng được lưu trong session.
- Trước khi xác nhận, chọn rạp chiếu, ngày chiếu, suất chiếu, hạng vé Thường/VIP/Couple và số ghế tương ứng với số vé. Suất trên trang chi tiết gồm 10:00, 13:45, 17:20, 19:30 và 22:00; checkout cũng hỗ trợ các suất cũ 14:30, 19:15 và 21:45. Phụ thu lần lượt là 0, 20.000 và 40.000 đồng/vé; tổng tiền được cập nhật theo lựa chọn.
- Nhập họ tên, số điện thoại, email nhận vé và địa chỉ liên hệ. Khi đã đăng nhập, email tài khoản được điền sẵn nếu có.
- Lưu hóa đơn, chi tiết hóa đơn và thông tin người nhận vào cơ sở dữ liệu. Mã xác nhận có dạng `VAC-<năm>-<mã hóa đơn>`.
- Gửi email xác nhận gồm mã vé, phim, rạp, ngày/suất chiếu, ghế, loại vé, số lượng, tổng tiền, thời gian đặt và thông tin người nhận. Nếu thiếu cấu hình hoặc SMTP lỗi, hóa đơn vẫn được lưu; trang hoàn tất hiển thị trạng thái/lý do email và ứng dụng ghi log để chẩn đoán.
- Các cụm rạp và khoảng cách trên trang chi tiết là dữ liệu mô phỏng trong `CinemaLocationViewModel`, không được lưu vào database. Schema hiện tại cũng không có trường cho rạp, ngày/suất chiếu, hạng vé hoặc ghế; các lựa chọn này được kiểm tra và đưa vào email nhưng không được lưu lâu dài. Chưa tích hợp cổng thanh toán trực tuyến; bước checkout xác nhận và lưu đơn.
- Email SMTP chỉ dùng cho xác nhận đơn hàng; code hiện không cấu hình dịch vụ gửi email xác nhận tài khoản Identity.
- ASP.NET Core Identity UI cung cấp luồng đăng ký/đăng nhập. Cấu hình hiện yêu cầu tài khoản được xác nhận trước khi đăng nhập (`RequireConfirmedAccount = true`).
- **Chưa thấy chức năng tìm kiếm hoặc lọc phim** trong `MoviesController`.

## 4. Cấu trúc thư mục

```text
31241025843_VuongThiAnh/
├── Areas/
│   └── Identity/Pages/_ViewStart.cshtml  # Thiết lập layout cho Identity UI
├── Controllers/
│   ├── HomeController.cs                 # Trang chủ, quyền riêng tư, lỗi
│   ├── MoviesController.cs               # Danh sách, tìm/lọc, quản lý phim, giỏ hàng, checkout
│   └── GenresController.cs               # CRUD thể loại
├── Data/
│   └── ApplicationDbContext.cs           # DbContext, kế thừa IdentityDbContext
├── Extension/
│   ├── EmailServiceNew.cs                # Gửi email qua Gmail SMTP và ghi log
│   └── SessionExtensions.cs              # Đọc/ghi object trong session bằng JSON
├── Migrations/                            # Migration EF Core và model snapshot
├── Models/
│   ├── BookingCheckoutViewModel.cs       # Dữ liệu form chọn vé/checkout (không phải entity EF)
│   ├── CinemaLocationViewModel.cs        # Danh sách rạp mô phỏng và suất chiếu (không phải entity EF)
│   ├── Movie.cs                          # Phim
│   ├── Genre.cs                          # Thể loại
│   ├── HoaDon.cs                         # Đơn hàng
│   ├── ChiTietHoaDon.cs                  # Chi tiết đơn hàng
│   ├── SeedData.cs                       # Dữ liệu phim/thể loại ban đầu
│   └── ErrorViewModel.cs                 # Dữ liệu trang lỗi
├── Properties/
│   └── launchSettings.json               # Profile chạy và URL phát triển
├── Validation/                            # Các validation attribute tùy chỉnh
├── Views/
│   ├── Genres/                            # Danh sách và CRUD thể loại
│   ├── Home/                              # Trang chủ và quyền riêng tư
│   ├── Movies/                            # Danh sách, chi tiết, quản lý, CRUD, giỏ hàng, checkout
│   │   └── ShippingDetail.cs              # Model thông tin giao hàng
│   ├── Shared/                            # Layout, đăng nhập, lỗi và partial views
│   ├── _ViewImports.cshtml
│   └── _ViewStart.cshtml
├── wwwroot/
│   ├── css/                               # CSS giao diện
│   ├── images/                            # Poster và ảnh mặc định
│   ├── js/                                # JavaScript
│   └── lib/                               # Bootstrap, jQuery và thư viện validation
├── 31241025843_VuongThiAnh.csproj         # Cấu hình target framework và package
├── Program.cs                             # Đăng ký dịch vụ, middleware, seed dữ liệu
├── appsettings.json                       # Placeholder connection string và logging
├── appsettings.Development.json           # Logging và placeholder Gmail an toàn
└── app.db                                 # Tệp hiện có, không được provider SQL Server sử dụng
```

`bin/`, `obj/` và `publish/` là các thư mục đầu ra/phục vụ build hoặc publish, không phải mã nguồn chính.

## 5. Cấu hình cơ sở dữ liệu và email

### Cơ sở dữ liệu

`Program.cs` đọc `ConnectionStrings:DefaultConnection` và đăng ký `UseSqlServer`. File `appsettings.json` chứa connection string placeholder an toàn. Trên máy phát triển hiện tại, connection string được lưu trong User Secrets và ghi đè placeholder; cấu hình đó dùng SQL Server từ xa (Somee). Trên máy khác, hãy đặt connection string riêng bằng User Secrets, biến môi trường hoặc sửa `appsettings.json`.

Ví dụ connection string cho SQL Server LocalDB trên Windows:

```json
{
  "ConnectionStrings": {
    "DefaultConnection": "Server=(localdb)\\MSSQLLocalDB;Database=VuongAnhCinema;Trusted_Connection=True;TrustServerCertificate=True"
  }
}
```

Không dùng ví dụ LocalDB nếu máy chưa cài LocalDB; thay bằng tên SQL Server/instance phù hợp. `appsettings.Development.json` chứa cấu hình logging và placeholder email, không khai báo connection string riêng.

Trước lần chạy đầu tiên, tạo/cập nhật schema từ các migration có sẵn:

```powershell
dotnet ef database update
```

Để cấu hình connection string bằng User Secrets trên máy mới:

```powershell
dotnet user-secrets set "ConnectionStrings:DefaultConnection" "Server=your-sql-server;Database=your-database;User Id=your-user;Password=your-password;TrustServerCertificate=True"
```

Nếu máy chưa có lệnh `dotnet ef`, cài EF Core CLI tương thích với phiên bản EF Core của dự án (hiện package tools là `10.0.7`):

```powershell
dotnet tool install --global dotnet-ef --version 10.0.7
```

`Program.cs` **không tự gọi** `Database.Migrate()`; cần chạy migration riêng như trên. Sau đó, `SeedData.Initialize` được gọi khi ứng dụng khởi động và bổ sung bốn thể loại cùng sáu phim mẫu nếu chúng chưa tồn tại.

### Email xác nhận đặt vé

Ứng dụng đọc `Email:Address` và `Email:AppPassword`; dịch vụ gửi qua `smtp.gmail.com`, cổng `587`, bật SSL. `appsettings.Development.json` chứa các giá trị placeholder an toàn; placeholder được nhận diện là chưa cấu hình nên không kích hoạt kết nối SMTP. `appsettings.json` không chứa thông tin xác thực email. Ngày chiếu, suất chiếu, loại vé và ghế trong checkout hiện được đưa vào email xác nhận nhưng không được lưu trong database vì các entity/schema hiện có không có cột tương ứng.

Để gửi email bằng Gmail:

1. Bật xác minh 2 bước cho tài khoản Google.
2. Tạo **App Password** trong phần bảo mật tài khoản Google. Dùng mật khẩu ứng dụng 16 ký tự, không dùng mật khẩu đăng nhập Gmail.
3. Tại thư mục dự án, lưu địa chỉ gửi và App Password bằng User Secrets:

```powershell
dotnet user-secrets set "Email:Address" "your-account@gmail.com"
dotnet user-secrets set "Email:AppPassword" "your-16-char-app-password"
```

`UserSecretsId` đã được khai báo trong file `.csproj`. Có thể cấu hình thay thế bằng biến môi trường `Email__Address` và `Email__AppPassword`. Không commit App Password thật vào `appsettings*.json`, README hoặc mã nguồn.

Nếu email chưa được gửi, trang hoàn tất vẫn hiển thị mã xác nhận và thông báo rõ đơn đã lưu nhưng email thất bại. Kiểm tra log ứng dụng để biết cấu hình thiếu hoặc lỗi SMTP; xác minh Gmail đã bật 2 bước, App Password đúng, cổng 587 và kết nối mạng đi ra không bị chặn.

## 6. Khôi phục package, build và chạy

Mở terminal tại thư mục chứa file `31241025843_VuongThiAnh.csproj`, sau đó chạy:

```powershell
dotnet restore
dotnet build
dotnet run
```

Sau khi chạy, mở URL được in trong terminal. Theo `Properties/launchSettings.json`, profile HTTPS sử dụng `https://localhost:7056` và HTTP sử dụng `http://localhost:5296`. Nếu trình duyệt cảnh báo chứng chỉ HTTPS phát triển, có thể dùng URL HTTP hoặc tin cậy chứng chỉ phát triển .NET trên máy cục bộ.

## 7. Publish lên IIS

Với hosting Windows x64 đã cài ASP.NET Core Hosting Bundle/runtime .NET 10, chạy tại thư mục dự án:

```powershell
dotnet publish .\31241025843_VuongThiAnh.csproj -c Release -r win-x64 --self-contained false -o .\publish-iis
```

Lệnh này tạo bản framework-dependent, không đóng gói runtime .NET. Tải toàn bộ nội dung trong `publish-iis` lên thư mục ứng dụng IIS; giữ nguyên `wwwroot` và các file cấu hình. Nếu hosting dùng hệ điều hành/kiến trúc khác, thay `win-x64` bằng RID tương ứng; nếu không cần publish theo RID, bỏ `-r win-x64`. Hosting phải cung cấp đúng ASP.NET Core runtime .NET 10.
