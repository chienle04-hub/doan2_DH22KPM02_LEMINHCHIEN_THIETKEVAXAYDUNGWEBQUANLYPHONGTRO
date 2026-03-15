using System.ComponentModel.DataAnnotations;

namespace QuanLyPhongTro.DTOs
{
    public class ThemRoleRequest
    {
        [Required(ErrorMessage = "Tên role không được để trống")]
        [StringLength(50, ErrorMessage = "Tên role tối đa 50 ký tự")]
        public required string TenRole { get; set; }

        public string? Mota { get; set; }

        [Required(ErrorMessage = "Trạng thái không được để trống")]
        public bool TrangThai { get; set; } = true;
    }

    public class SuaRoleRequest
    {
        [Required(ErrorMessage = "Mã role không được để trống")]
        [StringLength(6, ErrorMessage = "Mã role tối đa 6 ký tự")]
        public required string IdRole { get; set; }

        [Required(ErrorMessage = "Tên role không được để trống")]
        [StringLength(50, ErrorMessage = "Tên role tối đa 50 ký tự")]
        public required string TenRole { get; set; }

        public string? Mota { get; set; }

        [Required(ErrorMessage = "Trạng thái không được để trống")]
        public bool TrangThai { get; set; }
    }

    public class XoaRoleRequest
    {
        [Required(ErrorMessage = "Mã role không được để trống")]
        [StringLength(6, ErrorMessage = "Mã role tối đa 6 ký tự")]
        public required string IdRole { get; set; }
    }
}
