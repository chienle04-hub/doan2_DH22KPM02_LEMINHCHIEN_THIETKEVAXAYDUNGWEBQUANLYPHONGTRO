using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyPhongTro.Models
{
    public class ThongBao
    {
        [Key]
        [StringLength(20)]
        public string IdThongBao { get; set; }

        [Required]
        [StringLength(255)]
        public string TieuDe { get; set; }

        [Required]
        public string NoiDung { get; set; }

        [Required]
        public DateTime NgayTao { get; set; }

        [Required]
        public bool DaDoc { get; set; }

        [Required]
        [StringLength(6)]
        public string IdUserNhan { get; set; }

        [StringLength(6)]
        public string? IdUserTao { get; set; }

        [Required]
        public string LoaiThongBao { get; set; }

        public string? DuongDan { get; set; }

        [ForeignKey("IdUserNhan")]
        public virtual User UserNhan { get; set; }

        [ForeignKey("IdUserTao")]
        public virtual User? UserTao { get; set; }
    }
}
