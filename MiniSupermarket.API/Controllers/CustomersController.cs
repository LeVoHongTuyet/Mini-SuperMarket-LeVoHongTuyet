using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        public CustomersController(SupermarketDbContext context)
        {
            _context = context;
        }

        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            return Ok(await _context.Customers.AsNoTracking()
                .OrderBy(c => c.CustomerId).ToListAsync());
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            return Ok(customer);
        }

        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
                return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!" });

            keyword = keyword.Trim();
            var result = await _context.Customers.AsNoTracking()
                .Where(c => c.CustomerName.Contains(keyword) || c.PhoneNumber.Contains(keyword))
                .OrderBy(c => c.CustomerId).ToListAsync();
            return Ok(result);
        }

        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer newCustomer)
        {
            var phone = newCustomer.PhoneNumber.Trim();
            if (await _context.Customers.AnyAsync(c => c.PhoneNumber == phone))
                return DuplicatePhone();

            var customer = new Customer
            {
                CustomerName = newCustomer.CustomerName.Trim(),
                PhoneNumber = phone,
                Address = newCustomer.Address?.Trim(),
                RewardPoints = newCustomer.RewardPoints,
                MembershipRank = newCustomer.MembershipRank.Trim()
            };
            _context.Customers.Add(customer);
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (IsDuplicatePhone(ex))
            {
                return DuplicatePhone();
            }
            return CreatedAtAction(nameof(GetById), new { id = customer.CustomerId }, customer);
        }

        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer updateCustomer)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });

            var phone = updateCustomer.PhoneNumber.Trim();
            if (await _context.Customers.AnyAsync(c => c.CustomerId != id && c.PhoneNumber == phone))
                return DuplicatePhone();

            customer.CustomerName = updateCustomer.CustomerName.Trim();
            customer.PhoneNumber = phone;
            customer.Address = updateCustomer.Address?.Trim();
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = updateCustomer.MembershipRank.Trim();
            try
            {
                await _context.SaveChangesAsync();
            }
            catch (DbUpdateException ex) when (IsDuplicatePhone(ex))
            {
                return DuplicatePhone();
            }
            return NoContent();
        }

        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });

            if (await _context.Orders.AnyAsync(o => o.CustomerId == id))
                return Conflict(new { message = "Khách hàng đã có hóa đơn, không thể xóa!" });

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return NoContent();
        }

        private ConflictObjectResult DuplicatePhone() =>
            Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });

        private static bool IsDuplicatePhone(DbUpdateException ex) =>
            ex.InnerException is SqlException { Number: 2601 or 2627 };
    }
}
