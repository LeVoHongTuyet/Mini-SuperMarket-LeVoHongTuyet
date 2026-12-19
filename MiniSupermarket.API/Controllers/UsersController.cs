using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using Employee = MiniSupermarket.API.Models.User;

namespace MiniSupermarket.API.Controllers;

[ApiController, Route("api/users"), Authorize(Roles = "Admin")]
public class UsersController(SupermarketDbContext db) : ControllerBase
{
    public record CreateUser(string Username, string FullName, string Password, string Role);
    public record UpdateUser(string Username, string FullName, string Role);
    public record NewPassword(string Password);

    static bool ValidProfile(string username, string fullName, string role) =>
        !string.IsNullOrWhiteSpace(username) && username.Length <= 50 &&
        !string.IsNullOrWhiteSpace(fullName) && fullName.Length <= 100 &&
        role is "Admin" or "Warehouse" or "Cashier";

    [HttpGet]
    public async Task<IActionResult> List() => Ok(await db.Users.OrderBy(u => u.Username)
        .Select(u => new { u.UserId, u.Username, u.FullName, u.Role, u.IsActive }).ToListAsync());

    [HttpPost]
    public async Task<IActionResult> Add(CreateUser input)
    {
        if (!ValidProfile(input.Username, input.FullName, input.Role) || string.IsNullOrWhiteSpace(input.Password))
            return BadRequest("Thông tin nhân viên không hợp lệ.");
        var user = new Employee { Username = input.Username.Trim(), FullName = input.FullName.Trim(), Role = input.Role };
        if (await db.Users.AnyAsync(u => u.Username == user.Username))
            return Conflict("Tên đăng nhập đã tồn tại.");
        user.PasswordHash = new PasswordHasher<Employee>().HashPassword(user, input.Password);
        db.Users.Add(user);
        return await SaveProfile();
    }

    [HttpPut("{id:int}")]
    public async Task<IActionResult> Update(int id, UpdateUser input)
    {
        if (!ValidProfile(input.Username, input.FullName, input.Role))
            return BadRequest("Thông tin nhân viên không hợp lệ.");
        var user = await db.Users.FindAsync(id);
        if (user == null) return NotFound("Tài khoản không còn tồn tại.");
        var username = input.Username.Trim();
        if (user.Username == User.Identity?.Name && (user.Username != username || user.Role != input.Role))
            return BadRequest("Không thể tự đổi tên đăng nhập hoặc vai trò trong phiên hiện tại.");
        if (await db.Users.AnyAsync(u => u.UserId != id && u.Username == username))
            return Conflict("Tên đăng nhập đã tồn tại.");
        user.Username = username;
        user.FullName = input.FullName.Trim();
        user.Role = input.Role;
        return await SaveProfile();
    }

    async Task<IActionResult> SaveProfile()
    {
        try { await db.SaveChangesAsync(); }
        catch (DbUpdateException ex) when (ex.InnerException is Microsoft.Data.SqlClient.SqlException { Number: 2601 or 2627 })
        {
            return Conflict("Tên đăng nhập đã tồn tại.");
        }
        return NoContent();
    }

    [HttpPut("{id:int}/password")]
    public async Task<IActionResult> Reset(int id, NewPassword input)
    {
        if (string.IsNullOrWhiteSpace(input.Password)) return BadRequest("Nhập mật khẩu mới.");
        var user = await db.Users.FindAsync(id);
        if (user == null) return NotFound();
        user.PasswordHash = new PasswordHasher<Employee>().HashPassword(user, input.Password);
        await db.SaveChangesAsync();
        return NoContent();
    }

    [HttpPut("{id:int}/active")]
    public async Task<IActionResult> SetActive(int id, [FromBody] bool active)
    {
        var user = await db.Users.FindAsync(id);
        if (user == null) return NotFound();
        if (user.Username == User.Identity?.Name) return BadRequest("Không thể tự khóa tài khoản.");
        user.IsActive = active;
        await db.SaveChangesAsync();
        return NoContent();
    }
}
