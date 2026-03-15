using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Models;

namespace QuanLyPhongTro.Data
{
    public class ApplicationDbContext : DbContext
    {
        public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base(options)
        {
        }

        // Khai báo DbSet cho từng model
        public DbSet<User> Users { get; set; }
        public DbSet<Phong> Phongs { get; set; }
        public DbSet<DichVu> DichVus { get; set; }
        public DbSet<Anh> Anhs { get; set; }
        public DbSet<Role> Roles { get; set; }
        public DbSet<SuDung> SuDungs { get; set; }
        public DbSet<ThanhToan> ThanhToans { get; set; }
        public DbSet<ChiSoDongHo> ChiSoDongHos { get; set; }
        public DbSet<ThongBao> ThongBaos { get; set; }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            // Cấu hình khóa chính cho bảng SuDung (bảng trung gian)
            modelBuilder.Entity<SuDung>()
                .HasKey(sd => new { sd.IdUser, sd.IdDichVu });

            // Cấu hình quan hệ User - Role
            modelBuilder.Entity<User>()
                .HasOne(u => u.Role)
                .WithMany(r => r.Users)
                .HasForeignKey(u => u.IdRole)
                .OnDelete(DeleteBehavior.Restrict);

            // Cấu hình quan hệ User - Phong
            modelBuilder.Entity<User>()
                .HasOne(u => u.Phong)
                .WithMany(p => p.Users)
                .HasForeignKey(u => u.SoPhong)
                .OnDelete(DeleteBehavior.Restrict);

            // Cấu hình quan hệ Phong - Anh (1:N)
            modelBuilder.Entity<Anh>()
                .HasOne(a => a.Phong)
                .WithMany(p => p.Anhs)
                .HasForeignKey(a => a.SoPhong)
                .OnDelete(DeleteBehavior.Cascade);

            // Cấu hình quan hệ ThanhToan - Phong
            modelBuilder.Entity<ThanhToan>()
                .HasOne(tt => tt.Phong)
                .WithMany()
                .HasForeignKey(tt => tt.SoPhong)
                .OnDelete(DeleteBehavior.Restrict);


            modelBuilder.Entity<ChiSoDongHo>()
                .HasIndex(x => new { x.SoPhong, x.Loai, x.NgayNhap });

            // Cấu hình quan hệ ThongBao - User
            modelBuilder.Entity<ThongBao>()
                .HasOne(tb => tb.UserNhan)
                .WithMany()
                .HasForeignKey(tb => tb.IdUserNhan)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<ThongBao>()
                .HasOne(tb => tb.UserTao)
                .WithMany()
                .HasForeignKey(tb => tb.IdUserTao)
                .IsRequired(false)
                .OnDelete(DeleteBehavior.Restrict);
        }
    }
}
