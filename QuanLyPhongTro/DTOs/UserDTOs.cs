    using System.ComponentModel.DataAnnotations;
    namespace QuanLyPhongTro.DTOs
    {
        public class DangKyRequest
        {
            [Required(ErrorMessage = "SDT không được để trống")]
            [RegularExpression(@"^(0[3|5|7|8|9])([0-9]{8})$", ErrorMessage = "Vui lòng nhập đúng số điện thoại.")]
            public string SDT { get; set; } = string.Empty;

            [Required(ErrorMessage = "Tên người dùng không được để trống")]
            [RegularExpression(@"^[a-zA-Z0-9]*$", ErrorMessage = "Tên người dùng chỉ chứa chữ cái và số")]
            public string TenUser { get; set; } = string.Empty;

            [Required(ErrorMessage = "Mật khẩu không được để trống")]
            [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "CCCD không được để trống")]
            [RegularExpression(@"^\d{12}$", ErrorMessage = "CCCD du 12 so")]
            public string CCCD { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email không được để trống")]
            [EmailAddress(ErrorMessage = "Định dạng Email không hợp lệ")]
            public string Email { get; set; } = string.Empty;
        }

        public class ThemUserRequest
        {
            [Required(ErrorMessage = "SDT không được để trống")]
            [RegularExpression(@"^(0[3|5|7|8|9])([0-9]{8})$", ErrorMessage = "Vui lòng nhập đúng số điện thoại.")]
            public string SDT { get; set; } = string.Empty;

            [Required(ErrorMessage = "Tên người dùng không được để trống")]
            [RegularExpression(@"^[a-zA-Z0-9]*$", ErrorMessage = "Tên người dùng chỉ chứa chữ cái và số")]
            public string TenUser { get; set; } = string.Empty;

            [Required(ErrorMessage = "Mật khẩu không được để trống")]
            [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
            public string Password { get; set; } = string.Empty;

            [Required(ErrorMessage = "CCCD không được để trống")]
            [RegularExpression(@"^\d{12}$", ErrorMessage = "CCCD phải có đúng 12 chữ số")]
            public string CCCD { get; set; } = string.Empty;

            [Required(ErrorMessage = "Số phòng không được để trống")]
            public string SoPhong { get; set; } = string.Empty;

            [Required(ErrorMessage = "Vai trò không được để trống")]
            public string IdRole { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email không được để trống")]
            [EmailAddress(ErrorMessage = "Định dạng Email không hợp lệ")]
            public string Email { get; set; } = string.Empty;
        }
        public class DangNhapRequest
        {
            [Required(ErrorMessage = "SDT không được để trống")]
            [RegularExpression(@"^(0[3|5|7|8|9])([0-9]{8})$", ErrorMessage = "Vui lòng nhập đúng số điện thoại.")]
            public string SDT { get; set; } = string.Empty;

            [Required(ErrorMessage = "Mật khẩu không được để trống")]
            [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
            public string Password { get; set; } = string.Empty;
        }

        public class SuaUserRequest
        {
            [Required(ErrorMessage = "Tên người dùng không được để trống")]
            public string TenUser { get; set; } = string.Empty;

            [Required(ErrorMessage = "Số điện thoại không được để trống")]
            [RegularExpression(@"^(0[3|5|7|8|9])([0-9]{8})$", ErrorMessage = "Vui lòng nhập đúng số điện thoại.")]
            public string SDT { get; set; } = string.Empty;

            [Required(ErrorMessage = "CCCD không được để trống")]
            [RegularExpression(@"^\d{12}$", ErrorMessage = "CCCD phải có đúng 12 chữ số")]
            public string CCCD { get; set; } = string.Empty;

            [Required(ErrorMessage = "Email không được để trống")]
            [EmailAddress(ErrorMessage = "Định dạng Email không hợp lệ")]
            public string Email { get; set; } = string.Empty;
        }


        public class XoaUserRequest
        {
            [Required(ErrorMessage = "ID người dùng không được để trống")]
            [StringLength(6, ErrorMessage = "ID người dùng phải có độ dài 6 ký tự")]
            public string IdUser { get; set; } = string.Empty;

            public bool Force { get; set; } = false;
        }
    public class DoiMatKhauRequest
    {
        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        [RegularExpression(@"^(0[3|5|7|8|9])([0-9]{8})$", ErrorMessage = "Vui lòng nhập đúng số điện thoại.")]
        public string SDT { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu cũ không được để trống")]
        [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
        public string MatKhauCu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu mới không được để trống")]
        [MinLength(6, ErrorMessage = "Mật khẩu mới phải có ít nhất 6 ký tự")]
        [RegularExpression(@"^(?=.*[A-Za-z])(?=.*\d)[A-Za-z\d]{6,}$", ErrorMessage = "Mật khẩu mới phải có ít nhất một chữ cái và một số")]
        public string MatKhauMoi { get; set; } = string.Empty;
    }

    public class DangXuatRequest
    {
        [Required(ErrorMessage = "Token không được để trống")]
        public string Token { get; set; } = string.Empty;
    }

    public class QuenMatKhauRequest
    {
        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        public string SDT { get; set; } = string.Empty;
    }

    public class XacNhanOtpRequest
    {
        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        public string SDT { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mã OTP không được để trống")]
        public string Otp { get; set; } = string.Empty;
    }

    public class DatLaiMatKhauRequest
    {
        [Required(ErrorMessage = "Số điện thoại không được để trống")]
        public string SDT { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mã OTP không được để trống")]
        public string Otp { get; set; } = string.Empty;

        [Required(ErrorMessage = "Mật khẩu mới không được để trống")]
        [MinLength(6, ErrorMessage = "Mật khẩu phải có ít nhất 6 ký tự")]
        public string PasswordMoi { get; set; } = string.Empty;
    }
}

