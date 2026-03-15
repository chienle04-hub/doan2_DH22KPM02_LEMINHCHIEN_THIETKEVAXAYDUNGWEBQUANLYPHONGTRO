using System.ComponentModel.DataAnnotations;

namespace QuanLyPhongTro.DTOs
{
    public class UpdateDaThanhToanRequest
    {
        [Required(ErrorMessage = "Id phiếu thanh toán không được để trống")]
        public string IdThanhToan { get; set; }

        [Required(ErrorMessage = "Trạng thái 'Đã thanh toán' không được để trống")]
        public bool DaThanhToan { get; set; }
    }
}
    