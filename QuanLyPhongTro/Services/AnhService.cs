using Microsoft.AspNetCore.Http;
using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.Models;
using System.IO;
using QuanLyPhongTro.DTOs;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Threading.Tasks;

namespace QuanLyPhongTro.Services
{
    public class AnhService
    {
        private readonly ApplicationDbContext _context;
        private readonly string _uploadPath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot/uploads");

        public AnhService(ApplicationDbContext context)
        {
            _context = context;
            if (!Directory.Exists(_uploadPath))
            {
                Directory.CreateDirectory(_uploadPath);
            }
        }

        // Phiên bản đồng bộ (Sync) dùng khi không upload file (nếu cần)
        public bool ThemAnh(string duongDan, string soPhong)
        {
            try
            {
                var phong = _context.Phongs.FirstOrDefault(p => p.SoPhong == soPhong);
                if (phong == null)
                    return false;

                var anhMoi = new Anh
                {
                    IdAnh = CreateIdAnh(),
                    DuongDan = duongDan,
                    NgayUp = DateTime.Now,
                    SoPhong = soPhong,
                    Phong = phong,
                    TrangThai = true
                };

                _context.Anhs.Add(anhMoi);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi thêm ảnh: {ex.Message}");
                throw;
            }
        }

        // Phiên bản đồng bộ sửa ảnh (nếu không upload file mới)
        public bool SuaAnh(string idAnh, string duongDanMoi)
        {
            var anh = _context.Anhs.FirstOrDefault(a => a.IdAnh == idAnh && a.TrangThai);
            if (anh == null)
                return false;

            anh.DuongDan = duongDanMoi;
            _context.SaveChanges();
            return true;
        }

        // Thêm ảnh async (upload file)
        public async Task<bool> ThemAnhAsync(string soPhong, IFormFile file)
        {
            try
            {
                var phong = await _context.Phongs.FirstOrDefaultAsync(p => p.SoPhong == soPhong);
                if (phong == null)
                    return false;

                // Tạo tên file độc nhất
                var fileName = $"{Guid.NewGuid()}_{Path.GetFileName(file.FileName)}";
                var filePath = Path.Combine(_uploadPath, fileName);

                // Lưu file vào thư mục uploads
                using (var stream = new FileStream(filePath, FileMode.Create))
                {
                    await file.CopyToAsync(stream);
                }

                var anhMoi = new Anh
                {
                    IdAnh = CreateIdAnh(),
                    DuongDan = $"/uploads/{fileName}",
                    NgayUp = DateTime.Now,
                    SoPhong = soPhong,
                    Phong = phong,
                    TrangThai = true
                };

                _context.Anhs.Add(anhMoi);
                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi thêm ảnh: {ex.Message}");
                throw;
            }
        }

        public bool XoaAnh(string idAnh)
        {
            try
            {
                var anh = _context.Anhs.FirstOrDefault(a => a.IdAnh == idAnh && a.TrangThai);
                if (anh == null)
                    return false;

                // Xóa file vật lý
                var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", anh.DuongDan.TrimStart('/'));
                if (System.IO.File.Exists(filePath))
                {
                    System.IO.File.Delete(filePath);
                }

                // Xóa trong database
                _context.Anhs.Remove(anh);
                _context.SaveChanges();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi xóa ảnh: {ex.Message}");
                return false;
            }
        }

        public List<Anh> LayTatCaAnhTheoPhong(string soPhong)
        {
            return _context.Anhs
                .Where(a => a.SoPhong == soPhong && a.TrangThai)
                .ToList();
        }

        public Anh LayAnhTheoId(string idAnh)
        {
            return _context.Anhs.FirstOrDefault(a => a.IdAnh == idAnh && a.TrangThai);
        }

        public bool KiemTraTonTai(string idAnh)
        {
            return _context.Anhs.Any(a => a.IdAnh == idAnh && a.TrangThai);
        }

        // Sửa ảnh
        public async Task<bool> SuaAnhAsync(string idAnh, IFormFile file)
        {
            try
            {
                var anh = await _context.Anhs.FirstOrDefaultAsync(a => a.IdAnh == idAnh && a.TrangThai);
                if (anh == null)
                    return false;

                if (file != null && file.Length > 0)
                {
                    // Xóa file cũ nếu có
                    if (!string.IsNullOrEmpty(anh.DuongDan))
                    {
                        var oldFilePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", anh.DuongDan.TrimStart('/'));
                        if (File.Exists(oldFilePath))
                        {
                            File.Delete(oldFilePath);
                        }
                    }

                    // Lưu file mới
                    var uploadsFolder = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", "uploads", "anh");
                    if (!Directory.Exists(uploadsFolder))
                        Directory.CreateDirectory(uploadsFolder);

                    var fileName = $"{Guid.NewGuid()}{Path.GetExtension(file.FileName)}";
                    var filePath = Path.Combine(uploadsFolder, fileName);

                    using (var stream = new FileStream(filePath, FileMode.Create))
                    {
                        await file.CopyToAsync(stream);
                    }

                    // Cập nhật đường dẫn file
                    anh.DuongDan = $"/uploads/anh/{fileName}";
                }

                await _context.SaveChangesAsync();
                return true;
            }
            catch (Exception ex)
            {
                Console.WriteLine($"Lỗi khi sửa ảnh: {ex.Message}");
                return false;
            }
        }

        // Xem ảnh theo phòng
        public List<Anh> XemAnhTheoPhong(string soPhong)
        {
            return _context.Anhs
                .Where(a => a.SoPhong == soPhong && a.TrangThai)
                .ToList();
        }

        private string CreateIdAnh()
        {
            string newId;
            do
            {
                newId = $"A{Guid.NewGuid().ToString("N").Substring(0, 5)}";
            } while (_context.Anhs.Any(a => a.IdAnh == newId));

            return newId;
        }
    }
}
