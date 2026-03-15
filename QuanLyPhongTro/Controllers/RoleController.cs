using Microsoft.AspNetCore.Mvc;
using QuanLyPhongTro.Services;
using QuanLyPhongTro.DTOs;
using System.Collections.Generic;

namespace QuanLyPhongTro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class RoleController : ControllerBase
    {
        private readonly RoleService _roleService;

        public RoleController(RoleService roleService)
        {
            _roleService = roleService;
        }

        // ✅ Thêm Role
        [HttpPost("ThemRole")]
        public IActionResult ThemRole([FromBody] ThemRoleRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool result = _roleService.ThemRole(request);
            if (result)
                return Ok(new { message = "Thêm Role thành công" });

            return BadRequest("Dữ liệu không hợp lệ.");
        }

        // ✅ Sửa Role
        [HttpPut("SuaRole")]
        public IActionResult SuaRole([FromBody] SuaRoleRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool result = _roleService.SuaRole(request);
            if (result)
                return Ok(new { message = "Cập nhật Role thành công" });

            return NotFound("Không tìm thấy Role.");
        }

        // ✅ Xóa Role (Chỉ cập nhật trạng thái `TrangThai = false`)
        [HttpDelete("XoaRole/{idRole}")]
        public IActionResult XoaRole(string idRole)
        {
            bool result = _roleService.XoaRole(idRole);
            if (result)
                return Ok("Role đã bị vô hiệu hóa.");

            return NotFound("Không tìm thấy Role.");
        }

        // ✅ Xem danh sách tất cả Role (Chỉ lấy `TrangThai = true`)
        [HttpGet("XemTatCaRole")]
        public IActionResult XemTatCaRole()
        {
            var danhSachRole = _roleService.XemTatCaRole();
            if (danhSachRole.Count == 0)
                return NotFound("Không có Role nào khả dụng.");

            return Ok(danhSachRole);
        }

        // ✅ Tìm kiếm Role theo IdRole hoặc TenRole
        [HttpGet("TimKiemRole/{keyword}")]
        public IActionResult TimKiemRole(string keyword)
        {
            var ketQua = _roleService.TimKiemRole(keyword);
            if (ketQua.Count == 0)
                return NotFound("Không tìm thấy Role nào phù hợp.");

            return Ok(ketQua);
        }
    }
}
