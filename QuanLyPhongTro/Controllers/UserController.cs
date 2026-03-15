    using Microsoft.AspNetCore.Http.HttpResults;
    using Microsoft.AspNetCore.Mvc;
    using QuanLyPhongTro.DTOs;
    using QuanLyPhongTro.Models;
    using QuanLyPhongTro.Services;
    using System.ComponentModel.DataAnnotations;

    namespace QuanLyPhongTro.Controllers
    {
        [ApiController]
        [Route("api/[controller]")]
        public class UserController : ControllerBase
        {
            private readonly UserService _userService;
            private readonly TokenService _tokenService;

            public UserController(UserService userService, TokenService tokenService)
            {
                _userService = userService;
                _tokenService = tokenService;
            }

        [HttpPost("DangKy/{SoPhong}")]
        public IActionResult UserDangKy(string SoPhong, [FromBody] DangKyRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool ketqua = _userService.RegisterUser(request.TenUser, request.SDT, request.Password, request.CCCD, SoPhong, request.Email);
            if (ketqua)
            {
                // Lấy lại thông tin user sau khi đăng ký thành công
                var user = _userService.GetUserBySDT(request.SDT);
                if (user != null)
                {
                    return Ok(new
                    {
                        userName = user.HoTen,
                        idRole = user.IdRole,
                        idUser = user.IdUser
                    });
                }
                return BadRequest("Đăng ký thành công nhưng không lấy được thông tin người dùng.");
            }
            return BadRequest("Đăng ký thất bại");
        }

        [HttpPost("ThemUser")]
        public IActionResult ThemUser([FromBody] ThemUserRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var result = _userService.ThemUser(request);
            if (!result.Ok)
                return BadRequest(new { message = result.Message });

            return Ok(new
            {
                message = result.Message,
                userName = result.CreatedUser?.HoTen,
                idRole = result.CreatedUser?.IdRole,
                idUser = result.CreatedUser?.IdUser,
                soPhong = result.CreatedUser?.SoPhong
            });
        }

        [HttpPost("DangNhap")]
        public IActionResult UserDangNhap(DangNhapRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            var sdt = (request.SDT ?? string.Empty).Trim();
            bool ketquatrave = _userService.LoginUser(request.SDT, request.Password);
            if (ketquatrave)
            {
                var user = _userService.GetUserBySDT(sdt);
                if (user == null)
                    return Unauthorized(new { message = "Tài khoản không khả dụng." });

                var token = _tokenService.GenerateAccessToken(user.IdUser, user.IdRole);
                // Trả về thông tin user dưới dạng JSON
                return Ok(new
                {
                    userName = user?.HoTen,
                    idRole = user?.IdRole, // Thêm trường idRole
                    idUser = user?.IdUser,  // Thêm trường idUser nếu cần
                    token
                });
            }
            return Unauthorized(new { message = "Sai số điện thoại hoặc mật khẩu." });
        }


        [HttpPut("SuaUser")]
        public IActionResult SuaUser([FromBody] SuaUserRequest request)
        {
            bool ketquatrave = _userService.SuaUser(request);
            if (ketquatrave)
                return Ok("Cập nhật thông tin người dùng thành công");
            return BadRequest("Cập nhật thông tin người dùng thất bại");
        }


        // Xóa người dùng
        [HttpDelete("XoaUser")]
        public IActionResult XoaUser([FromBody] XoaUserRequest request)
        {
            var result = _userService.XoaUser(request);
            if (result.Ok)
                return Ok(result.Payload);

            if (result.RequiresConfirm)
                return Conflict(result.Payload);

            return NotFound("Không tìm thấy user");
        }
        [HttpPost("DoiMatKhau")]
        public IActionResult DoiMatKhau([FromBody] DoiMatKhauRequest request)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            bool ketquatrave = _userService.DoiMatKhau(request.SDT, request.MatKhauCu, request.MatKhauMoi);
            if (ketquatrave)
                return Ok("Đổi mật khẩu thành công");

            return BadRequest("Đổi mật khẩu thất bại: SĐT không đúng, mật khẩu cũ sai hoặc mật khẩu mới không hợp lệ.");
        }

        [HttpGet("DanhSach")]
        public IActionResult XemDanhSachUser()
        {
            var users = _userService.XemTatCaUser();
            return Ok(users);
        }

        [HttpGet("ChiTiet/{idUser}")]
        public IActionResult XemChiTietUser(string idUser)
        {
            var user = _userService.XemChiTietUser(idUser);
            if (user == null)
                return NotFound("Không tìm thấy user");
            return Ok(user);
        }
        [HttpGet("SearchUsers")]
        public IActionResult SearchUsers([FromQuery] string searchTerm)
        {
            var users = _userService.SearchUsers(searchTerm);
            return Ok(users);
        }


        [HttpPost("DangXuat")]
        public IActionResult DangXuat([FromBody] DangXuatRequest request)
        {
            if (string.IsNullOrEmpty(request.Token))
                return BadRequest("Không tìm thấy token");

            bool ketqua = _userService.DangXuat(request.Token);
            if (ketqua)
                return Ok("Đăng xuất thành công");

            return BadRequest("Đăng xuất thất bại");
        }

        [HttpPost("QuenMatKhau")]
        public async Task<IActionResult> QuenMatKhau([FromBody] QuenMatKhauRequest request)
        {
            var result = await _userService.SendResetOtp(request.SDT);
            if (result.Ok) return Ok(new { message = result.Message });
            return BadRequest(new { message = result.Message });
        }

        [HttpPost("VerifyOtp")]
        public IActionResult VerifyOtp([FromBody] XacNhanOtpRequest request)
        {
            bool ok = _userService.VerifyOtp(request.SDT, request.Otp);
            if (ok) return Ok(new { message = "Mã xác thực chính xác." });
            return BadRequest(new { message = "Mã xác thực không đúng hoặc đã hết hạn." });
        }

        [HttpPost("ResetPassword")]
        public IActionResult ResetPassword([FromBody] DatLaiMatKhauRequest request)
        {
            bool ok = _userService.ResetPasswordWithOtp(request.SDT, request.Otp, request.PasswordMoi);
            if (ok) return Ok(new { message = "Đặt lại mật khẩu thành công." });
            return BadRequest(new { message = "Có lỗi xảy ra, vui lòng thử lại." });
        }
    }
}
