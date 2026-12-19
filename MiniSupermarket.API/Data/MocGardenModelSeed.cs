using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Data;

public static class MocGardenModelSeed
{
    public static void Configure(ModelBuilder modelBuilder)
    {
        // 15 bản ghi Category.
        modelBuilder.Entity<Category>().HasData(
            new Category { CategoryId = 1, CategoryName = "Rau ăn lá", Description = "Cải xanh, rau muống, xà lách" },
            new Category { CategoryId = 2, CategoryName = "Củ và rễ", Description = "Cà rốt, khoai tây, củ cải" },
            new Category { CategoryId = 3, CategoryName = "Rau ăn quả", Description = "Cà chua, dưa leo, bí đỏ" },
            new Category { CategoryId = 4, CategoryName = "Trái cây tươi", Description = "Cam, bưởi, chuối" },
            new Category { CategoryId = 5, CategoryName = "Nấm và rau gia vị", Description = "Nấm và rau gia vị cho bữa ăn" },
            new Category { CategoryId = 6, CategoryName = "Rau mầm", Description = "Rau mầm cải, mầm hướng dương" },
            new Category { CategoryId = 7, CategoryName = "Rau hữu cơ", Description = "Rau trồng theo phương pháp hữu cơ" },
            new Category { CategoryId = 8, CategoryName = "Rau thủy canh", Description = "Xà lách và rau trồng thủy canh" },
            new Category { CategoryId = 9, CategoryName = "Trái cây nhập khẩu", Description = "Táo, lê, kiwi nhập khẩu" },
            new Category { CategoryId = 10, CategoryName = "Trái cây theo mùa", Description = "Trái cây thu hoạch theo mùa" },
            new Category { CategoryId = 11, CategoryName = "Đậu và hạt tươi", Description = "Đậu Hà Lan, đậu cô ve, bắp" },
            new Category { CategoryId = 12, CategoryName = "Rau củ sơ chế", Description = "Rau củ làm sạch, đóng gói" },
            new Category { CategoryId = 13, CategoryName = "Combo rau củ", Description = "Combo nguyên liệu cho bữa ăn" },
            new Category { CategoryId = 14, CategoryName = "Gia vị tươi", Description = "Hành, ngò, gừng, sả" },
            new Category { CategoryId = 15, CategoryName = "Nấm tươi", Description = "Nấm bào ngư, nấm hương" }
        );

        // 15 bản ghi Customer.
        modelBuilder.Entity<Customer>().HasData(
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = null, RewardPoints = 150, MembershipRank = "Vàng" },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = null, RewardPoints = 50, MembershipRank = "Bạc" },
            new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = null, RewardPoints = 10, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 4, CustomerName = "Nguyễn Minh An", PhoneNumber = "0907700001", Address = "20 Nguyễn Văn Cừ, TP. Hồ Chí Minh", RewardPoints = 20, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 5, CustomerName = "Trần Ngọc Bích", PhoneNumber = "0907700002", Address = "21 Trần Hưng Đạo, TP. Hồ Chí Minh", RewardPoints = 40, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 6, CustomerName = "Lê Hoàng Châu", PhoneNumber = "0907700003", Address = "22 Lê Văn Sỹ, TP. Hồ Chí Minh", RewardPoints = 60, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 7, CustomerName = "Phạm Thùy Dương", PhoneNumber = "0907700004", Address = "23 Phan Xích Long, TP. Hồ Chí Minh", RewardPoints = 80, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 8, CustomerName = "Hoàng Gia Hân", PhoneNumber = "0907700005", Address = "24 Nguyễn Thị Minh Khai, TP. Hồ Chí Minh", RewardPoints = 100, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 9, CustomerName = "Võ Thanh Hòa", PhoneNumber = "0907700006", Address = "25 Nguyễn Văn Cừ, TP. Hồ Chí Minh", RewardPoints = 120, MembershipRank = "Bạc" },
            new Customer { CustomerId = 10, CustomerName = "Đặng Bảo Khánh", PhoneNumber = "0907700007", Address = "26 Trần Hưng Đạo, TP. Hồ Chí Minh", RewardPoints = 140, MembershipRank = "Bạc" },
            new Customer { CustomerId = 11, CustomerName = "Bùi Phương Linh", PhoneNumber = "0907700008", Address = "27 Lê Văn Sỹ, TP. Hồ Chí Minh", RewardPoints = 160, MembershipRank = "Bạc" },
            new Customer { CustomerId = 12, CustomerName = "Đỗ Nhật Minh", PhoneNumber = "0907700009", Address = "28 Phan Xích Long, TP. Hồ Chí Minh", RewardPoints = 180, MembershipRank = "Bạc" },
            new Customer { CustomerId = 13, CustomerName = "Hồ Ngọc My", PhoneNumber = "0907700010", Address = "29 Nguyễn Thị Minh Khai, TP. Hồ Chí Minh", RewardPoints = 200, MembershipRank = "Bạc" },
            new Customer { CustomerId = 14, CustomerName = "Dương Anh Phúc", PhoneNumber = "0907700011", Address = "30 Nguyễn Văn Cừ, TP. Hồ Chí Minh", RewardPoints = 220, MembershipRank = "Vàng" },
            new Customer { CustomerId = 15, CustomerName = "Ngô Thanh Tâm", PhoneNumber = "0907700012", Address = "31 Trần Hưng Đạo, TP. Hồ Chí Minh", RewardPoints = 240, MembershipRank = "Vàng" }
        );

        // 15 bản ghi User.
        modelBuilder.Entity<User>().HasData(
            new User { UserId = 1, Username = "admin", FullName = "Nguyễn Minh An", Role = "Admin", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEOKfHhFNuIkJp8E7fe1KvL8tCoL6553xpOAsSZvqRp9LZMmJtu/c6Rj3BqYTe0Z9fw==" },
            new User { UserId = 2, Username = "cashier", FullName = "Trần Ngọc Bích", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAENnwQADWNxcR6+6wA7v60ZmcBcU5ZcAjVtJ4leb6VzB9133p1Zj2fz+JxWGGFjyRYQ==" },
            new User { UserId = 3, Username = "cashier03", FullName = "Lê Hoàng Châu", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEFAsgReFOEIfIBJW9cFSYgbZXD4vRRkXU9281k6CakOCMQN3F4+qyOmi5d2nKjg6sg==" },
            new User { UserId = 4, Username = "cashier04", FullName = "Phạm Thùy Dương", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEDuU1LZe2CJDzOfBl4N6Ik0yvz4pM6I05R8VmVZg3HJodB5sSGK0Aag0GT6f3Vhpog==" },
            new User { UserId = 5, Username = "cashier05", FullName = "Hoàng Gia Hân", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEPvKI8c+uqO6W1HlB0kOO5rJ7jO3xwq322/lzPTGcMaDXK9qsFNmOa50WxKZ2GiBNg==" },
            new User { UserId = 6, Username = "cashier06", FullName = "Võ Thanh Hòa", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEEPEM60kzRE7eQZAYmTRTkh4/bSMhFPFWT/U8CZy1tDsIGCqjTiGySIEmlvOesFLiA==" },
            new User { UserId = 7, Username = "cashier07", FullName = "Đặng Bảo Khánh", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEM0vyxQW7WaYwSKKqsGSPORdyQdvhjKF2JO1gRs8qSJFZ+ugOlFxAjaBd61LyF5/Uw==" },
            new User { UserId = 8, Username = "cashier08", FullName = "Bùi Phương Linh", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEFD7Tu4QsHNpruMb28obUFmo4SKbsXei1Io3rK8hNK94wMXtifdksDmLGJW7fuXNRQ==" },
            new User { UserId = 9, Username = "cashier09", FullName = "Đỗ Nhật Minh", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEFE9jxNXwkwDOFaGLHyFD2u+WQ9wu3vETSQm4huGffJDOv9WmMnWpdNrLrOrgLh3ww==" },
            new User { UserId = 10, Username = "cashier10", FullName = "Hồ Ngọc My", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEPYjE/KwMOHYD0VBceeXpIfL5hn0NJ26ZGGpJj+gbIxTkCGQHP++/0ZyrSrk82Ey0g==" },
            new User { UserId = 11, Username = "cashier11", FullName = "Dương Anh Phúc", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEBRxNYxkL7yGfsAFtYNFeacb/3pKOB1yMkStLPXQc9qRCtI2tzo71CxoZCadcS1+DQ==" },
            new User { UserId = 12, Username = "cashier12", FullName = "Ngô Thanh Tâm", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEKchY4Q4cOTZsqVJJYpWtAxaS9VUlg7JIkj4KPdVg8wZ47P3jJt7Eur08yyZXDpOcg==" },
            new User { UserId = 13, Username = "cashier13", FullName = "Đinh Minh Thư", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAEAhATVcjwXsB53FuRyi4HaQVv1jDf9Np4LBdNOi94bzbP9yUBpFyz1EpmD0MAJuWiA==" },
            new User { UserId = 14, Username = "cashier14", FullName = "Lý Quốc Tuấn", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAENBk0pQg0WUiuPS4e3mj5EMl0BnYg3Sq01OyAJm2vthfV/1yDmUqY3d1wjuc1B1FCw==" },
            new User { UserId = 15, Username = "cashier15", FullName = "Mai Hải Yến", Role = "Cashier", IsActive = true, PasswordHash = "AQAAAAIAAYagAAAAENfFbgBvRCPP1+MUgMTDRq+NAWxRPXz7xqkkOWtnIPAaWmtDjxX3Igp0i/fZL4zKAQ==" }
        );

        // 15 bản ghi Product.
        modelBuilder.Entity<Product>().HasData(
            new Product { ProductId = 1, Barcode = "MG000001", ProductName = "Cải ngọt Mộc Garden", Price = 25000m, StockQuantity = 20.5m, Unit = "kg", CategoryId = 1 },
            new Product { ProductId = 2, Barcode = "MG000002", ProductName = "Cà rốt Đà Lạt", Price = 32000m, StockQuantity = 21.5m, Unit = "kg", CategoryId = 2 },
            new Product { ProductId = 3, Barcode = "MG000003", ProductName = "Cà chua Đà Lạt", Price = 28000m, StockQuantity = 22.5m, Unit = "kg", CategoryId = 3 },
            new Product { ProductId = 4, Barcode = "MG000004", ProductName = "Cam sành", Price = 35000m, StockQuantity = 23.5m, Unit = "kg", CategoryId = 4 },
            new Product { ProductId = 5, Barcode = "MG000005", ProductName = "Nấm bào ngư trắng", Price = 22000m, StockQuantity = 24m, Unit = "hộp", CategoryId = 5 },
            new Product { ProductId = 6, Barcode = "MG000006", ProductName = "Rau mầm cải", Price = 18000m, StockQuantity = 25m, Unit = "hộp", CategoryId = 6 },
            new Product { ProductId = 7, Barcode = "MG000007", ProductName = "Cải bó xôi hữu cơ", Price = 45000m, StockQuantity = 26m, Unit = "bó", CategoryId = 7 },
            new Product { ProductId = 8, Barcode = "MG000008", ProductName = "Xà lách thủy canh", Price = 30000m, StockQuantity = 27m, Unit = "bó", CategoryId = 8 },
            new Product { ProductId = 9, Barcode = "MG000009", ProductName = "Táo Gala", Price = 85000m, StockQuantity = 28.5m, Unit = "kg", CategoryId = 9 },
            new Product { ProductId = 10, Barcode = "MG000010", ProductName = "Xoài cát", Price = 55000m, StockQuantity = 29.5m, Unit = "kg", CategoryId = 10 },
            new Product { ProductId = 11, Barcode = "MG000011", ProductName = "Đậu cô ve", Price = 40000m, StockQuantity = 30.5m, Unit = "kg", CategoryId = 11 },
            new Product { ProductId = 12, Barcode = "MG000012", ProductName = "Rau củ sơ chế nấu canh", Price = 25000m, StockQuantity = 31m, Unit = "túi", CategoryId = 12 },
            new Product { ProductId = 13, Barcode = "MG000013", ProductName = "Combo rau củ gia đình", Price = 99000m, StockQuantity = 32m, Unit = "túi", CategoryId = 13 },
            new Product { ProductId = 14, Barcode = "MG000014", ProductName = "Hành lá", Price = 8000m, StockQuantity = 33m, Unit = "bó", CategoryId = 14 },
            new Product { ProductId = 15, Barcode = "MG000015", ProductName = "Nấm hương tươi", Price = 35000m, StockQuantity = 34m, Unit = "hộp", CategoryId = 5 }
        );

        // 15 bản ghi Order.
        modelBuilder.Entity<Order>().HasData(
            new Order { OrderId = 1, OrderCode = "MG-DEMO-001", OrderDate = new DateTime(2026, 12, 1, 8, 0, 0), CustomerId = 1, UserId = 1, TotalAmount = 12500m, Status = "Paid" },
            new Order { OrderId = 2, OrderCode = "MG-DEMO-002", OrderDate = new DateTime(2026, 12, 2, 8, 0, 0), CustomerId = 2, UserId = 2, TotalAmount = 24000m, Status = "Paid" },
            new Order { OrderId = 3, OrderCode = "MG-DEMO-003", OrderDate = new DateTime(2026, 12, 3, 8, 0, 0), CustomerId = 3, UserId = 3, TotalAmount = 28000m, Status = "Paid" },
            new Order { OrderId = 4, OrderCode = "MG-DEMO-004", OrderDate = new DateTime(2026, 12, 4, 8, 0, 0), CustomerId = 4, UserId = 4, TotalAmount = 43750m, Status = "Paid" },
            new Order { OrderId = 5, OrderCode = "MG-DEMO-005", OrderDate = new DateTime(2026, 12, 5, 8, 0, 0), CustomerId = 5, UserId = 5, TotalAmount = 44000m, Status = "Paid" },
            new Order { OrderId = 6, OrderCode = "MG-DEMO-006", OrderDate = new DateTime(2026, 12, 6, 8, 0, 0), CustomerId = 6, UserId = 6, TotalAmount = 54000m, Status = "Paid" },
            new Order { OrderId = 7, OrderCode = "MG-DEMO-007", OrderDate = new DateTime(2026, 12, 7, 8, 0, 0), CustomerId = 7, UserId = 7, TotalAmount = 45000m, Status = "Paid" },
            new Order { OrderId = 8, OrderCode = "MG-DEMO-008", OrderDate = new DateTime(2026, 12, 8, 8, 0, 0), CustomerId = 8, UserId = 8, TotalAmount = 60000m, Status = "Paid" },
            new Order { OrderId = 9, OrderCode = "MG-DEMO-009", OrderDate = new DateTime(2026, 12, 9, 8, 0, 0), CustomerId = 9, UserId = 9, TotalAmount = 42500m, Status = "Paid" },
            new Order { OrderId = 10, OrderCode = "MG-DEMO-010", OrderDate = new DateTime(2026, 12, 10, 8, 0, 0), CustomerId = 10, UserId = 10, TotalAmount = 41250m, Status = "Paid" },
            new Order { OrderId = 11, OrderCode = "MG-DEMO-011", OrderDate = new DateTime(2026, 12, 11, 8, 0, 0), CustomerId = 11, UserId = 11, TotalAmount = 40000m, Status = "Paid" },
            new Order { OrderId = 12, OrderCode = "MG-DEMO-012", OrderDate = new DateTime(2026, 12, 12, 8, 0, 0), CustomerId = 12, UserId = 12, TotalAmount = 75000m, Status = "Paid" },
            new Order { OrderId = 13, OrderCode = "MG-DEMO-013", OrderDate = new DateTime(2026, 12, 13, 8, 0, 0), CustomerId = 13, UserId = 13, TotalAmount = 99000m, Status = "Paid" },
            new Order { OrderId = 14, OrderCode = "MG-DEMO-014", OrderDate = new DateTime(2026, 12, 14, 8, 0, 0), CustomerId = 14, UserId = 14, TotalAmount = 16000m, Status = "Paid" },
            new Order { OrderId = 15, OrderCode = "MG-DEMO-015", OrderDate = new DateTime(2026, 12, 15, 8, 0, 0), CustomerId = 15, UserId = 15, TotalAmount = 105000m, Status = "Paid" }
        );

        // 15 bản ghi OrderDetail.
        modelBuilder.Entity<OrderDetail>().HasData(
            new { OrderDetailId = 1, OrderId = 1, ProductId = 1, Quantity = 0.5m, UnitPrice = 25000m, Unit = "kg" },
            new { OrderDetailId = 2, OrderId = 2, ProductId = 2, Quantity = 0.75m, UnitPrice = 32000m, Unit = "kg" },
            new { OrderDetailId = 3, OrderId = 3, ProductId = 3, Quantity = 1m, UnitPrice = 28000m, Unit = "kg" },
            new { OrderDetailId = 4, OrderId = 4, ProductId = 4, Quantity = 1.25m, UnitPrice = 35000m, Unit = "kg" },
            new { OrderDetailId = 5, OrderId = 5, ProductId = 5, Quantity = 2m, UnitPrice = 22000m, Unit = "hộp" },
            new { OrderDetailId = 6, OrderId = 6, ProductId = 6, Quantity = 3m, UnitPrice = 18000m, Unit = "hộp" },
            new { OrderDetailId = 7, OrderId = 7, ProductId = 7, Quantity = 1m, UnitPrice = 45000m, Unit = "bó" },
            new { OrderDetailId = 8, OrderId = 8, ProductId = 8, Quantity = 2m, UnitPrice = 30000m, Unit = "bó" },
            new { OrderDetailId = 9, OrderId = 9, ProductId = 9, Quantity = 0.5m, UnitPrice = 85000m, Unit = "kg" },
            new { OrderDetailId = 10, OrderId = 10, ProductId = 10, Quantity = 0.75m, UnitPrice = 55000m, Unit = "kg" },
            new { OrderDetailId = 11, OrderId = 11, ProductId = 11, Quantity = 1m, UnitPrice = 40000m, Unit = "kg" },
            new { OrderDetailId = 12, OrderId = 12, ProductId = 12, Quantity = 3m, UnitPrice = 25000m, Unit = "túi" },
            new { OrderDetailId = 13, OrderId = 13, ProductId = 13, Quantity = 1m, UnitPrice = 99000m, Unit = "túi" },
            new { OrderDetailId = 14, OrderId = 14, ProductId = 14, Quantity = 2m, UnitPrice = 8000m, Unit = "bó" },
            new { OrderDetailId = 15, OrderId = 15, ProductId = 15, Quantity = 3m, UnitPrice = 35000m, Unit = "hộp" }
        );
    }
}
