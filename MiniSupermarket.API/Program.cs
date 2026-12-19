using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.IdentityModel.Tokens;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using Microsoft.OpenApi.Models;
using System.Text;

var seedRequested = args.Contains("--seed-data");
var lesson4 = args.Contains("--seed-buoi4");
var migrateOnly = args.Contains("--migrate");
var builder = WebApplication.CreateBuilder(args.Where(a => a is not ("--seed-data" or "--seed-buoi4" or "--migrate")).ToArray());

// Kết nối cơ sở dữ liệu SQL Server cho Tiệm Rau củ quả sạch Mộc Garden.
var connectionString = builder.Configuration.GetConnectionString("DefaultConnection")
    ?? throw new InvalidOperationException("Chưa cấu hình ConnectionStrings:DefaultConnection.");
builder.Services.AddDbContext<SupermarketDbContext>(options =>
    options.UseSqlServer(connectionString));

// Cấu hình dịch vụ xác thực JWT Bearer
var jwtSecret = builder.Configuration["JwtSettings:Secret"];
if (string.IsNullOrWhiteSpace(jwtSecret))
{
    jwtSecret = Convert.ToBase64String(System.Security.Cryptography.RandomNumberGenerator.GetBytes(32));
    builder.Configuration["JwtSettings:Secret"] = jwtSecret;
}

builder.Services.AddAuthentication(options => {
    options.DefaultAuthenticateScheme = JwtBearerDefaults.AuthenticationScheme;
    options.DefaultChallengeScheme = JwtBearerDefaults.AuthenticationScheme;
})
.AddJwtBearer(options => {
    options.TokenValidationParameters = new TokenValidationParameters {
        ValidateIssuerSigningKey = true,
        IssuerSigningKey = new SymmetricSecurityKey(Encoding.ASCII.GetBytes(jwtSecret)),
        ValidateIssuer = false,
        ValidateAudience = false
    };
    options.Events = new JwtBearerEvents
    {
        OnTokenValidated = async ctx =>
        {
            var db = ctx.HttpContext.RequestServices.GetRequiredService<SupermarketDbContext>();
            var username = ctx.Principal?.Identity?.Name;
            // Tên đăng nhập có thể được đổi và cấp lại cho một nhân viên khác.
            var id = ctx.Principal?.FindFirst(System.Security.Claims.ClaimTypes.NameIdentifier)?.Value;
            if (!int.TryParse(id, out var userId)) { ctx.Fail("Phiên không hợp lệ."); return; }
            var role = await db.Users.Where(u => u.UserId == userId && u.Username == username && u.IsActive)
                .Select(u => u.Role).SingleOrDefaultAsync();
            if (role == null || ctx.Principal?.IsInRole(role) != true) ctx.Fail("Phiên không hợp lệ.");
        }
    };
});

// Thêm Controllers và dịch vụ Swagger Gen
builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // Bắt buộc phải có dòng này

// Bổ sung nút Authorize trên Swagger để gửi Token khi kiểm chứng phân quyền
builder.Services.ConfigureSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.ApiKey,
        In = ParameterLocation.Header,
        Description = "Nhập Token theo định dạng: Bearer eyJhbGciOi..."
    });

    // Đính kèm Header Authorization khi thực hiện các yêu cầu từ Swagger
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// Chạy có chủ đích, không tự thêm lại dữ liệu mỗi lần mở API.
if (seedRequested || lesson4 || migrateOnly)
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<SupermarketDbContext>();
    await db.Database.MigrateAsync();
    if (migrateOnly) return;
    if (seedRequested) await MocGardenSeeder.SeedAsync(db);
    if (lesson4) await Lesson4Accounts.SeedAsync(db);
    Console.WriteLine($"Mộc Garden seed hoàn tất: Users={await db.Users.CountAsync()}, Categories={await db.Categories.CountAsync()}, Products={await db.Products.CountAsync()}, Customers={await db.Customers.CountAsync()}, Orders={await db.Orders.CountAsync()}, OrderDetails={await db.OrderDetails.CountAsync()}");
    return;
}

// Cấu hình sử dụng Swagger ở môi trường phát triển
if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI(); // Bắt buộc phải có dòng này để bật giao diện web
    app.MapGet("/", () => Results.Redirect("/swagger"))
        .ExcludeFromDescription();
}

app.UseHttpsRedirection();
// Bắt buộc gọi UseAuthentication trước UseAuthorization
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();
app.Run();
