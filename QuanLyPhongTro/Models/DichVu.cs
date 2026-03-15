using System.ComponentModel.DataAnnotations;

namespace QuanLyPhongTro.Models
{
    public class DichVu
    {
        [Key]
        [Required]
        [StringLength(6)]
        public string IdDichVu { get; set; }

        [Required]
        [StringLength(100)]
        public string TenDv { get; set; }

        [Required]
        public string DonVi { get; set; }

        [Required]
        public double Gia { get; set; }

        [Required]
        public bool TrangThai { get; set; }
        public virtual ICollection<SuDung> SuDungs { get; set; } = new List<SuDung>();
    }
}
