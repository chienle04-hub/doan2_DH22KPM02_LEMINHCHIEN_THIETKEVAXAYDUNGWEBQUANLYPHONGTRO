using Microsoft.AspNetCore.Mvc;

namespace QuanLyPhongTro.Controllers
{
    public class HomeController : Controller
    {
        public IActionResult Index()
        {
            return View("DangKy"); // Không cần chỉ định đường dẫn tuyệt đối
        }
    }
}