using Microsoft.AspNetCore.Mvc;

namespace MvcDemoApp.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            ViewData["Message"] = "Đây là Home/Index";
            return View();
        }
        public IActionResult Privacy()
        {
            return View();
        }

        public IActionResult About()
        {
            ViewBag.Info = "Đây là trang giới thiệu ứng dụng.";
            return View();
        }
    }
}