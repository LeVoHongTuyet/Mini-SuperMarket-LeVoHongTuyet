# 🛒 HỆ THỐNG QUẢN LÝ SIÊU THỊ MINI (MINISUPERMARKET SYSTEM)

> **Môn học:** Lập trình Ứng dụng .NET Core (Mã môn: 229162)
>
> **Bài thực hành:** Buổi 2 – Bảo mật & Phân quyền JWT cho Web API (Backend & WinForms Client)
>
> **Nền tảng kế thừa:** RESTful Web API lưu dữ liệu In-Memory và WinForms Client CRUD từ Buổi 1.

---

## 🏗️ 1. Mô hình Kiến trúc Hệ thống (Client - Server)

Dự án gồm hai project chính trong cùng một Solution:

- **`MiniSupermarket.API` (Backend):** ASP.NET Core Web API cung cấp CRUD và tìm kiếm danh mục, khách hàng; bổ sung API đăng nhập, cấp JWT và kiểm tra quyền truy cập theo vai trò `Admin` / `Cashier`.
- **`MiniSupermarket.WinForms` (Frontend Client):** Ứng dụng Windows Forms hiển thị màn hình đăng nhập trước khi mở các form quản lý. Client lưu token và vai trò trong `SessionManager`, gửi Bearer Token qua `HttpClient`, hiển thị dữ liệu trên `DataGridView` và khóa nút Xóa đối với nhân viên.

**Luồng đăng nhập và gọi API:**

1. Người dùng nhập tài khoản và mật khẩu trên `FormLogin`.
2. `ApiClientService` gửi yêu cầu đến `POST /api/auth/login`.
3. API kiểm tra tài khoản mẫu, trả về JWT và vai trò nếu đăng nhập thành công.
4. Client lưu `JwtToken` và `CurrentRole` trong `SessionManager`, rồi mở form quản lý khách hàng; người dùng có thể chuyển sang form danh mục.
5. Hai form quản lý gắn `Authorization: Bearer <token>` vào các yêu cầu gọi API.
6. Backend xác thực token và kiểm tra vai trò trên các endpoint được bảo vệ trước khi thực hiện thao tác.

Dữ liệu danh mục và khách hàng vẫn lưu tạm trong RAM. Khi khởi động lại API, dữ liệu trở về danh sách mẫu.

---

## 🛠️ 2. Công nghệ & Công cụ Sử dụng

- **Ngôn ngữ và nền tảng:** C#, .NET 9.0 theo cấu hình project hiện tại (`net9.0` và `net9.0-windows`).
- **Backend:** ASP.NET Core Web API, Controllers, In-Memory Data, LINQ.
- **Xác thực:** JWT Bearer, `Microsoft.AspNetCore.Authentication.JwtBearer` phiên bản `9.0.9`.
- **Tạo token:** `JwtSecurityTokenHandler`, Claims, chữ ký HMAC SHA-256 (HS256), thời hạn token 2 giờ.
- **Phân quyền:** `[Authorize]` và `[Authorize(Roles = "...")]`.
- **Frontend:** Windows Forms, `HttpClient`, `System.Net.Http.Json`, `System.Net.Http.Headers`, `System.Text.Json`.
- **Kiểm thử API:** Swagger UI qua `Swashbuckle.AspNetCore` phiên bản `9.0.6`, có nút **Authorize** để gửi Bearer Token.
- **Môi trường phát triển:** Windows, Visual Studio có hỗ trợ .NET 9 và workload ASP.NET / Windows Forms.

---

## 📂 3. Cấu trúc Solution & Các phân hệ đã hoàn thành

Các tệp chính liên quan đến Buổi 2 trong repository:

```text
Mini-SuperMarket-LeVoHongTuyet/
│
├── MiniSupermarket.API/                  # Backend Web API
│   ├── Models/
│   │   └── Category.cs                   # Thực thể nhóm hàng
│   ├── Customer.cs                       # Thực thể khách hàng (hiện ở gốc project)
│   ├── Controllers/
│   │   ├── AuthController.cs             # Đăng nhập, DTO đăng nhập và cấp JWT
│   │   ├── CategoriesController.cs.cs    # CRUD, tìm kiếm và phân quyền danh mục
│   │   └── CustomersController.cs        # CRUD, tìm kiếm và quyền xóa khách hàng
│   ├── Properties/
│   │   └── launchSettings.json           # Cổng chạy HTTP / HTTPS
│   └── Program.cs                        # JWT Bearer, middleware và Swagger
│
├── MiniSupermarket.WinForms/             # Frontend Windows Forms
│   ├── FormLogin.cs                      # Xử lý đăng nhập
│   ├── FormLogin.Designer.cs             # Giao diện tài khoản, mật khẩu
│   ├── SessionManager.cs                 # Lưu JWT và vai trò trong bộ nhớ Client
│   ├── ApiClientService.cs               # Gọi API đăng nhập và GET có token
│   ├── FormCategoryManagement.cs         # CRUD, tìm kiếm, gắn token, khóa nút Xóa
│   ├── FormCustomerManagement.cs         # CRUD, tìm kiếm, gắn token, khóa nút Xóa
│   ├── ManagementApplicationContext.cs   # Quản lý vòng đời và chuyển form
│   ├── FormNavigation.cs                 # Sự kiện điều hướng giữa hai form
│   └── Program.cs                        # Khởi chạy FormLogin trước
│
├── Mini-SuperMarket-LeVoHongTuyet.sln
└── README.md
```

