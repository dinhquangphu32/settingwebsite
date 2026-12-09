using System;

namespace XS.Models
{
    public class XS
    {
        public string Mien { get; set; } = "MN";
        public DateTime Ngay { get; set; } = DateTime.Today;
        public string TenKhach { get; set; } = "beanh";
        public string TinNhan { get; set; } = string.Empty;
        public string? KetQuaTinhTien { get; set; }
    }
}
