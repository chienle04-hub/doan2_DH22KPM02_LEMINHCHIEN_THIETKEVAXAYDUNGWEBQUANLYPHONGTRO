using System;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyPhongTro.Models
{
    public class ChiSoDongHo
    {
        [Key]
        [StringLength(6)]
        public string IdChiSo { get; set; }

        [Required]
        [StringLength(6)]
        public string SoPhong { get; set; }

        [Required]
        public string Loai { get; set; }

        [Required]
        public int ChiSo { get; set; }

        [Required]
        public DateTime NgayNhap { get; set; }

        [Required]
        public bool TrangThai { get; set; }

        [ForeignKey("SoPhong")]
        public virtual Phong Phong { get; set; }
    }
}
