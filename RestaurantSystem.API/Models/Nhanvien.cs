using System;
using System.Collections.Generic;

namespace RestaurantSystem.API.Models;

public partial class Nhanvien
{
    public int MaNv { get; set; }

    public string HoTen { get; set; } = null!;

    public string? Sdt { get; set; }
    public string Email { get; set; } // Đã thêm từ trước

    public string Avatar { get; set; } // 👈 THÊM DÒNG NÀY

    public string? ChucVu { get; set; }

    public DateTime? NgayVaoLam { get; set; }

    public int? TrangThai { get; set; }

    public virtual ICollection<Hoadon> Hoadons { get; set; } = new List<Hoadon>();

    public virtual Taikhoan? Taikhoan { get; set; }
}
