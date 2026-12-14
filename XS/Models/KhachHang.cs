using System;
using System.Collections.Generic;

namespace XS.Models;

public partial class KhachHang
{
    public int Id { get; set; }

    public string TenKhach { get; set; } = null!;

    public string Mien { get; set; } = null!;

    public string? Tinh { get; set; }

    public string SoDanh { get; set; } = null!;

    public string NoiDung { get; set; } = null!;

    public decimal SoTien { get; set; }

    public DateOnly NgayMua { get; set; }

    public TimeOnly GioMua { get; set; }

    public virtual DanhMucMien MienNavigation { get; set; } = null!;
}
