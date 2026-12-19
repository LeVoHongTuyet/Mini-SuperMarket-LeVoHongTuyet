# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)
>
> **Bài thực hành:** Buổi 3 – Tích hợp SQL Server và Entity Framework Core Code-First (Backend & WinForms Client)
>
> **Đề tài:** Quản lý kho hàng và bán hàng tại tiệm rau củ quả sạch Mộc Garden

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Hai project chính trong Solution phối hợp để quản lý nhóm hàng, sản phẩm và khách hàng thân thiết.

- **`MiniSupermarket.API` (Backend):** ASP.NET Core Web API xác thực người dùng, kiểm tra dữ liệu và xử lý các yêu cầu CRUD, tìm kiếm. `SupermarketDbContext` sử dụng EF Core để đọc và ghi dữ liệu vào SQL Server.
- **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms dùng `HttpClient` gửi yêu cầu kèm JWT đến API và hiển thị kết quả trên `DataGridView`.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng

- **Ngôn ngữ lập trình:** C# (.NET 9.0)
- **Backend:** ASP.NET Core Web API, JWT Bearer, LINQ, `async/await`
- **Cơ sở dữ liệu:** SQL Server Express, Entity Framework Core 9 (SqlServer, Design, Tools), Code-First, Migrations, `HasData`
- **Frontend:** Windows Forms, `HttpClient`, `System.Net.Http.Json`
- **Kiểm thử:** Swagger UI và SQL Server Management Studio (SSMS)
- **Môi trường phát triển:** Visual Studio, .NET 9 SDK

---

## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành

```text
Mini-SuperMarket-LeVoHongTuyet/
├── Mini-SuperMarket-LeVoHongTuyet.sln
├── MiniSupermarket.API/
│   ├── Models/
│   │   ├── Category.cs                   # Nhóm hàng
│   │   ├── Product.cs                    # Sản phẩm
│   │   ├── User.cs                       # Tài khoản
│   │   ├── Order.cs                      # Hóa đơn
│   │   └── OrderDetail.cs                # Chi tiết hóa đơn
│   ├── Customer.cs                       # Khách hàng thân thiết
│   ├── Data/
│   │   ├── SupermarketDbContext.cs       # Ánh xạ bảng và quan hệ
│   │   ├── MocGardenModelSeed.cs         # Dữ liệu mẫu qua HasData
│   │   └── MocGardenSeeder.cs            # Bổ sung dữ liệu mẫu
│   ├── Migrations/                       # Khởi tạo CSDL Mộc Garden
│   ├── Controllers/
│   │   ├── AuthController.cs             # Đăng nhập và cấp JWT
│   │   ├── CategoriesController.cs.cs    # API nhóm hàng
│   │   ├── CustomersController.cs        # API khách hàng
│   │   └── ProductsController.cs         # API sản phẩm
│   ├── appsettings.json                  # Chuỗi kết nối SQL Server
│   └── Program.cs                        # Đăng ký DbContext, JWT và Swagger
├── MiniSupermarket.WinForms/
│   ├── ApiClientService.cs               # Cấu hình kết nối API
│   ├── FormLogin.cs                      # Đăng nhập
│   ├── FormCategoryManagement.cs         # Quản lý nhóm hàng
│   ├── FormCustomerManagement.cs         # Quản lý khách hàng
│   └── FormProductManagement.cs          # Quản lý sản phẩm
└── README.md
```

### Cơ sở dữ liệu và chức năng

Migration `InitialCreateMocGarden` tạo 6 bảng trong `MocGardenDb` với 15 bản ghi mẫu mỗi bảng. Một nhóm hàng có nhiều sản phẩm. Mỗi hóa đơn liên kết với nhân viên, khách hàng và các dòng chi tiết sản phẩm.

| Phân hệ | Chức năng |
| --- | --- |
| Nhóm hàng | Xem, thêm, sửa, xóa và tìm theo tên. Hệ thống bảo vệ nhóm hàng đang có sản phẩm. |
| Khách hàng | Xem, thêm, sửa, xóa và tìm theo tên hoặc số điện thoại. Quản lý địa chỉ, điểm tích lũy và hạng thành viên. Kiểm tra trùng số điện thoại khi thêm hoặc sửa. |
| Sản phẩm | Xem, thêm, sửa, xóa, tìm theo tên hoặc mã vạch và lọc theo nhóm hàng. Quản lý đơn vị tính, giá và số lượng tồn kho. |

**Phân quyền:** Admin và Cashier được xem, tìm kiếm, thêm và sửa. Chỉ Admin được xóa. Hệ thống giữ lại khách hàng và sản phẩm đã có trong hóa đơn.

---

## 🚀 4. Hướng dẫn Chạy và Kiểm thử Dự án

### Khởi tạo cơ sở dữ liệu SQL Server

1. Mở `Mini-SuperMarket-LeVoHongTuyet.sln` bằng Visual Studio và khôi phục các gói NuGet.
2. Kiểm tra `ConnectionStrings:DefaultConnection` trong `MiniSupermarket.API/appsettings.json`. Cấu hình mặc định dùng máy chủ `.\SQLEXPRESS`, xác thực Windows và cơ sở dữ liệu `MocGardenDb`.
3. Đặt `MiniSupermarket.API` làm Startup Project. Mở **Tools → NuGet Package Manager → Package Manager Console**, chọn **Default project** là `MiniSupermarket.API` và chạy `Update-Database` để áp dụng migration có sẵn.
4. Mở SSMS và kiểm tra 6 bảng `Users`, `Categories`, `Products`, `Customers`, `Orders` và `OrderDetails`.

### Cách chạy đồng thời cả 2 Project trên Visual Studio

1. Nhấp chuột phải vào **Solution** và chọn **Properties → Startup Project**.
2. Chọn **Multiple startup projects**, đặt **Action** của `MiniSupermarket.API` và `MiniSupermarket.WinForms` thành **Start**.
3. Chọn **Apply → OK**, dùng cấu hình HTTPS của API và nhấn **F5**.
4. Đăng nhập WinForms bằng tài khoản thực hành `admin` hoặc `cashier` với mật khẩu `123456`.

**Lưu ý:** `BaseAddress` trong `ApiClientService.cs` là `https://localhost:7123/api/`. Cổng HTTPS phải trùng với cổng đang chạy của API.

### Kiểm thử trên Swagger UI, WinForms và SQL Server

1. Trên [Swagger UI](https://localhost:7123/swagger), gọi `POST /api/Auth/login`, lấy JWT và nhập vào **Authorize**. Thử lấy danh sách nhóm hàng và khách hàng.
2. Trên WinForms, thêm một nhóm hàng và một khách hàng mới. Tìm khách hàng theo số điện thoại, chọn dòng tương ứng rồi sửa điểm tích lũy.
3. Thử thêm khách hàng khác với cùng số điện thoại để kiểm tra thông báo trùng. Đối chiếu dữ liệu trong bảng `Customers` bằng SSMS.
4. Tắt và mở lại cả API lẫn WinForms. Tìm lại khách hàng để kiểm tra số điểm vừa lưu. Dùng tài khoản Admin để xóa các bản ghi thử chưa có liên kết.

---

## 👨‍💻 5. Tác giả

- **Họ tên sinh viên:** Lê Võ Hồng Tuyết
- **Mã sinh viên:** 2124110014
- **Lớp học phần:** CCQ2411E
