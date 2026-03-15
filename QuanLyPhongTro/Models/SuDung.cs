 using System;
 using System.ComponentModel.DataAnnotations;
 using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyPhongTro.Models
{
    public class SuDung
    {
        [Required]
        [StringLength(6)]
        public string IdUser { get; set; }

        [Required]
        [StringLength(6)]
        public string IdDichVu { get; set; }

        [Required]
        public int SoLuong { get; set; }

        [Required]
        public DateTime TuNgay { get; set; }

        [ForeignKey("IdUser")]
        public virtual User User { get; set; }

        [ForeignKey("IdDichVu")]
        public virtual DichVu DichVu { get; set; }
    }
}
