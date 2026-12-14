using System;
using System.Collections.Generic;

namespace XS.Models;

public partial class DanhMucMien
{
    public string Mien { get; set; } = null!;

    public virtual ICollection<KetQuaXoSo> KetQuaXoSos { get; set; } = new List<KetQuaXoSo>();

    public virtual ICollection<KhachHang> KhachHangs { get; set; } = new List<KhachHang>();
}
