using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Mvc;

namespace WebApplication1.Controllers
{
    public class HomeController : Controller
    {
        public ActionResult Index()
        {
            return View();
        }

        public ActionResult About()
        {
            ViewBag.Message = "Giới thiệu về phòng Gym.";
            return View();
        }

        public ActionResult Contact()
        {
            ViewBag.Message = "Liên hệ với chúng tôi.";
            return View();
        }

        // Trang thanh toán gói tập
        public ActionResult ThanhToan(string id)
        {
            ViewBag.GoiTap = id; // Truyền tên gói sang View
            return View();
        }
    }
}
