using System;
using System.Collections.Generic;

namespace XS.Models;

public partial class KetQuaXoSo
{
    public int Id { get; set; }

    public string Mien { get; set; } = null!;

    public DateOnly NgayQuay { get; set; }

    public string Thu { get; set; } = null!;

    public string? Tinh { get; set; }

    public string Giai { get; set; } = null!;

    public string SoTrung { get; set; } = null!;

    public virtual DanhMucMien MienNavigation { get; set; } = null!;
}
