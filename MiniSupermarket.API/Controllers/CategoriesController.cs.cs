using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class CategoriesController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public CategoriesController(SupermarketDbContext context)
        {
            _context = context;
        }

        // Lấy danh sách nhóm hàng của Mộc Garden từ SQL Server.
        [Authorize(Roles = "Admin,Warehouse")]
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var categories = await _context.Categories.AsNoTracking()
                .OrderBy(c => c.CategoryId)
                .ToListAsync();
            return Ok(categories);
        }

        [Authorize(Roles = "Admin,Warehouse")]
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng trong CSDL!" });
            }
            return Ok(category);
        }

        [Authorize(Roles = "Admin,Warehouse")]
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập từ khóa!" });
            }

            var result = await _context.Categories.AsNoTracking()
                .Where(c => c.CategoryName.Contains(keyword))
                .OrderBy(c => c.CategoryId)
                .ToListAsync();
            return Ok(result);
        }

        [Authorize(Roles = "Admin")]
        [HttpGet("admin-dashboard")]
        public IActionResult GetAdminDashboard()
        {
            return Ok(new { message = "Chào mừng Admin! Bạn có toàn quyền quản trị Mộc Garden." });
        }

        [Authorize(Roles = "Admin,Cashier")]
        [HttpGet("staff-pos")]
        public IActionResult GetStaffPos()
        {
            return Ok(new { message = "Màn hình POS Thu ngân Mộc Garden sẵn sàng phục vụ bán hàng." });
        }

        [Authorize(Roles = "Admin,Warehouse")]
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Category newCat)
        {
            // SQL Server tự sinh ID, không sử dụng ID do Client gửi lên.
            var category = new Category
            {
                CategoryName = newCat.CategoryName,
                Description = newCat.Description
            };
            _context.Categories.Add(category);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = category.CategoryId }, category);
        }

        [Authorize(Roles = "Admin,Warehouse")]
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Category updateCat)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần sửa!" });
            }

            category.CategoryName = updateCat.CategoryName;
            category.Description = updateCat.Description;
            await _context.SaveChangesAsync();
            return NoContent();
        }

        [Authorize(Roles = "Admin,Warehouse")]
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var category = await _context.Categories.FindAsync(id);
            if (category == null)
            {
                return NotFound(new { message = "Không tìm thấy nhóm hàng cần xóa!" });
            }

            if (await _context.Products.AnyAsync(p => p.CategoryId == id))
            {
                return Conflict(new { message = "Nhóm hàng đang có sản phẩm, không thể xóa!" });
            }

            _context.Categories.Remove(category);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
