using Microsoft.AspNetCore.Mvc;
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Text.RegularExpressions;
using System.Threading.Tasks;
using XS.Models;

namespace XS.Controllers
{
    public class ControllerXS : Controller
    {
        private readonly QlxsContext _context;

        public ControllerXS(QlxsContext context)
        {
            _context = context;
        }

        // --- 1. TRANG DÒ KẾT QUẢ (XS.CSHTML) ---
        [HttpGet]
        public IActionResult Index()
        {
            var model = new XS.Models.XS
            {
                Mien = "MN",
                Ngay = DateTime.Today
            };
            return View("~/Views/Shared/XS.cshtml", model);
        }

        [HttpPost]
        public async Task<IActionResult> Index(XS.Models.XS model)
        {
            model.Ngay = DateTime.Today;

            if (string.IsNullOrWhiteSpace(model.TinNhan))
            {
                ViewBag.ThongBaoLoi = "Vui lòng nhập nội dung tin nhắn để dò kết quả!";
                return View("~/Views/Shared/XS.cshtml", model);
            }

            string noiDungLower = model.TinNhan.ToLower();

            // 1. Tự động nhảy miền theo từ khóa viết tắt (có dấu & không dấu)
            if (Regex.IsMatch(noiDungLower, @"\b(mb|mien bac|miền bắc|hn|ha noi|hà nội|qn|quang ninh|bn|bac ninh|hp|hai phong|nd|nam dinh|tb|thai binh)\b"))
            {
                model.Mien = "MB";
            }
            else if (Regex.IsMatch(noiDungLower, @"\b(mt|mien trung|miền trung|py|phu yen|hue|huế|dnang|da nang|kh|khanh hoa|bdi|binh dinh|qb|quang binh|qt|quang tri|gl|gia lai|nt|ninh thuan|qng|quang ngai|dno|dak nong|kt|kon tum|dlk|dak lak|qna|quang nam)\b"))
            {
                model.Mien = "MT";
            }
            else if (Regex.IsMatch(noiDungLower, @"\b(mn|mien nam|miền nam|tp|hcm|dt|đt|dong thap|cm|ca mau|bt|ben tre|vt|vung tau|bl|bac lieu|dn|đn|dong nai|ct|can tho|st|soc trang|tn|tay ninh|ag|an giang|bth|binh thuan|vl|vinh long|bd|binh duong|tv|tra vinh|la|long an|bp|binh phuoc|hg|hau giang|tg|tien giang|kg|kien giang|dl|đl|da lat)\b"))
            {
                model.Mien = "MN";
            }

            // Đối chiếu khách quen bên Ghi Đơn hôm nay
            var homNayDateOnly = DateOnly.FromDateTime(DateTime.Today);
            var donHomNay = _context.KhachHangs.Where(x => x.NgayMua == homNayDateOnly).ToList();
            var khachTrung = donHomNay.FirstOrDefault(x =>
                noiDungLower.Contains(x.TenKhach.ToLower()) ||
                x.NoiDung.Trim().Equals(model.TinNhan.Trim(), StringComparison.OrdinalIgnoreCase));

            if (khachTrung != null)
            {
                ViewBag.KhachTimThay = $"Khách hàng: {khachTrung.TenKhach} (Đã ghi đơn: {khachTrung.SoTien:N0} đ)";
            }

            try
            {
                string url = model.Mien switch
                {
                    "MB" => "https://xsmn.mobi",
                    "MT" => "https://xsmn.mobi",
                    _ => "https://xsmn.mobi"
                };

                using var client = new HttpClient();
                client.DefaultRequestHeaders.Add("User-Agent", "Mozilla/5.0");
                string html = await client.GetStringAsync(url);

                var tableMatch = Regex.Match(html, @"<table[^>]*>([\s\S]*?)</table>", RegexOptions.IgnoreCase);
                if (!tableMatch.Success)
                {
                    ViewBag.ThongBaoLoi = "Chưa lấy được bảng kết quả trực tiếp (có thể chưa tới giờ quay).";
                    return View("~/Views/Shared/XS.cshtml", model);
                }

                var rowMatches = Regex.Matches(tableMatch.Value, @"<tr[^>]*>([\s\S]*?)</tr>", RegexOptions.IgnoreCase);
                List<string> dsTinh = new List<string>();
                var ketQuaTheoCot = new List<(int Cot, string Tinh, string Giai, string So)>();

                foreach (Match row in rowMatches)
                {
                    var cells = Regex.Matches(row.Value, @"<t[hd][^>]*>([\s\S]*?)</t[hd]>", RegexOptions.IgnoreCase);
                    if (cells.Count < 2) continue;

                    if (model.Mien != "MB" && dsTinh.Count == 0 && row.Value.Contains("<th"))
                    {
                        for (int i = 1; i < cells.Count; i++)
                        {
                            dsTinh.Add(WebUtility.HtmlDecode(Regex.Replace(cells[i].Groups[1].Value, "<.*?>", "")).Trim());
                        }
                        continue;
                    }

                    string giai = WebUtility.HtmlDecode(Regex.Replace(cells[0].Groups[1].Value, "<.*?>", "")).Trim().Replace(".", "");
                    if (!Regex.IsMatch(giai, @"^(ĐB|DB|G[1-8])$", RegexOptions.IgnoreCase)) continue;

                    for (int c = 1; c < cells.Count; c++)
                    {
                        string text = WebUtility.HtmlDecode(Regex.Replace(cells[c].Groups[1].Value, "<.*?>", " "));
                        string tenTinh = model.Mien == "MB" ? "Miền Bắc" : (c - 1 < dsTinh.Count ? dsTinh[c - 1] : $"Đài {c}");
                        foreach (Match m in Regex.Matches(text, @"\b\d{2,6}\b"))
                        {
                            ketQuaTheoCot.Add((c, tenTinh, giai, m.Value));
                        }
                    }
                }

                // Lọc danh sách cột từ trái sang phải (1 = Đài chính, 2 = Đài phụ...)
                List<int> cacCotCanDo = new List<int>();
                if (model.Mien != "MB")
                {
                    if (Regex.IsMatch(noiDungLower, @"\b(2\s*đài|2\s*dai|2d)\b"))
                    {
                        cacCotCanDo.AddRange(new[] { 1, 2 });
                    }
                    else if (Regex.IsMatch(noiDungLower, @"\b(3\s*đài|3\s*dai|3d)\b"))
                    {
                        cacCotCanDo.AddRange(new[] { 1, 2, 3 });
                    }
                    else if (noiDungLower.Contains("đài chính") || noiDungLower.Contains("dai chinh") || noiDungLower.Contains("đài 1"))
                    {
                        cacCotCanDo.Add(1);
                    }
                    else if (noiDungLower.Contains("đài phụ") || noiDungLower.Contains("dai phu") || noiDungLower.Contains("đài 2"))
                    {
                        cacCotCanDo.Add(2);
                    }
                    else if (noiDungLower.Contains("đài ba") || noiDungLower.Contains("đài 3") || noiDungLower.Contains("dai 3"))
                    {
                        cacCotCanDo.Add(3);
                    }
                    else if (noiDungLower.Contains("đài 4") || noiDungLower.Contains("đài cuối") || noiDungLower.Contains("dai cuoi"))
                    {
                        cacCotCanDo.Add(dsTinh.Count);
                    }
                    else
                    {
                        var tuDienVietTat = new Dictionary<string, string[]>
                        {
                            { "TP HCM", new[] { "tp", "hcm", "hồ chí minh", "ho chi minh" } },
                            { "Đồng Tháp", new[] { "dt", "đt", "đồng tháp", "dong thap" } },
                            { "Cà Mau", new[] { "cm", "cà mau", "ca mau" } },
                            { "Bến Tre", new[] { "bt", "bến tre", "ben tre" } },
                            { "Vũng Tàu", new[] { "vt", "vũng tàu", "vung tau" } },
                            { "Bạc Liêu", new[] { "bl", "bạc liêu", "bac lieu" } },
                            { "Đồng Nai", new[] { "dn", "đn", "đồng nai", "dong nai" } },
                            { "Cần Thơ", new[] { "ct", "cần thơ", "can tho" } },
                            { "Sóc Trăng", new[] { "st", "sóc trăng", "soc trang" } },
                            { "Tây Ninh", new[] { "tn", "tây ninh", "tay ninh" } },
                            { "An Giang", new[] { "ag", "an giang" } },
                            { "Bình Thuận", new[] { "bth", "bình thuận", "binh thuan" } },
                            { "Vĩnh Long", new[] { "vl", "vĩnh long", "vinh long" } },
                            { "Bình Dương", new[] { "bd", "bình dương", "binh duong" } },
                            { "Trà Vinh", new[] { "tv", "trà vinh", "tra vinh" } },
                            { "Long An", new[] { "la", "long an" } },
                            { "Bình Phước", new[] { "bp", "bình phước", "binh phuoc" } },
                            { "Hậu Giang", new[] { "hg", "hậu giang", "hau giang" } },
                            { "Tiền Giang", new[] { "tg", "tiền giang", "tien giang" } },
                            { "Kiên Giang", new[] { "kg", "kiên giang", "kien giang" } },
                            { "Đà Lạt", new[] { "dl", "đl", "đà lạt", "da lat" } },
                            { "Phú Yên", new[] { "py", "phú yên", "phu yen" } },
                            { "Thừa Thiên Huế", new[] { "hue", "huế" } },
                            { "Đắk Lắk", new[] { "dlk", "đắk lắk", "dak lak", "đắc lắc" } },
                            { "Quảng Nam", new[] { "qna", "quảng nam", "quang nam" } },
                            { "Đà Nẵng", new[] { "dnang", "đà nẵng", "da nang" } },
                            { "Khánh Hòa", new[] { "kh", "khánh hòa", "khanh hoa" } },
                            { "Quảng Bình", new[] { "qb", "quảng bình", "quang binh" } },
                            { "Bình Định", new[] { "bdi", "bình định", "binh dinh" } },
                            { "Quảng Trị", new[] { "qt", "quảng trị", "quang tri" } },
                            { "Gia Lai", new[] { "gl", "gia lai" } },
                            { "Ninh Thuận", new[] { "nt", "ninh thuận", "ninh thuan" } },
                            { "Quảng Ngãi", new[] { "qng", "quảng ngãi", "quang ngai" } },
{ "Đắk Nông", new[] { "dno", "đắk nông", "dak nong", "đắc nông" } },
{ "Kon Tum", new[] { "kt", "kon tum" } }
};
                        for (int i = 0; i < dsTinh.Count; i++)
                        {
                            string tenTinhWeb = dsTinh[i];
                            bool khop = noiDungLower.Contains(tenTinhWeb.ToLower());
                            if (!khop)
                            {
                                foreach (var kv in tuDienVietTat)
                                {
                                    if (tenTinhWeb.Contains(kv.Key, StringComparison.OrdinalIgnoreCase) || kv.Key.Contains(tenTinhWeb, StringComparison.OrdinalIgnoreCase))
                                    {
                                        if (kv.Value.Any(ma => Regex.IsMatch(noiDungLower, $@"\b{Regex.Escape(ma)}\b")))
                                        {
                                            khop = true;
                                            break;
                                        }
                                    }
                                }
                            }
                            if (khop) cacCotCanDo.Add(i + 1);
                        }
                    }
                }
                var nguonDo = cacCotCanDo.Any()
                ? ketQuaTheoCot.Where(x => cacCotCanDo.Contains(x.Cot)).ToList()
                : ketQuaTheoCot;
                string noiDungDaLocTien = Regex.Replace(noiDungLower, @"\b\d+\s*(n|k|ng|đ|d|tr|trieu)\b", " ");
                var soKhachDanh = Regex.Matches(noiDungDaLocTien, @"\b\d{2,4}\b")
                .Select(m => m.Value)
                .Distinct()
                .ToList();
                if (!soKhachDanh.Any())
                {
                    ViewBag.ThongBaoLoi = "Không tìm thấy con số dự thưởng (2-4 chữ số) nào trong tin nhắn!";
                    return View("~/Views/Shared/XS.cshtml", model);
                }
                var danhSachTrung = new List<string>();
                foreach (var so in soKhachDanh)
                {
                    var loTrung = nguonDo.Where(x => x.So.EndsWith(so)).ToList();
                    foreach (var lo in loTrung)
                    {
                        danhSachTrung.Add($"Số {so} trúng {lo.Tinh} ({lo.Giai}: {lo.So})");
                    }
                }
                ViewBag.DaDoXong = true;
                ViewBag.DanhSachTrung = danhSachTrung;
                ViewBag.SoDaDo = string.Join(", ", soKhachDanh);
            }
            catch (Exception ex)
            {
                ViewBag.ThongBaoLoi = "Lỗi kết nối trang kết quả trực tiếp: " + ex.Message;
            }
            return View("~/Views/Shared/XS.cshtml", model);
        }
        // --- 2. TRANG GHI ĐƠN & LỊCH SỬ ---
        [HttpGet]
        public IActionResult DatCuoc()
        {
            DonDepDuLieuCu5Ngay();
            ViewBag.LichSu = _context.KhachHangs.OrderByDescending(x => x.Id).ToList();
            return View("~/Views/Shared/DatCuoc.cshtml", new KhachHang());
        }
        [HttpPost]
        public IActionResult DatCuoc(KhachHang model)
        {
            try
            {
                if (model.Mien == "Miền Bắc") model.Tinh = null;
                var matchSo = Regex.Match(model.NoiDung ?? "", @"\d{2,6}");
                model.SoDanh = matchSo.Success ? matchSo.Value : "00";
                _context.KhachHangs.Add(model);
                _context.SaveChanges();
                TempData["ThongBao"] = $"Đã lưu đơn của khách '{model.TenKhach}' thành công!";
                return RedirectToAction("DatCuoc");
            }
            catch (Exception ex)
            {
                ViewBag.Loi = "Lỗi lưu dữ liệu: " + (ex.InnerException?.Message ?? ex.Message);
                ViewBag.LichSu = _context.KhachHangs.OrderByDescending(x => x.Id).ToList();
                return View("~/Views/Shared/DatCuoc.cshtml", model);
            }
        }
        [HttpPost]
        public IActionResult XoaDon(int id)
        {
            var don = _context.KhachHangs.Find(id);
            if (don != null)
            {
                _context.KhachHangs.Remove(don);
                _context.SaveChanges();
                TempData["ThongBao"] = $"Đã xóa đơn của khách '{don.TenKhach}'!";
            }
            return RedirectToAction("DatCuoc");
        }
        [HttpPost]
        public IActionResult SuaDon(int id, string tenKhach, string mien, string? tinh, string noiDung, decimal soTien)
        {
            try
            {
                var don = _context.KhachHangs.Find(id);
                if (don != null)
                {
                    don.TenKhach = tenKhach;
                    don.Mien = mien;
                    don.Tinh = (mien == "Miền Bắc" || string.IsNullOrWhiteSpace(tinh)) ? null : tinh;
                    don.NoiDung = noiDung;
                    don.SoTien = soTien;
                    var matchSo = Regex.Match(noiDung ?? "", @"\d{2,6}");
                    don.SoDanh = matchSo.Success ? matchSo.Value : "00";
                    _context.SaveChanges();
                    TempData["ThongBao"] = $"Đã cập nhật đơn của khách '{tenKhach}' thành công!";
                }
            }
            catch (Exception ex)
            {
                TempData["Loi"] = "Lỗi cập nhật: " + (ex.InnerException?.Message ?? ex.Message);
            }
            return RedirectToAction("DatCuoc");
        }
        // --- 3. TRANG KẾT QUẢ XỔ SỐ TRỰC TIẾP ---
        [HttpGet]
        public IActionResult KetQua(string mien = "MN")
        {
            ViewBag.MienDangXem = mien;
            return View("~/Views/Shared/KetQua.cshtml");
        }
        private void DonDepDuLieuCu5Ngay()
        {
            var han5Ngay = DateOnly.FromDateTime(DateTime.Today.AddDays(-5));
            var donCu = _context.KhachHangs.Where(x => x.NgayMua < han5Ngay).ToList();
            if (donCu.Any())
            {
                _context.KhachHangs.RemoveRange(donCu);
                _context.SaveChanges();
            }
        }
    }
}