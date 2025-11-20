namespace RestaurantSystem.MAUI.Models
{
    // Class dùng để nhận kết quả trả về từ API
    public class LoginResult
    {
        public string Message { get; set; }
        public string HoTen { get; set; }
        public string ChucVu { get; set; } // Admin hoặc Staff
        public int MaNV { get; set; } // ID nhân viên
        public string Avatar { get; set; }
    }
}