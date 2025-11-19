using System;
using System.Collections.Generic;

namespace RestaurantSystem.API.Models;

public partial class Chitiethoadon
{
    public int MaCthd { get; set; }

    public int MaHd { get; set; }

    public int MaMa { get; set; }

    public int SoLuong { get; set; }

    public decimal DonGia { get; set; }

    public decimal? ThanhTien { get; set; }

    public int? TrangThai { get; set; }

    public string? GhiChu { get; set; }

    public virtual Hoadon MaHdNavigation { get; set; } = null!;

    public virtual Monan MaMaNavigation { get; set; } = null!;
}
