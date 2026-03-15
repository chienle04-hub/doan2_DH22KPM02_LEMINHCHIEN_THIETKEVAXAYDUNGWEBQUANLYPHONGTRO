using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyPhongTro.Models
{
    public class Anh
    {
        [Key]
        [StringLength(6)]
        public string IdAnh { get; set; } 

        [Required]
        [StringLength(255)]
        public string DuongDan { get; set; }

        [Required]
        public DateTime NgayUp { get; set; }

        [Required]
        public bool TrangThai { get; set; }

        [Required]
        [StringLength(6)]
        public string SoPhong { get; set; } 

        [ForeignKey("SoPhong")]
        public virtual Phong Phong { get; set; }
    }
}
