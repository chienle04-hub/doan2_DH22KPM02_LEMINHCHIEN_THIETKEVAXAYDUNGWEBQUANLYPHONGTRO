using Microsoft.AspNetCore.Mvc;
using QuanLyPhongTro.DTOs;
using QuanLyPhongTro.Services;
using System;
using System.Threading.Tasks;

namespace QuanLyPhongTro.Controllers
{
    [ApiController]
    [Route("api/su-dung")]
    public class SuDungController : ControllerBase
    {
        private readonly SuDungService _suDungService;

        public SuDungController(SuDungService suDungService)
        {
            _suDungService = suDungService;
        }

        // Tạo mới bản ghi SuDung
        [HttpPost("them")]
        public async Task<IActionResult> CreateSuDung([FromBody] CreateSuDungRequest request)
        {
            try
            {
                var result = await _suDungService.CreateSuDungAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.InnerException != null ? ex.InnerException.Message : ex.Message });
            }
        }

        // Lấy danh sách tất cả SuDung
        [HttpGet("tat-ca")]
        public async Task<IActionResult> GetAllSuDung()
        {
            try
            {
                var list = await _suDungService.GetAllSuDungAsync();
                return Ok(list);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Lấy thông tin SuDung theo cặp khóa (IdUser và IdDichVu)
        [HttpGet("{idUser}/{idDichVu}")]
        public async Task<IActionResult> GetSuDung(string idUser, string idDichVu)
        {
            try
            {
                var result = await _suDungService.GetSuDungAsync(idUser, idDichVu);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return NotFound(new { message = ex.Message });
            }
        }

        // Cập nhật SuDung
        [HttpPut("cap-nhat")]
        public async Task<IActionResult> UpdateSuDung([FromBody] CreateSuDungRequest request)
        {
            try
            {
                var result = await _suDungService.UpdateSuDungAsync(request);
                return Ok(result);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Xóa SuDung theo cặp khóa
        [HttpDelete("xoa/{idUser}")]
        public async Task<IActionResult> DeleteSuDung(string idUser)
        {
            try
            {
                var result = await _suDungService.DeleteSuDungAsync(idUser);
                return Ok(new { message = "Xóa bản ghi sử dụng thành công." });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

    }
}
