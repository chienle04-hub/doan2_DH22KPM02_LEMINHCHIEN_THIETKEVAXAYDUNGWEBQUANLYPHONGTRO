using Microsoft.AspNetCore.Mvc;
using QuanLyPhongTro.Services;
using QuanLyPhongTro.DTOs;
using QuanLyPhongTro.Models;
using System.Collections.Generic;

namespace QuanLyPhongTro.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class PhongController : ControllerBase
    {
        private readonly PhongService _phongService;
        private readonly IThongBaoService _thongBaoService;

        public PhongController(PhongService phongService, IThongBaoService thongBaoService)
        {
            _phongService = phongService;
            _thongBaoService = thongBaoService;
        }

        // ✅ Thêm phòng mới
        [HttpPost("ThemPhong")]
        public IActionResult ThemPhong([FromBody] ThemPhongRequest request)
        {
            bool result = _phongService.ThemPhong(request.SoPhong, request.GiaPhong, request.TinhTrang);
            if (result)
                return Ok("Thêm phòng thành công");
            return BadRequest("Phòng đã tồn tại hoặc dữ liệu không hợp lệ");
        }

        // ✅ Sửa phòng
        [HttpPut("SuaPhong")]
        public async Task<IActionResult> SuaPhong([FromBody] SuaPhongRequest request)
        {
            bool result = _phongService.SuaPhong(request.SoPhong, request.GiaPhong, request.TinhTrang, request.TrangThai);
            if (result)
            {
                // Tạo thông báo cho người thuê phòng nếu có
                try
                {
                    Console.WriteLine($"Creating room change notification for room: {request.SoPhong}");
                    
                    var phong = _phongService.XemChiTietPhong(request.SoPhong);
                    if (phong != null && phong.Users != null && phong.Users.Any())
                    {
                        Console.WriteLine($"Found {phong.Users.Count} users in room {request.SoPhong}");
                        
                        foreach (var user in phong.Users.Where(u => u.TrangThai))
                        {
                            Console.WriteLine($"Creating notification for user: {user.IdUser} - {user.HoTen}");
                            
                            string tieuDe = "Thông báo thay đổi thông tin phòng";
                            string noiDung = $"Phòng {request.SoPhong} đã được cập nhật thông tin. ";

                            noiDung += $"Giá phòng mới: {request.GiaPhong:N0} VNĐ. ";
                            noiDung += $"Tình trạng: {(request.TinhTrang ? "Có sẵn" : "Bảo trì")}. ";
                            noiDung += $"Trạng thái: {(request.TrangThai ? "Hoạt động" : "Không hoạt động")}. ";

                            await _thongBaoService.TaoThongBaoAsync(
                                tieuDe,
                                noiDung,
                                user.IdUser,
                                "SYSTEM", // ID của hệ thống
                                "PHONG_THAYDOI",
                                $"/phong/{request.SoPhong}"
                            );
                            
                            Console.WriteLine($"Room change notification created for user {user.IdUser}");
                        }
                        
                        Console.WriteLine("Room change notifications created successfully");
                    }
                    else
                    {
                        Console.WriteLine($"No users found in room {request.SoPhong} or room not found");
                    }
                }
                catch (Exception ex)
                {
                    // Log error but don't fail the main operation
                    Console.WriteLine($"Error creating room change notification: {ex.Message}");
                    Console.WriteLine($"Stack trace: {ex.StackTrace}");
                }
                
                return Ok("Sửa phòng thành công");
            }
            return NotFound("Không tìm thấy phòng");
        }

        // ✅ Xóa phòng (hard delete). Nếu phòng đang có người thuê thì trả về 409 để FE confirm.
        [HttpDelete("XoaPhong/{soPhong}")]
        public IActionResult XoaPhong(string soPhong, [FromQuery] bool force = false)
        {
            var result = _phongService.XoaPhong(soPhong, force);
            if (result.Ok)
                return Ok(result.Payload);

            if (result.RequiresConfirm)
                return Conflict(result.Payload);

            return NotFound("Không tìm thấy phòng");
        }

        // ✅ Xem danh sách phòng
        [HttpGet("XemTatCaPhong")]
        public IActionResult XemTatCaPhong()
        {
            var danhSachPhong = _phongService.XemTatCaPhong();
            return Ok(danhSachPhong);
        }
        // ✅ Xem danh sách phòng đã thuê
        [HttpGet("XemDanhSachPhongDaThue")]
        public IActionResult XemDanhSachPhongDaThue()
        {
            var danhSachPhong = _phongService.XemDanhSachPhongDaThue();
            return Ok(danhSachPhong);
        }


        // ✅ Xem chi tiết phòng
        [HttpGet("XemChiTietPhong/{soPhong}")]
        public IActionResult XemChiTietPhong(string soPhong)
        {
            var phong = _phongService.XemChiTietPhong(soPhong);
            if (phong == null)
                return NotFound("Không tìm thấy phòng");
            return Ok(phong);
        }
        [HttpGet("TimKiemPhong")]
        public IActionResult TimKiemPhong([FromQuery] string? soPhong, [FromQuery] double? giaPhong, [FromQuery] bool? tinhTrang)
        {
            var ketQua = _phongService.TimKiemPhong(soPhong, giaPhong, tinhTrang);
            return Ok(ketQua);
        }
        [HttpGet("XemTatCaPhongWithImage")]
        public IActionResult XemTatCaPhongWithImage()
        {
            var danhSachPhong = _phongService.XemTatCaPhongWithImage();
            return Ok(danhSachPhong);
        }

        // ✅ Xem danh sách phòng chưa thuê
        [HttpGet("XemDanhSachPhongChuaThue")]
        public IActionResult XemDanhSachPhongChuaThue()
        {
            var danhSachPhong = _phongService.XemDanhSachPhongChuaThue();
            return Ok(danhSachPhong);
        }

    }
}
