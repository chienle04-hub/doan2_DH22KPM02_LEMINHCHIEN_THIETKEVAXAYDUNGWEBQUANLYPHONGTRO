using System.ComponentModel.DataAnnotations;

namespace QuanLyPhongTro.Models
{
    public class Role
    {
        [Key]
        [Required]
        [StringLength(6)]
        public string IdRole { get; set; }

        [Required]
        [StringLength(100)]
        public string TenRole { get; set; }

        [Required]
        public string Mota { get; set; }

        [Required]
        public bool TrangThai { get; set; }

        public virtual ICollection<User> Users { get; set; } = new List<User>();
    }
}
