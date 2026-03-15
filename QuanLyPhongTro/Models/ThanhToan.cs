using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyPhongTro.Models
{
    public class ThanhToan
    {
        [Key]
        [StringLength(6)]
        public string IdThanhToan { get; set; }

        [Required]
        [StringLength(6)]
        public string SoPhong { get; set; }

        [Required]
        [StringLength(6)]
        public string IdUser { get; set; }

        [Required]
        public DateTime NgayTt { get; set; }

        [Required]
        public DateTime TuNgay { get; set; }

        [Required]
        public DateTime DenNgay { get; set; }

        [Required]
        public double TongTien { get; set; }

        [Required]
        public bool DaThanhToan { get; set; }

        [Required]
        public string Pttt { get; set; }

        [Required]
        public bool TrangThai { get; set; }

        public double? GiaPhongSnapshot { get; set; }
        public double? DonGiaDienSnapshot { get; set; }
        public double? DonGiaNuocSnapshot { get; set; }
        public double? TienDichVuKhacSnapshot { get; set; }

        [ForeignKey("SoPhong")]
        public virtual Phong Phong { get; set; }

        [ForeignKey("IdUser")]
        public virtual User User { get; set; }

    }
}
