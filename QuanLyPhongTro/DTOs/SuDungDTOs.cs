using System;
using System.ComponentModel.DataAnnotations;

namespace QuanLyPhongTro.DTOs
{
    // DTO dùng để tạo mới một bản ghi SuDung
    public class CreateSuDungRequest
    {
        [Required(ErrorMessage = "ID người dùng không được để trống")]
        [StringLength(6, ErrorMessage = "ID người dùng phải có 6 ký tự")]
        public string IdUser { get; set; } = string.Empty;

        [Required(ErrorMessage = "ID dịch vụ không được để trống")]
        [StringLength(6, ErrorMessage = "ID dịch vụ phải có 6 ký tự")]
        public string IdDichVu { get; set; } = string.Empty;

        [Required(ErrorMessage = "Số lượng không được để trống")]
        [Range(1, int.MaxValue, ErrorMessage = "Số lượng phải lớn hơn 0")]
        public int SoLuong { get; set; }

        [Required(ErrorMessage = "Từ ngày không được để trống")]
        public DateTime TuNgay { get; set; }
    }

    // DTO dùng để trả về thông tin SuDung
    public class SuDungResponse
    {
        public string IdUser { get; set; } = string.Empty;
        public string IdDichVu { get; set; } = string.Empty;
        public int SoLuong { get; set; }
        public DateTime TuNgay { get; set; }
    }
}
