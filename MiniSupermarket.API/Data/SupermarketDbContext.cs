using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Models;
using System.Data;

namespace MiniSupermarket.API.Data;

// Ngữ cảnh dữ liệu cho Tiệm Rau củ quả sạch Mộc Garden.
public class SupermarketDbContext : DbContext
{
    public SupermarketDbContext(DbContextOptions<SupermarketDbContext> options)
        : base(options)
    {
    }

    public DbSet<Category> Categories { get; set; }
    public DbSet<Product> Products { get; set; }
    public DbSet<Customer> Customers { get; set; }
    public DbSet<User> Users { get; set; }
    public DbSet<Order> Orders { get; set; }
    public DbSet<OrderDetail> OrderDetails { get; set; }

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>().HasIndex(u => u.Username).IsUnique();
        modelBuilder.Entity<Order>().HasIndex(o => o.OrderCode).IsUnique();
        modelBuilder.Entity<Order>().HasOne(o => o.Customer).WithMany()
            .HasForeignKey(o => o.CustomerId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Order>().HasOne(o => o.User).WithMany()
            .HasForeignKey(o => o.UserId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<OrderDetail>().HasOne(d => d.Order).WithMany(o => o.Details)
            .HasForeignKey(d => d.OrderId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<OrderDetail>().HasOne(d => d.Product).WithMany()
            .HasForeignKey(d => d.ProductId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<OrderDetail>().Property(d => d.LineTotal)
            .HasComputedColumnSql("CONVERT(decimal(18,2), [Quantity] * [UnitPrice])", stored: true);

        modelBuilder.Entity<Product>().HasIndex(p => p.Barcode).IsUnique();
        modelBuilder.Entity<Product>().HasOne(p => p.Category)
            .WithMany(c => c.Products).HasForeignKey(p => p.CategoryId)
            .OnDelete(DeleteBehavior.Restrict);

        modelBuilder.Entity<Customer>().HasIndex(c => c.PhoneNumber).IsUnique();
        modelBuilder.Entity<Customer>().Property(c => c.RewardPoints).HasDefaultValue(0);
        modelBuilder.Entity<Customer>().Property(c => c.MembershipRank).HasDefaultValue("Chuẩn");

        MocGardenModelSeed.Configure(modelBuilder);
    }
}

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
            new Customer { CustomerId = 1, CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "15 Lê Lợi, Phường Bến Thành, Thành phố Hồ Chí Minh", RewardPoints = 150, MembershipRank = "Vàng" },
            new Customer { CustomerId = 2, CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "16 Đồng Khởi, Phường Sài Gòn, Thành phố Hồ Chí Minh", RewardPoints = 50, MembershipRank = "Bạc" },
            new Customer { CustomerId = 3, CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "17 Hai Bà Trưng, Phường Tân Định, Thành phố Hồ Chí Minh", RewardPoints = 10, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 4, CustomerName = "Nguyễn Minh An", PhoneNumber = "0907700001", Address = "20 Nguyễn Văn Cừ, Phường Chợ Quán, Thành phố Hồ Chí Minh", RewardPoints = 20, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 5, CustomerName = "Trần Ngọc Bích", PhoneNumber = "0907700002", Address = "21 Trần Hưng Đạo, Phường Bến Thành, Thành phố Hồ Chí Minh", RewardPoints = 40, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 6, CustomerName = "Lê Hoàng Châu", PhoneNumber = "0907700003", Address = "22 Lê Văn Sỹ, Phường Nhiêu Lộc, Thành phố Hồ Chí Minh", RewardPoints = 60, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 7, CustomerName = "Phạm Thùy Dương", PhoneNumber = "0907700004", Address = "23 Phan Xích Long, Phường Cầu Kiệu, Thành phố Hồ Chí Minh", RewardPoints = 80, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 8, CustomerName = "Hoàng Gia Hân", PhoneNumber = "0907700005", Address = "24 Nguyễn Thị Minh Khai, Phường Sài Gòn, Thành phố Hồ Chí Minh", RewardPoints = 100, MembershipRank = "Chuẩn" },
            new Customer { CustomerId = 9, CustomerName = "Võ Thanh Hòa", PhoneNumber = "0907700006", Address = "25 Nguyễn Văn Cừ, Phường Chợ Quán, Thành phố Hồ Chí Minh", RewardPoints = 120, MembershipRank = "Bạc" },
            new Customer { CustomerId = 10, CustomerName = "Đặng Bảo Khánh", PhoneNumber = "0907700007", Address = "26 Trần Hưng Đạo, Phường Bến Thành, Thành phố Hồ Chí Minh", RewardPoints = 140, MembershipRank = "Bạc" },
            new Customer { CustomerId = 11, CustomerName = "Bùi Phương Linh", PhoneNumber = "0907700008", Address = "27 Lê Văn Sỹ, Phường Nhiêu Lộc, Thành phố Hồ Chí Minh", RewardPoints = 160, MembershipRank = "Bạc" },
            new Customer { CustomerId = 12, CustomerName = "Đỗ Nhật Minh", PhoneNumber = "0907700009", Address = "28 Phan Xích Long, Phường Cầu Kiệu, Thành phố Hồ Chí Minh", RewardPoints = 180, MembershipRank = "Bạc" },
            new Customer { CustomerId = 13, CustomerName = "Hồ Ngọc My", PhoneNumber = "0907700010", Address = "29 Nguyễn Thị Minh Khai, Phường Sài Gòn, Thành phố Hồ Chí Minh", RewardPoints = 200, MembershipRank = "Bạc" },
            new Customer { CustomerId = 14, CustomerName = "Dương Anh Phúc", PhoneNumber = "0907700011", Address = "30 Nguyễn Văn Cừ, Phường Chợ Quán, Thành phố Hồ Chí Minh", RewardPoints = 220, MembershipRank = "Vàng" },
            new Customer { CustomerId = 15, CustomerName = "Ngô Thanh Tâm", PhoneNumber = "0907700012", Address = "31 Trần Hưng Đạo, Phường Bến Thành, Thành phố Hồ Chí Minh", RewardPoints = 240, MembershipRank = "Vàng" }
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

/// <summary>90 bản ghi mẫu được khai báo rõ ràng: mỗi entity 15 bản ghi.</summary>
public static class MocGardenSeeder
{
    public static async Task SeedAsync(SupermarketDbContext db)
    {
        await using var transaction = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);

        // 1. CATEGORIES: 15 nhóm hàng.
        var categories = await InsertMissingAsync(db, new Category[]
        {
            new Category { CategoryName = "Rau ăn lá", Description = "Cải xanh, rau muống, xà lách" },
            new Category { CategoryName = "Củ và rễ", Description = "Cà rốt, khoai tây, củ cải" },
            new Category { CategoryName = "Rau ăn quả", Description = "Cà chua, dưa leo, bí đỏ" },
            new Category { CategoryName = "Trái cây tươi", Description = "Cam, bưởi, chuối" },
            new Category { CategoryName = "Nấm và rau gia vị", Description = "Nấm và rau gia vị cho bữa ăn" },
            new Category { CategoryName = "Rau mầm", Description = "Rau mầm cải, mầm hướng dương" },
            new Category { CategoryName = "Rau hữu cơ", Description = "Rau trồng theo phương pháp hữu cơ" },
            new Category { CategoryName = "Rau thủy canh", Description = "Xà lách và rau trồng thủy canh" },
            new Category { CategoryName = "Trái cây nhập khẩu", Description = "Táo, lê, kiwi nhập khẩu" },
            new Category { CategoryName = "Trái cây theo mùa", Description = "Trái cây thu hoạch theo mùa" },
            new Category { CategoryName = "Đậu và hạt tươi", Description = "Đậu Hà Lan, đậu cô ve, bắp" },
            new Category { CategoryName = "Rau củ sơ chế", Description = "Rau củ làm sạch, đóng gói" },
            new Category { CategoryName = "Combo rau củ", Description = "Combo nguyên liệu cho bữa ăn" },
            new Category { CategoryName = "Gia vị tươi", Description = "Hành, ngò, gừng, sả" },
            new Category { CategoryName = "Nấm tươi", Description = "Nấm bào ngư, nấm hương" },
        }, c => c.CategoryName);

        // 2. CUSTOMERS: 15 khách hàng.
        var customers = await InsertMissingAsync(db, new Customer[]
        {
            new Customer { CustomerName = "Nguyễn Văn A", PhoneNumber = "0901122334", Address = "15 Lê Lợi, Phường Bến Thành, Thành phố Hồ Chí Minh", RewardPoints = 150, MembershipRank = "Vàng" },
            new Customer { CustomerName = "Trần Thị B", PhoneNumber = "0918877665", Address = "16 Đồng Khởi, Phường Sài Gòn, Thành phố Hồ Chí Minh", RewardPoints = 50, MembershipRank = "Bạc" },
            new Customer { CustomerName = "Lê Văn C", PhoneNumber = "0983344556", Address = "17 Hai Bà Trưng, Phường Tân Định, Thành phố Hồ Chí Minh", RewardPoints = 10, MembershipRank = "Chuẩn" },
            new Customer { CustomerName = "Nguyễn Minh An", PhoneNumber = "0907700001", Address = "20 Nguyễn Văn Cừ, Phường Chợ Quán, Thành phố Hồ Chí Minh", RewardPoints = 20, MembershipRank = "Chuẩn" },
            new Customer { CustomerName = "Trần Ngọc Bích", PhoneNumber = "0907700002", Address = "21 Trần Hưng Đạo, Phường Bến Thành, Thành phố Hồ Chí Minh", RewardPoints = 40, MembershipRank = "Chuẩn" },
            new Customer { CustomerName = "Lê Hoàng Châu", PhoneNumber = "0907700003", Address = "22 Lê Văn Sỹ, Phường Nhiêu Lộc, Thành phố Hồ Chí Minh", RewardPoints = 60, MembershipRank = "Chuẩn" },
            new Customer { CustomerName = "Phạm Thùy Dương", PhoneNumber = "0907700004", Address = "23 Phan Xích Long, Phường Cầu Kiệu, Thành phố Hồ Chí Minh", RewardPoints = 80, MembershipRank = "Chuẩn" },
            new Customer { CustomerName = "Hoàng Gia Hân", PhoneNumber = "0907700005", Address = "24 Nguyễn Thị Minh Khai, Phường Sài Gòn, Thành phố Hồ Chí Minh", RewardPoints = 100, MembershipRank = "Chuẩn" },
            new Customer { CustomerName = "Võ Thanh Hòa", PhoneNumber = "0907700006", Address = "25 Nguyễn Văn Cừ, Phường Chợ Quán, Thành phố Hồ Chí Minh", RewardPoints = 120, MembershipRank = "Bạc" },
            new Customer { CustomerName = "Đặng Bảo Khánh", PhoneNumber = "0907700007", Address = "26 Trần Hưng Đạo, Phường Bến Thành, Thành phố Hồ Chí Minh", RewardPoints = 140, MembershipRank = "Bạc" },
            new Customer { CustomerName = "Bùi Phương Linh", PhoneNumber = "0907700008", Address = "27 Lê Văn Sỹ, Phường Nhiêu Lộc, Thành phố Hồ Chí Minh", RewardPoints = 160, MembershipRank = "Bạc" },
            new Customer { CustomerName = "Đỗ Nhật Minh", PhoneNumber = "0907700009", Address = "28 Phan Xích Long, Phường Cầu Kiệu, Thành phố Hồ Chí Minh", RewardPoints = 180, MembershipRank = "Bạc" },
            new Customer { CustomerName = "Hồ Ngọc My", PhoneNumber = "0907700010", Address = "29 Nguyễn Thị Minh Khai, Phường Sài Gòn, Thành phố Hồ Chí Minh", RewardPoints = 200, MembershipRank = "Bạc" },
            new Customer { CustomerName = "Dương Anh Phúc", PhoneNumber = "0907700011", Address = "30 Nguyễn Văn Cừ, Phường Chợ Quán, Thành phố Hồ Chí Minh", RewardPoints = 220, MembershipRank = "Vàng" },
            new Customer { CustomerName = "Ngô Thanh Tâm", PhoneNumber = "0907700012", Address = "31 Trần Hưng Đạo, Phường Bến Thành, Thành phố Hồ Chí Minh", RewardPoints = 240, MembershipRank = "Vàng" },
        }, c => c.PhoneNumber);

        // 3. USERS: 15 tài khoản; mật khẩu thực hành 123456 được lưu dạng hash.
        var users = await InsertMissingAsync(db, new User[]
        {
            new User { Username = "admin", FullName = "Nguyễn Minh An", Role = "Admin", IsActive = true, PasswordHash = HashPassword() },
            new User { Username = "cashier", FullName = "Trần Ngọc Bích", Role = "Cashier", IsActive = true, PasswordHash = HashPassword() },
            new User { Username = "cashier03", FullName = "Lê Hoàng Châu", Role = "Cashier", IsActive = true, PasswordHash = HashPassword() },
            new User { Username = "cashier04", FullName = "Phạm Thùy Dương", Role = "Cashier", IsActive = true, PasswordHash = HashPassword() },
            new User { Username = "cashier05", FullName = "Hoàng Gia Hân", Role = "Cashier", IsActive = true, PasswordHash = HashPassword() },
            new User { Username = "cashier06", FullName = "Võ Thanh Hòa", Role = "Cashier", IsActive = true, PasswordHash = HashPassword() },
            new User { Username = "cashier07", FullName = "Đặng Bảo Khánh", Role = "Cashier", IsActive = true, PasswordHash = HashPassword() },
            new User { Username = "cashier08", FullName = "Bùi Phương Linh", Role = "Cashier", IsActive = true, PasswordHash = HashPassword() },
            new User { Username = "cashier09", FullName = "Đỗ Nhật Minh", Role = "Cashier", IsActive = true, PasswordHash = HashPassword() },
            new User { Username = "cashier10", FullName = "Hồ Ngọc My", Role = "Cashier", IsActive = true, PasswordHash = HashPassword() },
            new User { Username = "cashier11", FullName = "Dương Anh Phúc", Role = "Cashier", IsActive = true, PasswordHash = HashPassword() },
            new User { Username = "cashier12", FullName = "Ngô Thanh Tâm", Role = "Cashier", IsActive = true, PasswordHash = HashPassword() },
            new User { Username = "cashier13", FullName = "Đinh Minh Thư", Role = "Cashier", IsActive = true, PasswordHash = HashPassword() },
            new User { Username = "cashier14", FullName = "Lý Quốc Tuấn", Role = "Cashier", IsActive = true, PasswordHash = HashPassword() },
            new User { Username = "cashier15", FullName = "Mai Hải Yến", Role = "Cashier", IsActive = true, PasswordHash = HashPassword() },
        }, u => u.Username);

        // 4. PRODUCTS: 15 sản phẩm rau củ quả Mộc Garden.
        var products = await InsertMissingAsync(db, new Product[]
        {
            new Product { Barcode = "MG000001", ProductName = "Cải ngọt Mộc Garden", Price = 25000m, StockQuantity = 20.5m, Unit = "kg", CategoryId = categories["Rau ăn lá"].CategoryId },
            new Product { Barcode = "MG000002", ProductName = "Cà rốt Đà Lạt", Price = 32000m, StockQuantity = 21.5m, Unit = "kg", CategoryId = categories["Củ và rễ"].CategoryId },
            new Product { Barcode = "MG000003", ProductName = "Cà chua Đà Lạt", Price = 28000m, StockQuantity = 22.5m, Unit = "kg", CategoryId = categories["Rau ăn quả"].CategoryId },
            new Product { Barcode = "MG000004", ProductName = "Cam sành", Price = 35000m, StockQuantity = 23.5m, Unit = "kg", CategoryId = categories["Trái cây tươi"].CategoryId },
            new Product { Barcode = "MG000005", ProductName = "Nấm bào ngư trắng", Price = 22000m, StockQuantity = 24m, Unit = "hộp", CategoryId = categories["Nấm và rau gia vị"].CategoryId },
            new Product { Barcode = "MG000006", ProductName = "Rau mầm cải", Price = 18000m, StockQuantity = 25m, Unit = "hộp", CategoryId = categories["Rau mầm"].CategoryId },
            new Product { Barcode = "MG000007", ProductName = "Cải bó xôi hữu cơ", Price = 45000m, StockQuantity = 26m, Unit = "bó", CategoryId = categories["Rau hữu cơ"].CategoryId },
            new Product { Barcode = "MG000008", ProductName = "Xà lách thủy canh", Price = 30000m, StockQuantity = 27m, Unit = "bó", CategoryId = categories["Rau thủy canh"].CategoryId },
            new Product { Barcode = "MG000009", ProductName = "Táo Gala", Price = 85000m, StockQuantity = 28.5m, Unit = "kg", CategoryId = categories["Trái cây nhập khẩu"].CategoryId },
            new Product { Barcode = "MG000010", ProductName = "Xoài cát", Price = 55000m, StockQuantity = 29.5m, Unit = "kg", CategoryId = categories["Trái cây theo mùa"].CategoryId },
            new Product { Barcode = "MG000011", ProductName = "Đậu cô ve", Price = 40000m, StockQuantity = 30.5m, Unit = "kg", CategoryId = categories["Đậu và hạt tươi"].CategoryId },
            new Product { Barcode = "MG000012", ProductName = "Rau củ sơ chế nấu canh", Price = 25000m, StockQuantity = 31m, Unit = "túi", CategoryId = categories["Rau củ sơ chế"].CategoryId },
            new Product { Barcode = "MG000013", ProductName = "Combo rau củ gia đình", Price = 99000m, StockQuantity = 32m, Unit = "túi", CategoryId = categories["Combo rau củ"].CategoryId },
            new Product { Barcode = "MG000014", ProductName = "Hành lá", Price = 8000m, StockQuantity = 33m, Unit = "bó", CategoryId = categories["Gia vị tươi"].CategoryId },
            new Product { Barcode = "MG000015", ProductName = "Nấm hương tươi", Price = 35000m, StockQuantity = 34m, Unit = "hộp", CategoryId = categories["Nấm và rau gia vị"].CategoryId },
        }, p => p.Barcode);

        // 5. ORDERS: 15 hóa đơn, mỗi hóa đơn một dòng hàng.
        var orders = await InsertMissingAsync(db, new Order[]
        {
            new Order { OrderCode = "MG-DEMO-001", OrderDate = new DateTime(2026, 12, 1, 8, 0, 0), CustomerId = customers["0901122334"].CustomerId, UserId = users["admin"].UserId, TotalAmount = 12500m, Status = "Paid" },
            new Order { OrderCode = "MG-DEMO-002", OrderDate = new DateTime(2026, 12, 2, 8, 0, 0), CustomerId = customers["0918877665"].CustomerId, UserId = users["cashier"].UserId, TotalAmount = 24000m, Status = "Paid" },
            new Order { OrderCode = "MG-DEMO-003", OrderDate = new DateTime(2026, 12, 3, 8, 0, 0), CustomerId = customers["0983344556"].CustomerId, UserId = users["cashier03"].UserId, TotalAmount = 28000m, Status = "Paid" },
            new Order { OrderCode = "MG-DEMO-004", OrderDate = new DateTime(2026, 12, 4, 8, 0, 0), CustomerId = customers["0907700001"].CustomerId, UserId = users["cashier04"].UserId, TotalAmount = 43750m, Status = "Paid" },
            new Order { OrderCode = "MG-DEMO-005", OrderDate = new DateTime(2026, 12, 5, 8, 0, 0), CustomerId = customers["0907700002"].CustomerId, UserId = users["cashier05"].UserId, TotalAmount = 44000m, Status = "Paid" },
            new Order { OrderCode = "MG-DEMO-006", OrderDate = new DateTime(2026, 12, 6, 8, 0, 0), CustomerId = customers["0907700003"].CustomerId, UserId = users["cashier06"].UserId, TotalAmount = 54000m, Status = "Paid" },
            new Order { OrderCode = "MG-DEMO-007", OrderDate = new DateTime(2026, 12, 7, 8, 0, 0), CustomerId = customers["0907700004"].CustomerId, UserId = users["cashier07"].UserId, TotalAmount = 45000m, Status = "Paid" },
            new Order { OrderCode = "MG-DEMO-008", OrderDate = new DateTime(2026, 12, 8, 8, 0, 0), CustomerId = customers["0907700005"].CustomerId, UserId = users["cashier08"].UserId, TotalAmount = 60000m, Status = "Paid" },
            new Order { OrderCode = "MG-DEMO-009", OrderDate = new DateTime(2026, 12, 9, 8, 0, 0), CustomerId = customers["0907700006"].CustomerId, UserId = users["cashier09"].UserId, TotalAmount = 42500m, Status = "Paid" },
            new Order { OrderCode = "MG-DEMO-010", OrderDate = new DateTime(2026, 12, 10, 8, 0, 0), CustomerId = customers["0907700007"].CustomerId, UserId = users["cashier10"].UserId, TotalAmount = 41250m, Status = "Paid" },
            new Order { OrderCode = "MG-DEMO-011", OrderDate = new DateTime(2026, 12, 11, 8, 0, 0), CustomerId = customers["0907700008"].CustomerId, UserId = users["cashier11"].UserId, TotalAmount = 40000m, Status = "Paid" },
            new Order { OrderCode = "MG-DEMO-012", OrderDate = new DateTime(2026, 12, 12, 8, 0, 0), CustomerId = customers["0907700009"].CustomerId, UserId = users["cashier12"].UserId, TotalAmount = 75000m, Status = "Paid" },
            new Order { OrderCode = "MG-DEMO-013", OrderDate = new DateTime(2026, 12, 13, 8, 0, 0), CustomerId = customers["0907700010"].CustomerId, UserId = users["cashier13"].UserId, TotalAmount = 99000m, Status = "Paid" },
            new Order { OrderCode = "MG-DEMO-014", OrderDate = new DateTime(2026, 12, 14, 8, 0, 0), CustomerId = customers["0907700011"].CustomerId, UserId = users["cashier14"].UserId, TotalAmount = 16000m, Status = "Paid" },
            new Order { OrderCode = "MG-DEMO-015", OrderDate = new DateTime(2026, 12, 15, 8, 0, 0), CustomerId = customers["0907700012"].CustomerId, UserId = users["cashier15"].UserId, TotalAmount = 105000m, Status = "Paid" },
        }, o => o.OrderCode);

        // 6. ORDERDETAILS: 15 chi tiết; LineTotal do SQL Server tính.
        await InsertMissingAsync(db, new OrderDetail[]
        {
            new OrderDetail { OrderId = orders["MG-DEMO-001"].OrderId, ProductId = products["MG000001"].ProductId, Quantity = 0.5m, UnitPrice = 25000m, Unit = "kg" },
            new OrderDetail { OrderId = orders["MG-DEMO-002"].OrderId, ProductId = products["MG000002"].ProductId, Quantity = 0.75m, UnitPrice = 32000m, Unit = "kg" },
            new OrderDetail { OrderId = orders["MG-DEMO-003"].OrderId, ProductId = products["MG000003"].ProductId, Quantity = 1m, UnitPrice = 28000m, Unit = "kg" },
            new OrderDetail { OrderId = orders["MG-DEMO-004"].OrderId, ProductId = products["MG000004"].ProductId, Quantity = 1.25m, UnitPrice = 35000m, Unit = "kg" },
            new OrderDetail { OrderId = orders["MG-DEMO-005"].OrderId, ProductId = products["MG000005"].ProductId, Quantity = 2m, UnitPrice = 22000m, Unit = "hộp" },
            new OrderDetail { OrderId = orders["MG-DEMO-006"].OrderId, ProductId = products["MG000006"].ProductId, Quantity = 3m, UnitPrice = 18000m, Unit = "hộp" },
            new OrderDetail { OrderId = orders["MG-DEMO-007"].OrderId, ProductId = products["MG000007"].ProductId, Quantity = 1m, UnitPrice = 45000m, Unit = "bó" },
            new OrderDetail { OrderId = orders["MG-DEMO-008"].OrderId, ProductId = products["MG000008"].ProductId, Quantity = 2m, UnitPrice = 30000m, Unit = "bó" },
            new OrderDetail { OrderId = orders["MG-DEMO-009"].OrderId, ProductId = products["MG000009"].ProductId, Quantity = 0.5m, UnitPrice = 85000m, Unit = "kg" },
            new OrderDetail { OrderId = orders["MG-DEMO-010"].OrderId, ProductId = products["MG000010"].ProductId, Quantity = 0.75m, UnitPrice = 55000m, Unit = "kg" },
            new OrderDetail { OrderId = orders["MG-DEMO-011"].OrderId, ProductId = products["MG000011"].ProductId, Quantity = 1m, UnitPrice = 40000m, Unit = "kg" },
            new OrderDetail { OrderId = orders["MG-DEMO-012"].OrderId, ProductId = products["MG000012"].ProductId, Quantity = 3m, UnitPrice = 25000m, Unit = "túi" },
            new OrderDetail { OrderId = orders["MG-DEMO-013"].OrderId, ProductId = products["MG000013"].ProductId, Quantity = 1m, UnitPrice = 99000m, Unit = "túi" },
            new OrderDetail { OrderId = orders["MG-DEMO-014"].OrderId, ProductId = products["MG000014"].ProductId, Quantity = 2m, UnitPrice = 8000m, Unit = "bó" },
            new OrderDetail { OrderId = orders["MG-DEMO-015"].OrderId, ProductId = products["MG000015"].ProductId, Quantity = 3m, UnitPrice = 35000m, Unit = "hộp" },
        }, d => $"{d.OrderId}:{d.ProductId}");

        await transaction.CommitAsync();
    }

    private static string HashPassword() =>
        new PasswordHasher<User>().HashPassword(new User(), "123456");

    // Chỉ lọc bản ghi đã có để chạy lại không trùng; không sinh dữ liệu bằng vòng lặp.
    // Dùng khóa tự nhiên thay vì ID cố định để giữ dữ liệu cũ và liên kết đúng khóa ngoại.
    private static async Task<Dictionary<string, T>> InsertMissingAsync<T>(
        SupermarketDbContext db, T[] samples, Func<T, string> key) where T : class
    {
        var existing = await db.Set<T>().ToListAsync();
        var known = existing.Select(key).ToHashSet(StringComparer.OrdinalIgnoreCase);
        var missing = samples.Where(item => !known.Contains(key(item))).ToArray();
        db.Set<T>().AddRange(missing);
        await db.SaveChangesAsync();
        return existing.Concat(missing).GroupBy(key, StringComparer.OrdinalIgnoreCase)
            .ToDictionary(group => group.Key, group => group.First(), StringComparer.OrdinalIgnoreCase);
    }
}

public static class Lesson4Accounts
{
    public static async Task SeedAsync(SupermarketDbContext db)
    {
        (string Login, string Name, string Role)[] accounts =
        [
            ("admin01", "Nguyễn Quản Trị", "Admin"),
            ("admin02", "Trần Giám Đốc", "Admin"),
            ("cashier01", "Lê Thu Ngân", "Cashier"),
            ("cashier02", "Phạm Bán Hàng", "Cashier"),
            ("cashier03", "Hoàng Thu Ngân", "Cashier"),
            ("cashier04", "Vũ Thị Quầy", "Cashier"),
            ("cashier05", "Đỗ Bán Lẻ", "Cashier"),
            ("ware01", "Ngô Quản Kho", "Warehouse"),
            ("ware02", "Bùi Kiểm Kê", "Warehouse"),
            ("ware03", "Dương Thủ Kho", "Warehouse"),
            ("ware04", "Lý Nhập Hàng", "Warehouse"),
            ("admin_backup", "Đặng Hỗ Trợ", "Admin"),
            ("cashier06", "Hồ Ca Chiều", "Cashier"),
            ("ware05", "Trương Vận Chuyển", "Warehouse"),
            ("supervisor", "Mai Giám Sát", "Admin")
        ];
        var existing = await db.Users.Select(u => u.Username).ToListAsync();
        var hasher = new PasswordHasher<User>();
        foreach (var (login, name, role) in accounts)
        {
            if (existing.Contains(login, StringComparer.OrdinalIgnoreCase)) continue;
            var user = new User { Username = login, FullName = name, Role = role };
            user.PasswordHash = hasher.HashPassword(user, "123456");
            db.Users.Add(user);
        }
        Console.WriteLine($"Buổi 4: thêm {await db.SaveChangesAsync()} tài khoản.");
    }
}
