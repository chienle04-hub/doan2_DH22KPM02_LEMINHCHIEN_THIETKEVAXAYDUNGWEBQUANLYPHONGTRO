using System.ComponentModel.DataAnnotations;

namespace QuanLyPhongTro.DTOs
{
    public class ThemAnhRequest
    {
        // Không bắt buộc phải truyền DuongDan từ phía front-end,
        // vì giá trị này sẽ được backend tự gán sau khi lưu file.
        [StringLength(255, ErrorMessage = "Đường dẫn tối đa 255 ký tự")]
        public string? DuongDan { get; set; }  // DuongDan có thể là null

        [Required(ErrorMessage = "Số phòng không được để trống")]
        [StringLength(6, ErrorMessage = "Số phòng tối đa 6 ký tự")]
        public required string SoPhong { get; set; }
    }



    public class SuaAnhRequest
    {
        [Required(ErrorMessage = "Mã ảnh không được để trống")]
        [StringLength(6, ErrorMessage = "Mã ảnh tối đa 6 ký tự")]
        public required string IdAnh { get; set; }

        [Required(ErrorMessage = "Đường dẫn ảnh không được để trống")]
        [StringLength(255, ErrorMessage = "Đường dẫn tối đa 255 ký tự")]
        public required string DuongDan { get; set; }
    }

    public class XoaAnhRequest
    {
        [Required(ErrorMessage = "Mã ảnh không được để trống")]
        [StringLength(6, ErrorMessage = "Mã ảnh tối đa 6 ký tự")]
        public required string IdAnh { get; set; }
    }
}
