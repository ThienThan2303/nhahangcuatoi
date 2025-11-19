namespace RestaurantSystem.MAUI.Models
{
    // Class dùng để gửi dữ liệu đăng nhập lên API
    public class LoginRequest
    {
        public string TenDangNhap { get; set; }
        public string MatKhau { get; set; }
    }
}