using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using MiniSupermarket.API.Data;
using MiniSupermarket.API.Models;
using System.ComponentModel.DataAnnotations;

namespace MiniSupermarket.API.Controllers
{
    [Route("api/[controller]")] // Định tuyến cơ sở: /api/users
    [ApiController]
    [Authorize(Roles = "Admin")] // Chỉ Admin mới được phép quản lý người dùng
    public class UsersController : ControllerBase
    {
        private readonly SupermarketDbContext _context;

        // Tiêm DbContext thông qua Constructor Injection
        public UsersController(SupermarketDbContext context)
        {
            _context = context;
        }

        private static UserResponseDto ToDto(User user) => new()
        {
            UserId = user.UserId,
            Username = user.Username,
            FullName = user.FullName,
            Role = user.Role,
            IsActive = user.IsActive
        };

        private static bool IsValidRole(string role) =>
            role == "Admin" || role == "Cashier" || role == "Warehouse";

        // PUT /api/users/{id}/reset-password: đặt lại mật khẩu về 123456
        [HttpPut("{id}/reset-password")]
        public async Task<IActionResult> ResetPassword(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy người dùng!" });
            }

            user.Password = "123456";
            await _context.SaveChangesAsync();
            return Ok(new { message = "Đã đặt lại mật khẩu về 123456!" });
        }

        // PUT /api/users/{id}/toggle-lock: đảo trạng thái khóa/mở khóa
        [HttpPut("{id}/toggle-lock")]
        public async Task<IActionResult> ToggleLock(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy người dùng!" });
            }

            if (user.Username.Equals(User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Không thể tự khóa tài khoản của chính mình!" });
            }

            user.IsActive = !user.IsActive;
            await _context.SaveChangesAsync();
            return Ok(new { message = user.IsActive ? "Đã mở khóa tài khoản!" : "Đã khóa tài khoản!", isActive = user.IsActive });
        }

        // 1. READ: Lấy toàn bộ danh sách người dùng từ SQL Server (GET /api/users)
        [HttpGet]
        public async Task<IActionResult> GetAll()
        {
            var result = await _context.Users
                .AsNoTracking()
                .Select(u => new UserResponseDto
                {
                    UserId = u.UserId,
                    Username = u.Username,
                    FullName = u.FullName,
                    Role = u.Role,
                    IsActive = u.IsActive
                })
                .ToListAsync();

            return Ok(result);
        }

        // 2. READ: Lấy chi tiết một người dùng theo ID (GET /api/users/{id})
        [HttpGet("{id}")]
        public async Task<IActionResult> GetById(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy người dùng!" });
            }

            return Ok(ToDto(user));
        }

        // 3. SEARCH: Tìm kiếm người dùng theo Username hoặc FullName (GET /api/users/search?keyword=...)
        [HttpGet("search")]
        public async Task<IActionResult> Search([FromQuery] string? keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword))
            {
                return BadRequest(new { message = "Vui lòng nhập từ khóa tìm kiếm!" });
            }

            var result = await _context.Users
                .AsNoTracking()
                .Where(u => u.Username.Contains(keyword)
                         || u.FullName.Contains(keyword))
                .Select(u => new UserResponseDto
                {
                    UserId = u.UserId,
                    Username = u.Username,
                    FullName = u.FullName,
                    Role = u.Role,
                    IsActive = u.IsActive
                })
                .ToListAsync();

            return Ok(result);
        }

        // 4. CREATE: Tạo mới người dùng trong SQL Server (POST /api/users)
        [HttpPost]
        public async Task<IActionResult> Create([FromBody] User newUser)
        {
            if (!IsValidRole(newUser.Role))
            {
                return BadRequest(new { message = "Vai trò chỉ được phép là Admin, Cashier hoặc Warehouse!" });
            }

            var normalizedUsername = newUser.Username.Trim().ToLower();
            if (await _context.Users.AnyAsync(u => u.Username.ToLower() == normalizedUsername))
            {
                return Conflict(new { message = "Tên đăng nhập này đã tồn tại!" });
            }

            _context.Users.Add(newUser);
            await _context.SaveChangesAsync();

            return CreatedAtAction(nameof(GetById), new { id = newUser.UserId }, ToDto(newUser));
        }

        // 5. UPDATE: Cập nhật thông tin người dùng trong SQL Server (PUT /api/users/{id})
        [HttpPut("{id}")]
        public async Task<IActionResult> Update(int id, [FromBody] UpdateUserDto dto)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy người dùng cần sửa!" });
            }

            if (!IsValidRole(dto.Role))
            {
                return BadRequest(new { message = "Vai trò chỉ được phép là Admin, Cashier hoặc Warehouse!" });
            }

            if (!string.IsNullOrWhiteSpace(dto.Password))
            {
                if (dto.Password.Length < 6)
                {
                    return BadRequest(new { message = "Mật khẩu phải từ 6 ký tự trở lên!" });
                }

                user.Password = dto.Password;
            }

            user.FullName = dto.FullName;
            user.Role = dto.Role;
            user.IsActive = dto.IsActive;

            await _context.SaveChangesAsync();
            return NoContent();
        }

        // 6. DELETE: Xóa người dùng theo ID khỏi SQL Server (DELETE /api/users/{id})
        [HttpDelete("{id}")]
        public async Task<IActionResult> Delete(int id)
        {
            var user = await _context.Users.FindAsync(id);
            if (user == null)
            {
                return NotFound(new { message = "Không tìm thấy người dùng cần xóa!" });
            }

            if (user.Username.Equals("admin", StringComparison.OrdinalIgnoreCase)
                || user.Username.Equals(User.Identity?.Name, StringComparison.OrdinalIgnoreCase))
            {
                return BadRequest(new { message = "Không thể xóa tài khoản quản trị mặc định hoặc tài khoản đang đăng nhập!" });
            }

            _context.Users.Remove(user);
            await _context.SaveChangesAsync();
            return NoContent();
        }
    }

    // DTO trả về thông tin người dùng (ẩn Password)
    public class UserResponseDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = string.Empty;
        public bool IsActive { get; set; }
    }

    // DTO cập nhật thông tin người dùng (Password tùy chọn)
    public class UpdateUserDto
    {
        [Required(ErrorMessage = "Họ và tên không được để trống!")]
        [StringLength(100, MinimumLength = 2, ErrorMessage = "Họ tên phải từ 2 đến 100 ký tự!")]
        public string FullName { get; set; } = string.Empty;

        [Required]
        public string Role { get; set; } = "Cashier";

        public bool IsActive { get; set; } = true;

        public string? Password { get; set; }
    }
}
