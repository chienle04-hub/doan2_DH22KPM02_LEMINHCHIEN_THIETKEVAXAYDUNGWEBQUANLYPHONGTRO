using System.ComponentModel.DataAnnotations;

namespace QuanLyPhongTro.DTOs
{
    public class CapNhatPtttRequest
    {
        [Required(ErrorMessage = "IdThanhToan không được để trống")]
        public required string IdThanhToan { get; set; }

        [Required(ErrorMessage = "Phương thức thanh toán không được để trống")]
        public required string Pttt { get; set; }
    }
}
