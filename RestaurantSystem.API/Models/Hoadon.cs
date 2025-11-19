using System;
using System.Collections.Generic;

namespace RestaurantSystem.API.Models;

public partial class Hoadon
{
    public int MaHd { get; set; }

    public int MaBan { get; set; }

    public int MaNv { get; set; }

    public DateTime? NgayLap { get; set; }

    public decimal? TongTien { get; set; }

    public int? TrangThai { get; set; }

    public string? GhiChu { get; set; }

    public virtual ICollection<Chitiethoadon> Chitiethoadons { get; set; } = new List<Chitiethoadon>();

    public virtual Ban MaBanNavigation { get; set; } = null!;

    public virtual Nhanvien MaNvNavigation { get; set; } = null!;
}
