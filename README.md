# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)<br>
> **Bài thực hành:** Buổi 4 – Thiết kế giao diện WinForms Shell (Sidebar & Main Workspace) và điều hướng phân quyền (Admin / Cashier / Warehouse)<br>
> **Đề tài:** Quản lý bán hàng và tồn kho tại tiệm rau củ quả sạch Mộc Garden

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Hai project chính trong cùng một Solution phối hợp theo mô hình Client - Server.

- **`MiniSupermarket.API` (Backend):** ASP.NET Core Web API xác thực tài khoản bằng JWT, kiểm tra quyền truy cập và xử lý nghiệp vụ bán hàng, quản lý kho, khách hàng, nhân viên và báo cáo doanh thu. Entity Framework Core kết nối với SQL Server để đọc và ghi dữ liệu.
- **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms sử dụng `HttpClient` để gửi yêu cầu kèm JWT đến Web API. Sau khi đăng nhập, người dùng làm việc trong một cửa sổ chính là `FormMainShell`.

### Kiến trúc giao diện FormMainShell

- **Sidebar:** Hiển thị các chức năng theo vai trò, tô màu mục đang chọn và cung cấp nút đăng xuất.
- **Top Header:** Hiển thị tên màn hình, tên đăng nhập và vai trò của nhân viên.
- **Main Workspace:** Khi chuyển chức năng, ứng dụng giải phóng form cũ và nhúng form con mới vào `panelMainContent` với `TopLevel = false`, `FormBorderStyle = None` và `Dock = Fill`.

WinForms kiểm tra quyền khi tạo menu và khi mở từng chức năng. Web API kiểm tra JWT, trạng thái tài khoản và vai trò trước khi xử lý yêu cầu. Khi đăng xuất, ứng dụng xóa thông tin phiên và quay lại `FormLogin`.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng

