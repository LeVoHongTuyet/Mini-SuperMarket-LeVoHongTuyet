using System.Data;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/orders"), Authorize]
public class OrdersController(SupermarketDbContext db) : ControllerBase
{
    public record Item(int ProductId, int Quantity, decimal UnitPrice);
    public record Sale(string CustomerPhone, decimal CashReceived, List<Item> Items);

    [Authorize(Roles = "Admin,Cashier"), HttpPost("checkout")]
    public async Task<IActionResult> Checkout(Sale sale)
    {
        if (sale.Items.Count == 0 || sale.Items.Any(i => i == null || i.Quantity <= 0) ||
            sale.Items.Select(i => i.ProductId).Distinct().Count() != sale.Items.Count)
            return BadRequest("Giỏ hàng không hợp lệ.");

        await using var tx = await db.Database.BeginTransactionAsync(IsolationLevel.Serializable);
        var phone = sale.CustomerPhone.Trim();
        bool guest = phone.Length == 0;
        if (guest) phone = "0000000000";
        var customer = await db.Customers.SingleOrDefaultAsync(c => c.PhoneNumber == phone);
        if (customer == null && !guest) return BadRequest("Không tìm thấy khách hàng.");
        if (guest && customer != null && customer.CustomerName != "Khách vãng lai")
            return Conflict("Số khách vãng lai đã được sử dụng.");
        customer ??= new Customer { CustomerName = "Khách vãng lai", PhoneNumber = phone };
        var order = new Order
        {
            OrderCode = ("MG-" + Guid.NewGuid().ToString("N"))[..25],
            OrderDate = DateTime.Now, Customer = customer,
            UserId = await db.Users.Where(u => u.Username == User.Identity!.Name).Select(u => u.UserId).SingleAsync()
        };
        var ids = sale.Items.Select(i => i.ProductId).ToArray();
        var products = await db.Products.Where(p => ids.Contains(p.ProductId)).ToDictionaryAsync(p => p.ProductId);
        foreach (var item in sale.Items)
        {
            if (!products.TryGetValue(item.ProductId, out var p) || item.UnitPrice != p.Price)
                return Conflict("Sản phẩm hoặc giá đã thay đổi. Vui lòng quét lại.");
            if (p.StockQuantity < item.Quantity) return Conflict($"Không đủ tồn kho cho {p.ProductName}.");
            p.StockQuantity -= item.Quantity;
            order.Details.Add(new OrderDetail { ProductId = p.ProductId, Quantity = item.Quantity,
                UnitPrice = p.Price, Unit = p.Unit });
            order.TotalAmount += item.Quantity * p.Price;
        }
        if (order.TotalAmount > 9999999999999999.99m) return BadRequest("Tổng tiền vượt giới hạn hóa đơn.");
        if (sale.CashReceived < order.TotalAmount) return BadRequest("Khách chưa đưa đủ tiền.");
        if (!guest && phone != "0000000000")
            customer.RewardPoints = (int)Math.Min(1000000m, customer.RewardPoints + decimal.Floor(order.TotalAmount / 10000m));
        db.Orders.Add(order);
        await db.SaveChangesAsync();
        await tx.CommitAsync();
        return Ok(new { order.OrderCode, order.TotalAmount });
    }

    [Authorize(Roles = "Admin"), HttpGet("report")]
    public async Task<IActionResult> Report([FromQuery] DateTime date)
    {
        var start = date.Date;
        var end = start.AddDays(1);
        var orders = db.Orders.Where(o => o.Status == "Paid" && o.OrderDate >= start && o.OrderDate < end);
        var totals = await orders.GroupBy(o => o.Status)
            .Select(g => new { Count = g.Count(), Revenue = g.Sum(o => o.TotalAmount) }).SingleOrDefaultAsync();
        var best = await orders.SelectMany(o => o.Details)
            .GroupBy(d => new { d.ProductId, d.Product!.ProductName })
            .OrderByDescending(g => g.Sum(d => d.Quantity)).ThenBy(g => g.Key.ProductId)
            .Select(g => g.Key.ProductName).FirstOrDefaultAsync();
        return Ok(new { TotalOrders = totals?.Count ?? 0, TotalRevenue = totals?.Revenue ?? 0, BestSeller = best ?? "—" });
    }
}
