using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using RestaurantSystem.API.Models; // Đảm bảo dòng này đúng với tên Project của bạn

namespace RestaurantSystem.API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class AuthController : ControllerBase
    {
        private readonly NhaHangCuaToiContext _context;

        public AuthController(NhaHangCuaToiContext context)
        {
            _context = context;
        }

        // API: api/Auth/login
        [HttpPost("login")]
        public async Task<IActionResult> Login([FromBody] LoginRequest request)
        {
            // 1. Kiểm tra input
            if (string.IsNullOrEmpty(request.TenDangNhap) || string.IsNullOrEmpty(request.MatKhau))
            {
                return BadRequest("Vui lòng nhập tên đăng nhập và mật khẩu.");
            }

            // 2. Tìm tài khoản trong Database
            var user = await _context.Taikhoans
                .Include(t => t.MaNvNavigation) // Kèm thông tin Nhân Viên
                .FirstOrDefaultAsync(u => u.TenDangNhap == request.TenDangNhap && u.MatKhau == request.MatKhau);

            // 3. Xử lý kết quả
            if (user == null)
            {
                return Unauthorized("Sai tên đăng nhập hoặc mật khẩu!");
            }

            // 4. Nếu đúng, trả về thông tin (sau này sẽ trả về Token ở đây)
            return Ok(new
            {
                Message = "Đăng nhập thành công!",
                HoTen = user.MaNvNavigation.HoTen,
                ChucVu = user.Quyen, // Admin/Staff
                MaNV = user.MaNv,
                Avatar = user.MaNvNavigation.Avatar
            });
        }
    }

    // Class phụ để hứng dữ liệu gửi lên (DTO)
    public class LoginRequest
    {
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
    }
}