using System.ComponentModel.DataAnnotations;
using System.Collections.Generic;

namespace QuanLyPhongTro.Models
{
    public class Phong
    {
        [Key]
        [Required]
        [StringLength(6)]
        public string SoPhong { get; set; }

        [Required]
        public double GiaPhong { get; set; }

        [Required]
        public bool TinhTrang { get; set; }

        [Required]
        public bool TrangThai { get; set; }
    
        // Chỉ số điện nước cũ cho phòng
        public int? ChiSoDienCu { get; set; }
        
        public int? ChiSoNuocCu { get; set; }
    
        public ICollection<User> Users { get; set; } = new List<User>();

        public ICollection<Anh> Anhs { get; set; } = new List<Anh>();
    }
}
