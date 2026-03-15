using Microsoft.AspNetCore.Mvc;
using QuanLyPhongTro.Models;
using QuanLyPhongTro.Services;

namespace QuanLyPhongTro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ThongBaoController : ControllerBase
    {
        private readonly IThongBaoService _thongBaoService;

        public ThongBaoController(IThongBaoService thongBaoService)
        {
            _thongBaoService = thongBaoService;
        }

        [HttpGet("user/{userId}")]
        public async Task<IActionResult> GetThongBaosByUser(string userId)
        {
            Console.WriteLine($"Getting notifications for user: {userId}");
            var thongBaos = await _thongBaoService.GetThongBaosByUserIdAsync(userId);
            Console.WriteLine($"Found {thongBaos.Count()} notifications");
            return Ok(thongBaos);
        }

        [HttpGet("{id}")]
        public async Task<IActionResult> GetThongBao(string id)
        {
            var thongBao = await _thongBaoService.GetThongBaoByIdAsync(id);
            if (thongBao == null) return NotFound();
            return Ok(thongBao);
        }

        [HttpPost("{id}/read")]
        public async Task<IActionResult> DaDocThongBao(string id)
        {
            var result = await _thongBaoService.DaDocThongBaoAsync(id);
            if (!result) return NotFound();
            return Ok(new { message = "Đã đánh dấu đã đọc" });
        }

        [HttpPost("user/{userId}/read-all")]
        public async Task<IActionResult> DaDocTatCa(string userId)
        {
            var result = await _thongBaoService.DaDocTatCaAsync(userId);
            return Ok(new { message = "Đã đánh dấu tất cả đã đọc" });
        }

        [HttpGet("user/{userId}/unread-count")]
        public async Task<IActionResult> GetSoThongBaoChuaDoc(string userId)
        {
            var count = await _thongBaoService.GetSoThongBaoChuaDocAsync(userId);
            return Ok(new { count });
        }

        [HttpPost]
        public async Task<IActionResult> TaoThongBao([FromBody] TaoThongBaoRequest request)
        {
            var thongBao = await _thongBaoService.TaoThongBaoAsync(
                request.TieuDe,
                request.NoiDung,
                request.IdUserNhan,
                request.IdUserTao,
                request.LoaiThongBao,
                request.DuongDan
            );
            return Ok(thongBao);
        }
    }

    public class TaoThongBaoRequest
    {
        public string TieuDe { get; set; }
        public string NoiDung { get; set; }
        public string IdUserNhan { get; set; }
        public string IdUserTao { get; set; }
        public string LoaiThongBao { get; set; }
        public string DuongDan { get; set; }
    }
}
