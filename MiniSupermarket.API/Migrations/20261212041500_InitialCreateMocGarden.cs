using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

#pragma warning disable CA1814 // Prefer jagged arrays over multidimensional

namespace MiniSupermarket.API.Migrations
{
    /// <inheritdoc />
    public partial class InitialCreateMocGarden : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Categories",
                columns: table => new
                {
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CategoryName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    Description = table.Column<string>(type: "nvarchar(255)", maxLength: 255, nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Categories", x => x.CategoryId);
                });

            migrationBuilder.CreateTable(
                name: "Customers",
                columns: table => new
                {
                    CustomerId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CustomerName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PhoneNumber = table.Column<string>(type: "varchar(15)", nullable: false),
                    Address = table.Column<string>(type: "nvarchar(200)", maxLength: 200, nullable: true),
                    RewardPoints = table.Column<int>(type: "int", nullable: false, defaultValue: 0),
                    MembershipRank = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false, defaultValue: "Chuẩn")
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Customers", x => x.CustomerId);
                });

            migrationBuilder.CreateTable(
                name: "Users",
                columns: table => new
                {
                    UserId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Username = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    FullName = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                    PasswordHash = table.Column<string>(type: "nvarchar(500)", maxLength: 500, nullable: false),
                    Role = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    IsActive = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Users", x => x.UserId);
                });

            migrationBuilder.CreateTable(
                name: "Products",
                columns: table => new
                {
                    ProductId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Barcode = table.Column<string>(type: "nvarchar(50)", maxLength: 50, nullable: false),
                    ProductName = table.Column<string>(type: "nvarchar(150)", maxLength: 150, nullable: false),
                    Price = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    StockQuantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    CategoryId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Products", x => x.ProductId);
                    table.ForeignKey(
                        name: "FK_Products_Categories_CategoryId",
                        column: x => x.CategoryId,
                        principalTable: "Categories",
                        principalColumn: "CategoryId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Orders",
                columns: table => new
                {
                    OrderId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderCode = table.Column<string>(type: "nvarchar(30)", maxLength: 30, nullable: false),
                    OrderDate = table.Column<DateTime>(type: "datetime2", nullable: false),
                    CustomerId = table.Column<int>(type: "int", nullable: false),
                    UserId = table.Column<int>(type: "int", nullable: false),
                    TotalAmount = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Status = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Orders", x => x.OrderId);
                    table.ForeignKey(
                        name: "FK_Orders_Customers_CustomerId",
                        column: x => x.CustomerId,
                        principalTable: "Customers",
                        principalColumn: "CustomerId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Orders_Users_UserId",
                        column: x => x.UserId,
                        principalTable: "Users",
                        principalColumn: "UserId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "OrderDetails",
                columns: table => new
                {
                    OrderDetailId = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    OrderId = table.Column<int>(type: "int", nullable: false),
                    ProductId = table.Column<int>(type: "int", nullable: false),
                    Quantity = table.Column<decimal>(type: "decimal(18,3)", nullable: false),
                    UnitPrice = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                    Unit = table.Column<string>(type: "nvarchar(20)", maxLength: 20, nullable: false),
                    LineTotal = table.Column<decimal>(type: "decimal(18,2)", nullable: false, computedColumnSql: "CONVERT(decimal(18,2), [Quantity] * [UnitPrice])", stored: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_OrderDetails", x => x.OrderDetailId);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Orders_OrderId",
                        column: x => x.OrderId,
                        principalTable: "Orders",
                        principalColumn: "OrderId",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_OrderDetails_Products_ProductId",
                        column: x => x.ProductId,
                        principalTable: "Products",
                        principalColumn: "ProductId",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.InsertData(
                table: "Categories",
                columns: new[] { "CategoryId", "CategoryName", "Description" },
                values: new object[,]
                {
                    { 1, "Rau ăn lá", "Cải xanh, rau muống, xà lách" },
                    { 2, "Củ và rễ", "Cà rốt, khoai tây, củ cải" },
                    { 3, "Rau ăn quả", "Cà chua, dưa leo, bí đỏ" },
                    { 4, "Trái cây tươi", "Cam, bưởi, chuối" },
                    { 5, "Nấm và rau gia vị", "Nấm và rau gia vị cho bữa ăn" },
                    { 6, "Rau mầm", "Rau mầm cải, mầm hướng dương" },
                    { 7, "Rau hữu cơ", "Rau trồng theo phương pháp hữu cơ" },
                    { 8, "Rau thủy canh", "Xà lách và rau trồng thủy canh" },
                    { 9, "Trái cây nhập khẩu", "Táo, lê, kiwi nhập khẩu" },
                    { 10, "Trái cây theo mùa", "Trái cây thu hoạch theo mùa" },
                    { 11, "Đậu và hạt tươi", "Đậu Hà Lan, đậu cô ve, bắp" },
                    { 12, "Rau củ sơ chế", "Rau củ làm sạch, đóng gói" },
                    { 13, "Combo rau củ", "Combo nguyên liệu cho bữa ăn" },
                    { 14, "Gia vị tươi", "Hành, ngò, gừng, sả" },
                    { 15, "Nấm tươi", "Nấm bào ngư, nấm hương" }
                });

            migrationBuilder.InsertData(
                table: "Customers",
                columns: new[] { "CustomerId", "Address", "CustomerName", "MembershipRank", "PhoneNumber", "RewardPoints" },
                values: new object[,]
                {
                    { 1, null, "Nguyễn Văn A", "Vàng", "0901122334", 150 },
                    { 2, null, "Trần Thị B", "Bạc", "0918877665", 50 },
                    { 3, null, "Lê Văn C", "Chuẩn", "0983344556", 10 },
                    { 4, "20 Nguyễn Văn Cừ, TP. Hồ Chí Minh", "Nguyễn Minh An", "Chuẩn", "0907700001", 20 },
                    { 5, "21 Trần Hưng Đạo, TP. Hồ Chí Minh", "Trần Ngọc Bích", "Chuẩn", "0907700002", 40 },
                    { 6, "22 Lê Văn Sỹ, TP. Hồ Chí Minh", "Lê Hoàng Châu", "Chuẩn", "0907700003", 60 },
                    { 7, "23 Phan Xích Long, TP. Hồ Chí Minh", "Phạm Thùy Dương", "Chuẩn", "0907700004", 80 },
                    { 8, "24 Nguyễn Thị Minh Khai, TP. Hồ Chí Minh", "Hoàng Gia Hân", "Chuẩn", "0907700005", 100 },
                    { 9, "25 Nguyễn Văn Cừ, TP. Hồ Chí Minh", "Võ Thanh Hòa", "Bạc", "0907700006", 120 },
                    { 10, "26 Trần Hưng Đạo, TP. Hồ Chí Minh", "Đặng Bảo Khánh", "Bạc", "0907700007", 140 },
                    { 11, "27 Lê Văn Sỹ, TP. Hồ Chí Minh", "Bùi Phương Linh", "Bạc", "0907700008", 160 },
                    { 12, "28 Phan Xích Long, TP. Hồ Chí Minh", "Đỗ Nhật Minh", "Bạc", "0907700009", 180 },
                    { 13, "29 Nguyễn Thị Minh Khai, TP. Hồ Chí Minh", "Hồ Ngọc My", "Bạc", "0907700010", 200 },
                    { 14, "30 Nguyễn Văn Cừ, TP. Hồ Chí Minh", "Dương Anh Phúc", "Vàng", "0907700011", 220 },
                    { 15, "31 Trần Hưng Đạo, TP. Hồ Chí Minh", "Ngô Thanh Tâm", "Vàng", "0907700012", 240 }
                });

            migrationBuilder.InsertData(
                table: "Users",
                columns: new[] { "UserId", "FullName", "IsActive", "PasswordHash", "Role", "Username" },
                values: new object[,]
                {
                    { 1, "Nguyễn Minh An", true, "AQAAAAIAAYagAAAAEOKfHhFNuIkJp8E7fe1KvL8tCoL6553xpOAsSZvqRp9LZMmJtu/c6Rj3BqYTe0Z9fw==", "Admin", "admin" },
                    { 2, "Trần Ngọc Bích", true, "AQAAAAIAAYagAAAAENnwQADWNxcR6+6wA7v60ZmcBcU5ZcAjVtJ4leb6VzB9133p1Zj2fz+JxWGGFjyRYQ==", "Cashier", "cashier" },
                    { 3, "Lê Hoàng Châu", true, "AQAAAAIAAYagAAAAEFAsgReFOEIfIBJW9cFSYgbZXD4vRRkXU9281k6CakOCMQN3F4+qyOmi5d2nKjg6sg==", "Cashier", "cashier03" },
                    { 4, "Phạm Thùy Dương", true, "AQAAAAIAAYagAAAAEDuU1LZe2CJDzOfBl4N6Ik0yvz4pM6I05R8VmVZg3HJodB5sSGK0Aag0GT6f3Vhpog==", "Cashier", "cashier04" },
                    { 5, "Hoàng Gia Hân", true, "AQAAAAIAAYagAAAAEPvKI8c+uqO6W1HlB0kOO5rJ7jO3xwq322/lzPTGcMaDXK9qsFNmOa50WxKZ2GiBNg==", "Cashier", "cashier05" },
                    { 6, "Võ Thanh Hòa", true, "AQAAAAIAAYagAAAAEEPEM60kzRE7eQZAYmTRTkh4/bSMhFPFWT/U8CZy1tDsIGCqjTiGySIEmlvOesFLiA==", "Cashier", "cashier06" },
                    { 7, "Đặng Bảo Khánh", true, "AQAAAAIAAYagAAAAEM0vyxQW7WaYwSKKqsGSPORdyQdvhjKF2JO1gRs8qSJFZ+ugOlFxAjaBd61LyF5/Uw==", "Cashier", "cashier07" },
                    { 8, "Bùi Phương Linh", true, "AQAAAAIAAYagAAAAEFD7Tu4QsHNpruMb28obUFmo4SKbsXei1Io3rK8hNK94wMXtifdksDmLGJW7fuXNRQ==", "Cashier", "cashier08" },
                    { 9, "Đỗ Nhật Minh", true, "AQAAAAIAAYagAAAAEFE9jxNXwkwDOFaGLHyFD2u+WQ9wu3vETSQm4huGffJDOv9WmMnWpdNrLrOrgLh3ww==", "Cashier", "cashier09" },
                    { 10, "Hồ Ngọc My", true, "AQAAAAIAAYagAAAAEPYjE/KwMOHYD0VBceeXpIfL5hn0NJ26ZGGpJj+gbIxTkCGQHP++/0ZyrSrk82Ey0g==", "Cashier", "cashier10" },
                    { 11, "Dương Anh Phúc", true, "AQAAAAIAAYagAAAAEBRxNYxkL7yGfsAFtYNFeacb/3pKOB1yMkStLPXQc9qRCtI2tzo71CxoZCadcS1+DQ==", "Cashier", "cashier11" },
                    { 12, "Ngô Thanh Tâm", true, "AQAAAAIAAYagAAAAEKchY4Q4cOTZsqVJJYpWtAxaS9VUlg7JIkj4KPdVg8wZ47P3jJt7Eur08yyZXDpOcg==", "Cashier", "cashier12" },
                    { 13, "Đinh Minh Thư", true, "AQAAAAIAAYagAAAAEAhATVcjwXsB53FuRyi4HaQVv1jDf9Np4LBdNOi94bzbP9yUBpFyz1EpmD0MAJuWiA==", "Cashier", "cashier13" },
                    { 14, "Lý Quốc Tuấn", true, "AQAAAAIAAYagAAAAENBk0pQg0WUiuPS4e3mj5EMl0BnYg3Sq01OyAJm2vthfV/1yDmUqY3d1wjuc1B1FCw==", "Cashier", "cashier14" },
                    { 15, "Mai Hải Yến", true, "AQAAAAIAAYagAAAAENfFbgBvRCPP1+MUgMTDRq+NAWxRPXz7xqkkOWtnIPAaWmtDjxX3Igp0i/fZL4zKAQ==", "Cashier", "cashier15" }
                });

            migrationBuilder.InsertData(
                table: "Orders",
                columns: new[] { "OrderId", "CustomerId", "OrderCode", "OrderDate", "Status", "TotalAmount", "UserId" },
                values: new object[,]
                {
                    { 1, 1, "MG-DEMO-001", new DateTime(2026, 12, 1, 8, 0, 0, 0, DateTimeKind.Unspecified), "Paid", 12500m, 1 },
                    { 2, 2, "MG-DEMO-002", new DateTime(2026, 12, 2, 8, 0, 0, 0, DateTimeKind.Unspecified), "Paid", 24000m, 2 },
                    { 3, 3, "MG-DEMO-003", new DateTime(2026, 12, 3, 8, 0, 0, 0, DateTimeKind.Unspecified), "Paid", 28000m, 3 },
                    { 4, 4, "MG-DEMO-004", new DateTime(2026, 12, 4, 8, 0, 0, 0, DateTimeKind.Unspecified), "Paid", 43750m, 4 },
                    { 5, 5, "MG-DEMO-005", new DateTime(2026, 12, 5, 8, 0, 0, 0, DateTimeKind.Unspecified), "Paid", 44000m, 5 },
                    { 6, 6, "MG-DEMO-006", new DateTime(2026, 12, 6, 8, 0, 0, 0, DateTimeKind.Unspecified), "Paid", 54000m, 6 },
                    { 7, 7, "MG-DEMO-007", new DateTime(2026, 12, 7, 8, 0, 0, 0, DateTimeKind.Unspecified), "Paid", 45000m, 7 },
                    { 8, 8, "MG-DEMO-008", new DateTime(2026, 12, 8, 8, 0, 0, 0, DateTimeKind.Unspecified), "Paid", 60000m, 8 },
                    { 9, 9, "MG-DEMO-009", new DateTime(2026, 12, 9, 8, 0, 0, 0, DateTimeKind.Unspecified), "Paid", 42500m, 9 },
                    { 10, 10, "MG-DEMO-010", new DateTime(2026, 12, 10, 8, 0, 0, 0, DateTimeKind.Unspecified), "Paid", 41250m, 10 },
                    { 11, 11, "MG-DEMO-011", new DateTime(2026, 12, 11, 8, 0, 0, 0, DateTimeKind.Unspecified), "Paid", 40000m, 11 },
                    { 12, 12, "MG-DEMO-012", new DateTime(2026, 12, 12, 8, 0, 0, 0, DateTimeKind.Unspecified), "Paid", 75000m, 12 },
                    { 13, 13, "MG-DEMO-013", new DateTime(2026, 12, 13, 8, 0, 0, 0, DateTimeKind.Unspecified), "Paid", 99000m, 13 },
                    { 14, 14, "MG-DEMO-014", new DateTime(2026, 12, 14, 8, 0, 0, 0, DateTimeKind.Unspecified), "Paid", 16000m, 14 },
                    { 15, 15, "MG-DEMO-015", new DateTime(2026, 12, 15, 8, 0, 0, 0, DateTimeKind.Unspecified), "Paid", 105000m, 15 }
                });

            migrationBuilder.InsertData(
                table: "Products",
                columns: new[] { "ProductId", "Barcode", "CategoryId", "Price", "ProductName", "StockQuantity", "Unit" },
                values: new object[,]
                {
                    { 1, "MG000001", 1, 25000m, "Cải ngọt Mộc Garden", 20.5m, "kg" },
                    { 2, "MG000002", 2, 32000m, "Cà rốt Đà Lạt", 21.5m, "kg" },
                    { 3, "MG000003", 3, 28000m, "Cà chua Đà Lạt", 22.5m, "kg" },
                    { 4, "MG000004", 4, 35000m, "Cam sành", 23.5m, "kg" },
                    { 5, "MG000005", 5, 22000m, "Nấm bào ngư trắng", 24m, "hộp" },
                    { 6, "MG000006", 6, 18000m, "Rau mầm cải", 25m, "hộp" },
                    { 7, "MG000007", 7, 45000m, "Cải bó xôi hữu cơ", 26m, "bó" },
                    { 8, "MG000008", 8, 30000m, "Xà lách thủy canh", 27m, "bó" },
                    { 9, "MG000009", 9, 85000m, "Táo Gala", 28.5m, "kg" },
                    { 10, "MG000010", 10, 55000m, "Xoài cát", 29.5m, "kg" },
                    { 11, "MG000011", 11, 40000m, "Đậu cô ve", 30.5m, "kg" },
                    { 12, "MG000012", 12, 25000m, "Rau củ sơ chế nấu canh", 31m, "túi" },
                    { 13, "MG000013", 13, 99000m, "Combo rau củ gia đình", 32m, "túi" },
                    { 14, "MG000014", 14, 8000m, "Hành lá", 33m, "bó" },
                    { 15, "MG000015", 5, 35000m, "Nấm hương tươi", 34m, "hộp" }
                });

            migrationBuilder.InsertData(
                table: "OrderDetails",
                columns: new[] { "OrderDetailId", "OrderId", "ProductId", "Quantity", "Unit", "UnitPrice" },
                values: new object[,]
                {
                    { 1, 1, 1, 0.5m, "kg", 25000m },
                    { 2, 2, 2, 0.75m, "kg", 32000m },
                    { 3, 3, 3, 1m, "kg", 28000m },
                    { 4, 4, 4, 1.25m, "kg", 35000m },
                    { 5, 5, 5, 2m, "hộp", 22000m },
                    { 6, 6, 6, 3m, "hộp", 18000m },
                    { 7, 7, 7, 1m, "bó", 45000m },
                    { 8, 8, 8, 2m, "bó", 30000m },
                    { 9, 9, 9, 0.5m, "kg", 85000m },
                    { 10, 10, 10, 0.75m, "kg", 55000m },
                    { 11, 11, 11, 1m, "kg", 40000m },
                    { 12, 12, 12, 3m, "túi", 25000m },
                    { 13, 13, 13, 1m, "túi", 99000m },
                    { 14, 14, 14, 2m, "bó", 8000m },
                    { 15, 15, 15, 3m, "hộp", 35000m }
                });

            migrationBuilder.CreateIndex(
                name: "IX_Customers_PhoneNumber",
                table: "Customers",
                column: "PhoneNumber",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_OrderId",
                table: "OrderDetails",
                column: "OrderId");

            migrationBuilder.CreateIndex(
                name: "IX_OrderDetails_ProductId",
                table: "OrderDetails",
                column: "ProductId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_CustomerId",
                table: "Orders",
                column: "CustomerId");

            migrationBuilder.CreateIndex(
                name: "IX_Orders_OrderCode",
                table: "Orders",
                column: "OrderCode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Orders_UserId",
                table: "Orders",
                column: "UserId");

            migrationBuilder.CreateIndex(
                name: "IX_Products_Barcode",
                table: "Products",
                column: "Barcode",
                unique: true);

            migrationBuilder.CreateIndex(
                name: "IX_Products_CategoryId",
                table: "Products",
                column: "CategoryId");

            migrationBuilder.CreateIndex(
                name: "IX_Users_Username",
                table: "Users",
                column: "Username",
                unique: true);
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "OrderDetails");

            migrationBuilder.DropTable(
                name: "Orders");

            migrationBuilder.DropTable(
                name: "Products");

            migrationBuilder.DropTable(
                name: "Customers");

            migrationBuilder.DropTable(
                name: "Users");

            migrationBuilder.DropTable(
                name: "Categories");
        }
    }
}
