using System;
using System.Collections.Generic;

namespace RestaurantSystem.API.Models;

public partial class Ban
{
    public int MaBan { get; set; }

    public string? TenBan { get; set; }

    public int? TrangThai { get; set; }

    public virtual ICollection<Hoadon> Hoadons { get; set; } = new List<Hoadon>();
}
