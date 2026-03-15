using Microsoft.AspNetCore.Mvc;
using QuanLyPhongTro.DTOs;
using QuanLyPhongTro.Models;
using QuanLyPhongTro.Services;
using System.Collections.Generic;

namespace QuanLyPhongTro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class DichVuController : ControllerBase
    {
        private readonly DichVuService _dichVuService;

        public DichVuController(DichVuService dichVuService)
        {
            _dichVuService = dichVuService;
        }

        // ✅ Thêm dịch vụ mới
        [HttpPost("ThemDichVu")]
        public IActionResult ThemDichVu([FromBody] ThemDichVuRequest request)
        {
            bool result = _dichVuService.ThemDichVu(request.TenDv, request.DonVi, request.Gia);
            if (result)
                return Ok(new { message = "Thêm dịch vụ thành công" });

            return BadRequest("Dữ liệu không hợp lệ.");
        }


        // ✅ Sửa thông tin dịch vụ
        [HttpPut("SuaDichVu")]
        public IActionResult SuaDichVu([FromBody] DichVu dichVu)
        {
            bool result = _dichVuService.SuaDichVu(dichVu.IdDichVu, dichVu.TenDv, dichVu.DonVi, dichVu.Gia, dichVu.TrangThai);
            if (result)
                return Ok("Sửa dịch vụ thành công.");

            return NotFound("Không tìm thấy dịch vụ.");
        }

        // ✅ Xóa dịch vụ (Cập nhật trạng thái `TrangThai = false`)
        [HttpDelete("XoaDichVu/{idDichVu}")]
        public IActionResult XoaDichVu(string idDichVu)
        {
            bool result = _dichVuService.XoaDichVu(idDichVu);
            if (result)
                return Ok("Dịch vụ đã bị vô hiệu hóa.");

            return NotFound("Không tìm thấy dịch vụ.");
        }

        // ✅ Xem danh sách tất cả dịch vụ (Chỉ lấy `TrangThai = true`)
        [HttpGet("XemTatCaDichVu")]
        public IActionResult XemTatCaDichVu()
        {
            var danhSachDichVu = _dichVuService.XemTatCaDichVu();
            if (danhSachDichVu.Count == 0)
                return NotFound("Không có dịch vụ nào khả dụng.");

            return Ok(danhSachDichVu);
        }

        // ✅ Xem chi tiết dịch vụ
        [HttpGet("XemChiTietDichVu/{idDichVu}")]
        public IActionResult XemChiTietDichVu(string idDichVu)
        {
            var dichVu = _dichVuService.XemChiTietDichVu(idDichVu);
            if (dichVu == null)
                return NotFound("Không tìm thấy dịch vụ.");

            return Ok(dichVu);
        }
    }
}
