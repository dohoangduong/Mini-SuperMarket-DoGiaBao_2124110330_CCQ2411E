using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/customers
    [ApiController]
    [Authorize(Roles = "Admin,Cashier")]
    public class CustomersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        // Tiêm DbContext thông qua Constructor Injection
        public CustomersController(SupermarketDbContext context)
        {
            _context = context;
        }

        // 1. READ: Lấy toàn bộ danh sách khách hàng từ SQL Server (GET /api/customers)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var list = await _context.Customers.AsNoTracking().ToListAsync();
            return Ok(list);
        }

        // 2. READ: Lấy chi tiết một khách hàng theo ID (GET /api/customers/{id})
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng!" });
            }

            return Ok(customer);
        }

        // GET /api/customers/phone/{phone}: POS tra cứu khách hàng thân thiết theo SĐT
        [HttpGet("phone/{phone}")]
        public async Task<IActionResult> GetByPhone(string phone)
        {
            var customer = await _context.Customers.AsNoTracking()
                .FirstOrDefaultAsync(c => c.PhoneNumber == phone.Trim());
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng với số điện thoại này!" });
            }

            return Ok(customer);
        }

        // 3. SEARCH: Tìm kiếm khách hàng theo Tên hoặc Số điện thoại (GET /api/customers/search?keyword=...)
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập tên hoặc số điện thoại cần tìm!" });
            }

            var result = await _context.Customers
                .AsNoTracking()
                .Where(c => c.CustomerName.Contains(keyword)
                         || c.PhoneNumber.Contains(keyword))
                .ToListAsync();

            return Ok(result);
        }

        // 4. CREATE: Thêm mới khách hàng vào SQL Server (POST /api/customers)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] Customer newCustomer)
        {
            if (string.IsNullOrWhiteSpace(newCustomer.CustomerName) || string.IsNullOrWhiteSpace(newCustomer.PhoneNumber))
            {
                return BadRequest(new { message = "Tên khách hàng và số điện thoại không được để trống!" });
            }

            // Kiểm tra trùng số điện thoại
            if (await _context.Customers.AnyAsync(c => c.PhoneNumber == newCustomer.PhoneNumber))
            {
                return Conflict(new { message = "Số điện thoại này đã tồn tại trong hệ thống!" });
            }

            if (string.IsNullOrWhiteSpace(newCustomer.MembershipRank))
            {
                newCustomer.MembershipRank = "Chuẩn";
            }

            _context.Customers.Add(newCustomer);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newCustomer.CustomerId }, newCustomer);
        }

        // 5. UPDATE: Cập nhật thông tin khách hàng trong SQL Server (PUT /api/customers/{id})
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] Customer updateCustomer)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần sửa!" });
            }

            customer.CustomerName = updateCustomer.CustomerName;
            customer.PhoneNumber = updateCustomer.PhoneNumber;
            customer.Address = updateCustomer.Address;
            customer.RewardPoints = updateCustomer.RewardPoints;
            customer.MembershipRank = updateCustomer.MembershipRank;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE: Chỉ tài khoản có Role = Admin mới được phép xóa khách hàng
        [HttpDelete("{id}")]
        [Authorize(Roles = "Admin")]
        public async Task<IActionResult> Delete(int id)
        {
            var customer = await _context.Customers.FindAsync(id);
            if (customer == null)
            {
                return NotFound(new { message = "Không tìm thấy khách hàng cần xóa!" });
            }

            _context.Customers.Remove(customer);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }
}
