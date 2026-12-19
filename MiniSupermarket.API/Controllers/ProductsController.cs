using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController]
[Route("api/[controller]")]
[Authorize(Roles = "Admin,Cashier,Warehouse")]
public class ProductsController(SupermarketDbContext context) : ControllerBase
{
    private IQueryable<Product> ReadProducts() => context.Products.AsNoTracking().Include(p => p.Category);

    private static ProductResponse ToResponse(Product p) => new(
        p.ProductId, p.Barcode, p.ProductName, p.Price, p.StockQuantity,
        p.Unit, p.CategoryId, p.Category?.CategoryName ?? string.Empty);

    [Authorize(Roles = "Admin,Warehouse")]
    [HttpGet]
    [HttpGet("search")]
    public async Task<IActionResult> GetAll([FromQuery] string? keyword, [FromQuery] int? categoryId)
    {
        var query = ReadProducts();
        if (!string.IsNullOrWhiteSpace(keyword))
        {
            keyword = keyword.Trim();
            query = query.Where(p => p.ProductName.Contains(keyword) || p.Barcode.Contains(keyword));
        }
        if (categoryId.HasValue) query = query.Where(p => p.CategoryId == categoryId.Value);
        var products = await query.OrderBy(p => p.ProductId).ToListAsync();
        return Ok(products.Select(ToResponse));
    }

    [Authorize(Roles = "Admin,Warehouse")]
    [HttpGet("{id:int}")]
    public async Task<IActionResult> GetById(int id)
    {
        var product = await ReadProducts().SingleOrDefaultAsync(p => p.ProductId == id);
        return product == null ? NotFound(new { message = "Không tìm thấy sản phẩm!" }) : Ok(ToResponse(product));
    }

    [Authorize(Roles = "Admin,Cashier")]
    [HttpGet("pos")]
    public async Task<IActionResult> PosCatalog() => Ok(await context.Products.AsNoTracking()
        .Where(p => p.StockQuantity >= 1)
        .OrderBy(p => p.ProductName)
        .Select(p => new { p.Barcode, p.ProductName, p.Price, p.Unit, p.CategoryId,
            CategoryName = p.Category!.CategoryName })
        .ToListAsync());

    [HttpGet("barcode/{barcode}")]
    public async Task<IActionResult> GetByBarcode(string barcode)
    {
        var product = await ReadProducts().SingleOrDefaultAsync(p => p.Barcode == barcode.Trim());
        return product == null ? NotFound(new { message = "Không tìm thấy mã vạch!" }) : Ok(ToResponse(product));
    }

    private async Task<IActionResult?> ValidateProduct(ProductRequest request, int? id = null)
    {
        if (decimal.Round(request.Price, 2) != request.Price || decimal.Round(request.StockQuantity, 3) != request.StockQuantity)
            return BadRequest(new { message = "Giá tối đa 2 chữ số thập phân, tồn kho tối đa 3 chữ số thập phân!" });
        if (!await context.Categories.AnyAsync(c => c.CategoryId == request.CategoryId))
            return BadRequest(new { message = "Nhóm hàng không tồn tại!" });
        if (await context.Products.AnyAsync(p => p.Barcode == request.Barcode.Trim() && (!id.HasValue || p.ProductId != id.Value)))
            return Conflict(new { message = "Mã vạch đã tồn tại!" });
        return null;
    }

    private static void Assign(Product product, ProductRequest request)
    {
        product.Barcode = request.Barcode.Trim();
        product.ProductName = request.ProductName.Trim();
        product.Price = request.Price;
        product.StockQuantity = request.StockQuantity;
        product.Unit = request.Unit;
        product.CategoryId = request.CategoryId;
    }

    private async Task<IActionResult?> Save()
    {
        try { await context.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 2601 or 2627 })
        { return Conflict(new { message = "Mã vạch đã tồn tại!" }); }
        catch (DbUpdateException ex) when (ex.InnerException is SqlException { Number: 547 })
        { return Conflict(new { message = "Nhóm hàng đã thay đổi, vui lòng tải lại danh sách!" }); }
        return null;
    }

    [Authorize(Roles = "Admin,Warehouse")]
    [HttpPost]
    public async Task<IActionResult> Create(ProductRequest request)
    {
        var error = await ValidateProduct(request);
        if (error != null) return error;
        var product = new Product();
        Assign(product, request);
        context.Products.Add(product);
        error = await Save();
        if (error != null) return error;
        await context.Entry(product).Reference(p => p.Category).LoadAsync();
        return CreatedAtAction(nameof(GetById), new { id = product.ProductId }, ToResponse(product));
    }

    [Authorize(Roles = "Admin,Warehouse")]
    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, ProductRequest request)
    {
        var product = await context.Products.FindAsync(id);
        if (product == null) return NotFound(new { message = "Không tìm thấy sản phẩm cần sửa!" });
        var error = await ValidateProduct(request, id);
        if (error != null) return error;
        Assign(product, request);
        return await Save() ?? NoContent();
    }

    [HttpDelete("{id:int}")]
    [Authorize(Roles = "Admin,Warehouse")]
    public async Task<IActionResult> Delete(int id)
    {
        var product = await context.Products.FindAsync(id);
        if (product == null) return NotFound(new { message = "Không tìm thấy sản phẩm cần xóa!" });
        if (await context.OrderDetails.AnyAsync(d => d.ProductId == id))
            return Conflict(new { message = "Sản phẩm đã có trong hóa đơn, không thể xóa!" });
        context.Products.Remove(product);
        return await Save() ?? NoContent();
    }
}

public class ProductRequest
{
    [Required, StringLength(50)]
    public string Barcode { get; set; } = string.Empty;
    [Required, StringLength(150)]
    public string ProductName { get; set; } = string.Empty;
    [Range(typeof(decimal), "0", "9999999999999999.99")]
    public decimal Price { get; set; }
    [Range(typeof(decimal), "0", "999999999999999.999")]
    public decimal StockQuantity { get; set; }
    [Required, RegularExpression("^(kg|g|bó|hộp|túi|quả)$")]
    public string Unit { get; set; } = "kg";
    [Range(1, int.MaxValue)]
    public int CategoryId { get; set; }
}

public record ProductResponse(int ProductId, string Barcode, string ProductName, decimal Price,
    decimal StockQuantity, string Unit, int CategoryId, string CategoryName);
