using System;
using System.Collections.Generic;

namespace RestaurantSystem.API.Models;

public partial class Taikhoan
{
    public string TenDangNhap { get; set; } = null!;

    public string MatKhau { get; set; } = null!;

    public int MaNv { get; set; }

    public string? Quyen { get; set; }
    public string? OtpCode { get; set; }
    public DateTime? OtpExpiry { get; set; }

    public virtual Nhanvien MaNvNavigation { get; set; } = null!;
}
