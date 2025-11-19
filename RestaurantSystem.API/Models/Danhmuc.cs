using System;
using System.Collections.Generic;

namespace RestaurantSystem.API.Models;

public partial class Danhmuc
{
    public int MaDm { get; set; }

    public string TenDm { get; set; } = null!;

    public virtual ICollection<Monan> Monans { get; set; } = new List<Monan>();
}
