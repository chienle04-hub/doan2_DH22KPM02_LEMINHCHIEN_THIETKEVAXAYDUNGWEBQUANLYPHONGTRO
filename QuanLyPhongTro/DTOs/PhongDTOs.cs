using System.ComponentModel.DataAnnotations;

namespace QuanLyPhongTro.DTOs
{
    public class ThemPhongRequest
    {
        [Required(ErrorMessage = "Số phòng không được để trống")]
        [StringLength(6, ErrorMessage = "Số phòng tối đa 6 ký tự")]
        public string SoPhong { get; set; } = string.Empty;

        [Required(ErrorMessage = "Giá phòng không được để trống")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phòng phải lớn hơn 0")]
        public double GiaPhong { get; set; }

        [Required(ErrorMessage = "Tình trạng không được để trống")]
        public bool TinhTrang { get; set; }
    }

    public class SuaPhongRequest
    {
        [Required(ErrorMessage = "Số phòng không được để trống")]
        [StringLength(6, ErrorMessage = "Số phòng tối đa 6 ký tự")]
        public string SoPhong { get; set; } = string.Empty;

        [Required(ErrorMessage = "Giá phòng không được để trống")]
        [Range(0, double.MaxValue, ErrorMessage = "Giá phòng phải lớn hơn 0")]
        public double GiaPhong { get; set; }

        [Required(ErrorMessage = "Tình trạng không được để trống")]
        public bool TinhTrang { get; set; }

        [Required(ErrorMessage = "Trạng thái không được để trống")]
        public bool TrangThai { get; set; }
    }

    public class XoaPhongRequest
    {
        [Required(ErrorMessage = "Số phòng không được để trống")]
        [StringLength(6, ErrorMessage = "Số phòng tối đa 6 ký tự")]
        public string SoPhong { get; set; } = string.Empty;
    }
}
