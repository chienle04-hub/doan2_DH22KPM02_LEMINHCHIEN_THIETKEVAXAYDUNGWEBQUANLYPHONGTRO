using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using QuanLyPhongTro.Services;
using QuanLyPhongTro.DTOs;
using System.Threading.Tasks;

namespace QuanLyPhongTro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class AnhController : ControllerBase
    {
        private readonly AnhService _anhService;

        private static string NormalizeSoPhong(string? soPhong)
        {
            var sp = (soPhong ?? string.Empty).Trim();
            if (sp.Length > 0 && sp.Length < 3 && sp.All(char.IsDigit))
            {
                sp = sp.PadLeft(3, '0');
            }
            return sp;
        }

        public AnhController(AnhService anhService)
        {
            _anhService = anhService;
        }

        // ✅ Thêm ảnh (Upload file ảnh)
        [HttpPost("ThemAnh")]
        public async Task<IActionResult> ThemAnh([FromForm] ThemAnhRequest request, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File ảnh không hợp lệ");

            var soPhong = NormalizeSoPhong(request.SoPhong);
            bool result = await _anhService.ThemAnhAsync(soPhong, file);
            if (result)
                return Ok("Thêm ảnh thành công");
            return BadRequest("Dữ liệu không hợp lệ hoặc phòng không tồn tại");
        }

        // ✅ Sửa ảnh (Cập nhật file ảnh mới)
        [HttpPut("SuaAnh")]
        public async Task<IActionResult> SuaAnh([FromForm] SuaAnhRequest request, IFormFile file)
        {
            if (file == null || file.Length == 0)
                return BadRequest("File ảnh không hợp lệ");

            bool result = await _anhService.SuaAnhAsync(request.IdAnh, file);
            if (result)
                return Ok("Sửa ảnh thành công");
            return NotFound("Không tìm thấy ảnh");
        }

        // ✅ Xóa ảnh (Ẩn ảnh và xóa file vật lý)
        [HttpDelete("XoaAnh/{idAnh}")]
        public IActionResult XoaAnh(string idAnh)
        {
            bool result = _anhService.XoaAnh(idAnh);
            if (result)
                return Ok("Ảnh đã được cập nhật trạng thái không khả dụng");
            return NotFound("Không tìm thấy ảnh");
        }

        // ✅ Xem danh sách ảnh của một phòng (Chỉ lấy ảnh có TrangThai = true)
        [HttpGet("XemAnh/{soPhong}")]
        public IActionResult XemAnh(string soPhong)
        {
            var sp = NormalizeSoPhong(soPhong);
            var danhSachAnh = _anhService.XemAnhTheoPhong(sp);
            if (danhSachAnh == null || danhSachAnh.Count == 0)
                return NotFound("Không tìm thấy ảnh cho phòng này");
            return Ok(danhSachAnh);
        }
        // Lấy ảnh đầu tiên của phòng (nếu có)
        [HttpGet("XemAnhDauTien/{soPhong}")]
        public IActionResult XemAnhDauTien(string soPhong)
        {
            var sp = NormalizeSoPhong(soPhong);
            var danhSachAnh = _anhService.XemAnhTheoPhong(sp);
            if (danhSachAnh == null || danhSachAnh.Count == 0)
                return NotFound("Không có ảnh cho phòng này");

            // Trả về ảnh đầu tiên trong danh sách
            return Ok(danhSachAnh.First());
        }

    }
}