### 3.1. Các chức năng đã triển khai trong Buổi 2

- **Đăng nhập và cấp JWT:** `POST /api/auth/login` kiểm tra hai tài khoản mẫu, trả về `success`, `token`, `role`; sai tài khoản hoặc mật khẩu trả về `401 Unauthorized`.
- **Thông tin token:** Chứa tên đăng nhập và vai trò qua Claims, ký bằng HS256, có thời hạn 2 giờ. Backend đọc khóa từ `JwtSettings:Secret`; nếu chưa cấu hình thì dùng khóa mẫu trong code.
- **Cấu hình xác thực Backend:** Đăng ký JWT Bearer, kiểm tra chữ ký token; gọi `UseAuthentication()` trước `UseAuthorization()`.
- **Bảo vệ danh mục:** Gắn `[Authorize]` ở cấp `CategoriesController`, yêu cầu token hợp lệ cho các API danh mục.
- **Endpoint kiểm tra vai trò:** `admin-dashboard` dành cho Admin; `staff-pos` cho phép cả Admin và Cashier. Hai endpoint trả thông báo để kiểm tra quyền truy cập.
- **Giới hạn quyền xóa:** Hai API xóa danh mục và khách hàng đều có `[Authorize(Roles = "Admin")]`; Cashier bị chặn cả khi gọi API trực tiếp.
- **Đăng nhập trên WinForms:** Kiểm tra ô nhập trống, ẩn ký tự mật khẩu, thông báo kết quả đăng nhập và mở các form quản lý sau khi đăng nhập thành công.
- **Quản lý phiên tại Client:** Lưu JWT và vai trò trong `SessionManager`; xóa thông tin phiên cũ trước mỗi lần gọi đăng nhập.
- **Gọi API kèm token:** Hai form quản lý gắn Bearer Token vào `HttpClient` dùng cho các thao tác CRUD và tìm kiếm.
- **Phân quyền giao diện:** Chỉ Admin được bật nút Xóa ở cả hai form; sự kiện xóa cũng kiểm tra vai trò trước khi gửi request.
- **Giữ các chức năng Buổi 1:** Xem, thêm, sửa, xóa, tìm kiếm danh mục và khách hàng; kiểm tra tên / số điện thoại trống và trùng số điện thoại khi thêm khách hàng mới.

### 3.2. Quyền của Admin và Cashier trong phiên bản hiện tại

| Chức năng | Admin | Cashier |
| --- | --- | --- |
| Xem toàn bộ danh mục, xem chi tiết, tìm kiếm | Được phép | Được phép |
| Thêm và sửa danh mục | Được phép | Được phép |
| Xóa danh mục | Được phép | Bị chặn |
| Xem, tìm kiếm, thêm và sửa khách hàng | Được phép | Được phép |
| Xóa khách hàng | Được phép | Bị chặn |
| Gọi `GET /api/categories/admin-dashboard` | Được phép | Bị chặn |
| Gọi `GET /api/categories/staff-pos` | Được phép | Được phép |

**Phạm vi bảo vệ đã triển khai:** Toàn bộ `CategoriesController` yêu cầu token hợp lệ; hai thao tác xóa danh mục và khách hàng yêu cầu vai trò Admin. Giao diện WinForms yêu cầu đăng nhập trước khi mở các form quản lý.

---

## 🚀 4. Hướng dẫn Chạy và Kiểm thử Dự án

### 4.1. Chạy đồng thời hai project trên Visual Studio

