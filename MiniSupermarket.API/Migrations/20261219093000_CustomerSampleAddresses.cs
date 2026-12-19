using Microsoft.EntityFrameworkCore.Infrastructure;
using Microsoft.EntityFrameworkCore.Migrations;
using MiniSupermarket.API.Data;

namespace MiniSupermarket.API.Migrations;

[DbContext(typeof(SupermarketDbContext))]
[Migration("20261219093000_CustomerSampleAddresses")]
public class CustomerSampleAddresses : Migration
{
    protected override void Up(MigrationBuilder migrationBuilder) => Apply(migrationBuilder, false);
    protected override void Down(MigrationBuilder migrationBuilder) => Apply(migrationBuilder, true);

    // Địa chỉ minh họa. Không ghi đè địa chỉ khách hàng đã sửa.
    static void Apply(MigrationBuilder builder, bool rollback)
    {
        var source = rollback ? "NewAddress" : "OldAddress";
        var target = rollback ? "OldAddress" : "NewAddress";
        builder.Sql($"""
            UPDATE c SET Address = s.{target}
            FROM dbo.Customers c
            JOIN (VALUES
                (1, N'Nguyễn Văn A', '0901122334', NULL, N'15 Lê Lợi, Phường Bến Thành, Thành phố Hồ Chí Minh'),
                (2, N'Trần Thị B', '0918877665', NULL, N'16 Đồng Khởi, Phường Sài Gòn, Thành phố Hồ Chí Minh'),
                (3, N'Lê Văn C', '0983344556', NULL, N'17 Hai Bà Trưng, Phường Tân Định, Thành phố Hồ Chí Minh'),
                (4, N'Nguyễn Minh An', '0907700001', N'20 Nguyễn Văn Cừ, TP. Hồ Chí Minh', N'20 Nguyễn Văn Cừ, Phường Chợ Quán, Thành phố Hồ Chí Minh'),
                (5, N'Trần Ngọc Bích', '0907700002', N'21 Trần Hưng Đạo, TP. Hồ Chí Minh', N'21 Trần Hưng Đạo, Phường Bến Thành, Thành phố Hồ Chí Minh'),
                (6, N'Lê Hoàng Châu', '0907700003', N'22 Lê Văn Sỹ, TP. Hồ Chí Minh', N'22 Lê Văn Sỹ, Phường Nhiêu Lộc, Thành phố Hồ Chí Minh'),
                (7, N'Phạm Thùy Dương', '0907700004', N'23 Phan Xích Long, TP. Hồ Chí Minh', N'23 Phan Xích Long, Phường Cầu Kiệu, Thành phố Hồ Chí Minh'),
                (8, N'Hoàng Gia Hân', '0907700005', N'24 Nguyễn Thị Minh Khai, TP. Hồ Chí Minh', N'24 Nguyễn Thị Minh Khai, Phường Sài Gòn, Thành phố Hồ Chí Minh'),
                (9, N'Võ Thanh Hòa', '0907700006', N'25 Nguyễn Văn Cừ, TP. Hồ Chí Minh', N'25 Nguyễn Văn Cừ, Phường Chợ Quán, Thành phố Hồ Chí Minh'),
                (10, N'Đặng Bảo Khánh', '0907700007', N'26 Trần Hưng Đạo, TP. Hồ Chí Minh', N'26 Trần Hưng Đạo, Phường Bến Thành, Thành phố Hồ Chí Minh'),
                (11, N'Bùi Phương Linh', '0907700008', N'27 Lê Văn Sỹ, TP. Hồ Chí Minh', N'27 Lê Văn Sỹ, Phường Nhiêu Lộc, Thành phố Hồ Chí Minh'),
                (12, N'Đỗ Nhật Minh', '0907700009', N'28 Phan Xích Long, TP. Hồ Chí Minh', N'28 Phan Xích Long, Phường Cầu Kiệu, Thành phố Hồ Chí Minh'),
                (13, N'Hồ Ngọc My', '0907700010', N'29 Nguyễn Thị Minh Khai, TP. Hồ Chí Minh', N'29 Nguyễn Thị Minh Khai, Phường Sài Gòn, Thành phố Hồ Chí Minh'),
                (14, N'Dương Anh Phúc', '0907700011', N'30 Nguyễn Văn Cừ, TP. Hồ Chí Minh', N'30 Nguyễn Văn Cừ, Phường Chợ Quán, Thành phố Hồ Chí Minh'),
                (15, N'Ngô Thanh Tâm', '0907700012', N'31 Trần Hưng Đạo, TP. Hồ Chí Minh', N'31 Trần Hưng Đạo, Phường Bến Thành, Thành phố Hồ Chí Minh')
            ) s(Id, FullName, Phone, OldAddress, NewAddress)
                ON c.CustomerId = s.Id AND c.CustomerName = s.FullName AND c.PhoneNumber = s.Phone
            WHERE c.Address = s.{source} OR (c.Address IS NULL AND s.{source} IS NULL);
            """);
    }
}
