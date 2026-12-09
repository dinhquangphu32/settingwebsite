using Microsoft.AspNetCore.Mvc;
using System;
using XS.Models;

namespace XS.Controllers
{
    public class ControllerXS : Controller
    {
        [HttpGet]
        public IActionResult Index()
        {
            var model = new XS.Models.XS
            {
                Mien = "MN",
                Ngay = DateTime.Today,
                TenKhach = "beanh"
            };

            return View("~/Views/Shared/XS.cshtml", model);
        }

        [HttpPost]
        public IActionResult Index(XS.Models.XS model, string actionType)
        {
            if (string.IsNullOrWhiteSpace(model.TinNhan))
            {
                model.KetQuaTinhTien =
                    "Vui lòng nhập nội dung tin nhắn trước khi thực hiện!";
            }
            else if (actionType == "TinhTien")
            {
                model.KetQuaTinhTien =
                    $"Đã nhận tin nhắn của khách '{model.TenKhach}' " +
                    $"({model.Mien} - {model.Ngay:dd/MM/yyyy}). Đang xử lý tính tiền...";
            }
            else if (actionType == "LuuTinNhan")
            {
                model.KetQuaTinhTien =
                    $"Đã lưu tin nhắn của khách '{model.TenKhach}' thành công!";
            }

            return View("~/Views/Shared/XS.cshtml", model);
        }
    }
}