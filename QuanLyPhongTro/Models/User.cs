using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace QuanLyPhongTro.Models
{
    public class User
    {
        [Key]
        [StringLength(6)]
        [Required]
        public string IdUser { get; set; }

        [Required]
        [StringLength(100)]
        public string HoTen { get; set; }

        [Required]
        [StringLength(12)]
        public string Sdt { get; set; }

        [Required]
        [StringLength(15)]
        public string Cccd { get; set; }

        [Required]
        public byte[] HashPassword { get; set; }

        [Required]
        public byte[] Salt { get; set; }

        [Required]
        public DateTime NgayBd { get; set; }

        [Required]
        public DateTime NgayKt { get; set; }

        [Required]
        [StringLength(6)]
        public string IdRole { get; set; }

        [Required]
        public bool TrangThai { get; set; }

        [Required]
        [StringLength(6)]
        public string SoPhong { get; set; }

        [StringLength(100)]
        public string? Email { get; set; }

        [StringLength(10)]
        public string? ResetOtp { get; set; }

        public DateTime? ResetOtpExpiry { get; set; }

        [ForeignKey("IdRole")]
        public virtual Role Role { get; set; }

        [ForeignKey("SoPhong")]
        public virtual Phong Phong { get; set; }
        public virtual ICollection<SuDung> SuDungs { get; set; } = new List<SuDung>();
    }
}