1. Mở `Mini-SuperMarket-LeVoHongTuyet.sln` bằng Visual Studio.
2. Khôi phục các gói NuGet nếu IDE yêu cầu; bảo đảm máy đã cài .NET 9 SDK.
3. Nhấp chuột phải vào **Solution** → **Properties** → **Startup Project** → **Multiple startup projects**.
4. Đặt **Action = Start** cho `MiniSupermarket.API` và `MiniSupermarket.WinForms`; đặt các project mẫu khác, nếu có, thành **None**.
5. Chọn profile **https** cho API để dùng cổng `7123` khớp với Client.
6. Nhấn **Apply** → **OK** → **F5**. Đợi API sẵn sàng trước khi bấm đăng nhập trên WinForms.
7. Swagger UI mở tại [https://localhost:7123/swagger](https://localhost:7123/swagger); WinForms hiển thị màn hình đăng nhập.

**Địa chỉ đang cấu hình:**

| Thành phần | Địa chỉ |
| --- | --- |
| API HTTPS | `https://localhost:7123` |
| API HTTP | `http://localhost:5129` |
| BaseAddress trên WinForms | `https://localhost:7123/api/` |

Nếu đổi cổng API, cập nhật đồng thời `BaseAddress` trong `ApiClientService.cs`, `FormCategoryManagement.cs` và `FormCustomerManagement.cs`. Chỉ chạy profile HTTP sẽ không cung cấp địa chỉ HTTPS mà Client đang sử dụng.

### 4.2. Tài khoản mẫu

| Tài khoản | Mật khẩu | Vai trò |
| --- | --- | --- |
| `admin` | `123456` | `Admin` – Quản trị viên |
| `cashier` | `123456` | `Cashier` – Nhân viên thu ngân |

Đây là tài khoản mẫu khai báo trong `AuthController` để thực hành đăng nhập và phân quyền.

### 4.3. Kiểm tra JWT và phân quyền trên Swagger UI

1. Khi chưa đính kèm token, gọi `GET /api/categories`. Kết quả mong đợi: **401 Unauthorized**.
2. Gọi `POST /api/auth/login` với nội dung:

   ```json
   {
     "username": "cashier",
     "password": "123456"
   }
   ```

3. Sao chép giá trị trường `token` trong phản hồi, không lấy dấu ngoặc kép.
4. Bấm **Authorize**, nhập `Bearer <token vừa nhận>`, bấm **Authorize** rồi đóng hộp thoại. Cần có một dấu cách giữa `Bearer` và token.
5. Dùng token Cashier gọi các endpoint trong bảng dưới.
6. Đăng nhập lại bằng `admin` / `123456`, thay token trong **Authorize**, rồi kiểm tra quyền Admin.

| Yêu cầu | Điều kiện | Kết quả mong đợi |
| --- | --- | --- |
| `POST /api/auth/login` | Sai tài khoản hoặc mật khẩu | `401 Unauthorized` |
| `GET /api/categories` | Không có token hợp lệ | `401 Unauthorized` |
| `GET /api/categories` | Token Cashier hoặc Admin hợp lệ | `200 OK`, trả toàn bộ danh mục |
| `GET /api/categories/staff-pos` | Token Cashier hoặc Admin hợp lệ | `200 OK` |
| `GET /api/categories/admin-dashboard` | Token Cashier hợp lệ | `403 Forbidden` |
| `GET /api/categories/admin-dashboard` | Token Admin hợp lệ | `200 OK` |
| `DELETE /api/categories/{id}` | Token Cashier hợp lệ | `403 Forbidden` |
| `DELETE /api/customers/{id}` | Token Cashier hợp lệ | `403 Forbidden` |
| Hai API xóa ở trên | Không có token hợp lệ | `401 Unauthorized` |
| Hai API xóa ở trên | Token Admin hợp lệ, ID đang tồn tại | `204 NoContent` |

**Lưu ý kiểm thử:** `401` nghĩa là chưa xác thực hoặc token không hợp lệ; `403` nghĩa là đã xác thực nhưng thiếu quyền. Khi thử xóa bằng Admin, thao tác sẽ xóa dữ liệu trong RAM. Bảng trên mô tả kết quả mong đợi theo mã nguồn, không phải biên bản đã chạy đủ các kịch bản.

### 4.4. Kiểm tra giao diện WinForms

1. Đăng nhập bằng `cashier` / `123456`.
2. Kiểm tra form khách hàng tải dữ liệu; thử thêm, sửa và tìm kiếm. Nút **Xóa** phải bị khóa.
3. Chuyển sang form danh mục; Cashier vẫn được xem toàn bộ danh mục, thêm, sửa và tìm kiếm. Nút **Xóa** phải bị khóa.
4. Đóng WinForms, mở lại và đăng nhập bằng `admin` / `123456`.
5. Kiểm tra nút **Xóa** được bật ở cả hai form và Admin có thể xóa bản ghi đang tồn tại.

Nếu Cashier không tải được danh mục, kiểm tra API đã chạy bằng profile HTTPS, cổng Client có khớp hay không và thông báo lỗi trả về. Trên Swagger, đăng nhập nhận token chưa tự động gắn token vào các yêu cầu tiếp theo; phải thực hiện bước **Authorize**.

---

## 👨‍💻 5. Tác giả

- **Họ tên sinh viên:** Lê Võ Hồng Tuyết
- **Mã sinh viên:** 2124110014
- **Lớp học phần:** CCQ2411E