- **Ngôn ngữ lập trình:** C# (.NET 9.0)
- **Backend:** ASP.NET Core Web API, RESTful API, JWT Bearer, LINQ và `async/await`
- **Cơ sở dữ liệu:** SQL Server Express, Entity Framework Core 9, Code First và Migrations
- **Frontend:** Windows Forms, `HttpClient`, `System.Net.Http.Json` và `DataGridView`
- **Dữ liệu hành chính:** [API tỉnh/thành phố và phường/xã Việt Nam v2](https://provinces.open-api.vn/api/v2/redoc)
- **Kiểm thử:** Swagger UI (`Swashbuckle.AspNetCore`) và SQL Server Management Studio (SSMS)
- **Môi trường phát triển:** Visual Studio và .NET 9 SDK

---

## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành

### Cấu trúc các tệp chính

```text
Mini-SuperMarket-LeVoHongTuyet/
├── Mini-SuperMarket-LeVoHongTuyet.sln
│
├── MiniSupermarket.API/                # Backend Web API
│   ├── Models/
│   │   ├── Category.cs                 # Nhóm hàng
│   │   ├── Product.cs                  # Sản phẩm
│   │   ├── User.cs                     # Tài khoản nhân viên
│   │   ├── Order.cs                    # Hóa đơn
│   │   └── OrderDetail.cs              # Chi tiết hóa đơn
│   ├── Customer.cs                     # Khách hàng
│   ├── Data/
│   │   └── SupermarketDbContext.cs     # Ánh xạ 6 bảng, quan hệ và dữ liệu mẫu
│   ├── Migrations/                     # Khởi tạo và cập nhật cơ sở dữ liệu
│   ├── Controllers/
│   │   ├── AuthController.cs           # Đăng nhập và cấp JWT
│   │   ├── CategoriesController.cs.cs  # Quản lý nhóm hàng
│   │   ├── ProductsController.cs       # Sản phẩm, tồn kho và tra cứu mã vạch
│   │   ├── CustomersController.cs      # Khách hàng và kiểm tra trùng số điện thoại
│   │   ├── UsersController.cs          # Quản trị tài khoản nhân viên
│   │   └── OrdersController.cs         # Thanh toán và báo cáo doanh thu
│   ├── appsettings.json                # Cấu hình kết nối SQL Server
│   └── Program.cs                      # Đăng ký DbContext, JWT và Swagger
│
├── MiniSupermarket.WinForms/           # Frontend Windows Forms
│   ├── Program.cs                      # Khởi chạy ứng dụng và xử lý đăng xuất
│   ├── ApiClientService.cs             # Giao tiếp với Web API
│   ├── SessionManager.cs               # Lưu JWT, tên đăng nhập và vai trò
│   ├── FormLogin.cs                    # Đăng nhập
│   ├── FormMainShell.cs                # Khung chính và điều hướng phân quyền
│   ├── FormPOS.cs                      # Bán hàng tại quầy
│   ├── FormCategoryManagement.cs       # Quản lý danh mục
│   ├── FormProductManagement.cs        # Quản lý sản phẩm và kho
│   ├── FormCustomerManagement.cs       # Quản lý khách hàng
│   ├── FormUserManagement.cs           # Quản trị tài khoản
│   ├── FormQuickReport.cs              # Báo cáo doanh thu theo ngày
│   ├── AddressPicker.cs                # Chọn tỉnh/thành phố và phường/xã
│   ├── GardenTheme.cs                  # Màu sắc, nút bấm và bảng dữ liệu
│   └── Workspace.cs                    # Thành phần dùng chung cho các form con
│
└── README.md                           # Tài liệu mô tả dự án
```

### Sáu form con của FormMainShell

| Phân hệ | Chức năng đã thực hiện |
| --- | --- |
| Bán hàng (POS) | Quét mã vạch hoặc chọn nhanh theo tên và nhóm hàng. Tăng số lượng khi chọn lại, xóa dòng, hủy giỏ, tra cứu thành viên, tính tổng tiền và tiền trả lại. |
| Quản lý danh mục | Thêm, xem, sửa, xóa và tìm nhóm hàng theo tên. Chặn xóa nhóm đang có sản phẩm. |
| Sản phẩm và kho | Thêm, xem, sửa, xóa sản phẩm. Tìm theo tên hoặc mã vạch, lọc theo nhóm, cập nhật đơn giá, đơn vị tính và tồn kho. |
| Quản lý khách hàng | Tìm theo tên hoặc số điện thoại, kiểm tra trùng số điện thoại, quản lý điểm và hạng thành viên. Chọn tỉnh/thành phố, phường/xã và nhập địa chỉ chi tiết. |
| Quản trị tài khoản | Tạo tài khoản, chọn dòng để sửa thông tin nhân viên và vai trò, đặt lại mật khẩu, khóa hoặc mở khóa tài khoản. |
| Báo cáo doanh thu | Chọn ngày để xem số hóa đơn đã thanh toán, tổng doanh thu và sản phẩm bán chạy nhất theo số lượng. |

### Phân quyền theo vai trò

| Vai trò | Màn hình mặc định | Chức năng được phép sử dụng |
| --- | --- | --- |
| **Admin** – Quản trị viên | Quản lý danh mục | Cả 6 phân hệ |
| **Cashier** – Thu ngân | Bán hàng (POS) | Bán hàng, xem, thêm, sửa và tìm khách hàng |
| **Warehouse** – Thủ kho | Sản phẩm và kho | Quản lý danh mục, sản phẩm và tồn kho |

### Xử lý dữ liệu bán hàng

Cơ sở dữ liệu `MocGardenDb` gồm 6 bảng. Mỗi sản phẩm trong `Products` thuộc một nhóm hàng trong `Categories`. Mỗi hóa đơn trong `Orders` liên kết với nhân viên (`Users`), khách hàng (`Customers`) và các dòng chi tiết (`OrderDetails`).

Khi thanh toán, API kiểm tra giá bán, số lượng tồn kho và tiền khách đưa. Việc lưu hóa đơn, ghi chi tiết, trừ kho và cộng điểm được thực hiện trong cùng một giao dịch. Khách hàng thành viên nhận 1 điểm cho mỗi 10.000 đồng tròn trên hóa đơn.

---

## 🚀 4. Hướng dẫn Chạy và Kiểm thử Dự án

### Khởi tạo cơ sở dữ liệu và tài khoản thực hành

1. Mở `Mini-SuperMarket-LeVoHongTuyet.sln` bằng **Visual Studio**.
2. Kiểm tra `ConnectionStrings:DefaultConnection` trong `MiniSupermarket.API/appsettings.json`. Cấu hình mặc định sử dụng `.\SQLEXPRESS`, xác thực Windows và cơ sở dữ liệu `MocGardenDb`.
3. Mở Terminal tại thư mục chứa tệp `.sln` và chạy lần lượt các lệnh sau.

```powershell
dotnet restore
dotnet build --no-restore
dotnet run --project MiniSupermarket.API --no-launch-profile -- --seed-buoi4
```

Lệnh cuối áp dụng các migration, bổ sung tài khoản thực hành còn thiếu rồi tự thoát. Các tài khoản đã tồn tại giữ nguyên thông tin và mật khẩu.

### Cách chạy đồng thời cả 2 Project trên Visual Studio

1. Nhấp chuột phải vào tên **Solution** → chọn **Properties**.
2. Chọn **Startup Project** → **Multiple startup projects**.
3. Đặt cột **Action** của `MiniSupermarket.API` và `MiniSupermarket.WinForms` thành **Start**.
4. Chọn cấu hình **https** cho API, nhấn **Apply** → **OK** rồi nhấn **F5**.
5. Khi [Swagger UI](https://localhost:7123/swagger) đã sẵn sàng, đăng nhập trên WinForms.

**Lưu ý:** Địa chỉ `https://localhost:7123/api/` trong `ApiClientService.cs` phải khớp với cổng HTTPS của API. Máy cần kết nối Internet để tải danh sách tỉnh/thành phố và phường/xã.

### Tài khoản kiểm thử Buổi 4

Mật khẩu ban đầu của 15 tài khoản mẫu là `123456`. Các tài khoản này dùng trong môi trường thực hành.

| Vai trò | Tài khoản | Số lượng |
| --- | --- | ---: |
| Admin | `admin01`, `admin02`, `admin_backup`, `supervisor` | 4 |
| Cashier | `cashier01` đến `cashier06` | 6 |
| Warehouse | `ware01` đến `ware05` | 5 |

### Kiểm thử trên WinForms, Swagger UI và SQL Server

1. **Điều hướng và đăng xuất:** Đăng nhập lần lượt bằng `admin01`, `cashier01` và `ware01`, đăng xuất giữa các lần thử. Kiểm tra màn hình mặc định và số nút nghiệp vụ tương ứng là 6, 2 và 2.
2. **Bán hàng:** Dùng `cashier01`, nhấn **F2**, nhập mã `MG000001` rồi nhấn **Enter**. Nhấn **F3** để tìm lại sản phẩm và bấm **+ Thêm**. Kiểm tra giỏ hàng có một dòng với số lượng 2.
3. **Thanh toán:** Nhập số điện thoại mẫu `0901122334` và nhấn **Enter**. Với đơn giá mẫu 25.000 đồng, khách đưa 100.000 đồng sẽ nhận lại 50.000 đồng. Nhấn **F9** để thanh toán. Kiểm tra hóa đơn mới, tồn kho giảm 2 và điểm thành viên tăng 5 trong SSMS.
4. **Báo cáo:** Dùng `admin01` chọn ngày vừa bán để đối chiếu doanh thu. Có thể chọn ngày **01/12/2026** để xem hóa đơn mẫu.
5. **Phân quyền API:** Trên Swagger, gọi `POST /api/auth/login` rồi nhập `Bearer <token>` vào **Authorize**. Gọi `GET /api/orders/report?date=2026-12-01` với từng vai trò. Admin nhận HTTP 200, Cashier và Warehouse nhận HTTP 403.
6. **Quản trị tài khoản:** Chọn một nhân viên, kiểm tra tên đăng nhập, họ tên và vai trò được điền vào form, ô mật khẩu để trống. Sửa họ tên, nhấn **Lưu thay đổi** rồi kiểm tra lại dòng vừa sửa.
7. **Địa chỉ khách hàng:** Chọn tỉnh/thành phố, chọn phường/xã, nhập số nhà và tên đường. Lưu rồi chọn lại khách hàng để đối chiếu địa chỉ. Các địa chỉ khách hàng mẫu dùng để minh họa.

---

## 👨‍💻 5. Tác giả

- **Họ tên sinh viên:** Lê Võ Hồng Tuyết
- **Mã sinh viên:** 2124110014
- **Lớp học phần:** CCQ2411E
