using System;
using System.Collections.Generic;

namespace RestaurantSystem.API.Models;

public partial class Monan
{
    public int MaMa { get; set; }

    public string TenMa { get; set; } = null!;

    public decimal DonGia { get; set; }

    public string? HinhAnh { get; set; }

    public string? MoTa { get; set; }

    public int MaDm { get; set; }

    public int? TrangThai { get; set; }

    public virtual ICollection<Chitiethoadon> Chitiethoadons { get; set; } = new List<Chitiethoadon>();

    public virtual Danhmuc MaDmNavigation { get; set; } = null!;
}
