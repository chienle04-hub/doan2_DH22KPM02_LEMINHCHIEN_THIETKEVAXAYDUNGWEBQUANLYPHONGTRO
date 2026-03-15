using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.Models;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyPhongTro.Services
{
    public class DichVuService
    {
        private readonly ApplicationDbContext _context;

        public DichVuService(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }
        
        // ✅ Thêm dịch vụ
        public bool ThemDichVu(string tenDv, string donVi, double gia)
        {
            if (string.IsNullOrWhiteSpace(tenDv) || string.IsNullOrWhiteSpace(donVi) || gia <= 0)
                return false;

            if (tenDv.Length > 50 || donVi.Length > 5)
                return false;

            var dichVuMoi = new DichVu
            {
                IdDichVu = CreateIdDichVu(),
                TenDv = tenDv,
                DonVi = donVi,
                Gia = gia,
                TrangThai = true
            };

            _context.DichVus.Add(dichVuMoi);
            _context.SaveChanges();
            return true;
        }

        // ✅ Sửa dịch vụ
        public bool SuaDichVu(string idDichVu, string tenDv, string donVi, double gia, bool trangThai)
        {
            var dichVu = _context.DichVus.FirstOrDefault(dv => dv.IdDichVu == idDichVu);
            if (dichVu == null)
                return false;

            dichVu.TenDv = tenDv;
            dichVu.DonVi = donVi;
            dichVu.Gia = gia;
            dichVu.TrangThai = trangThai;

            _context.SaveChanges();
            return true;
        }

        // ✅ Xóa dịch vụ (Cập nhật `TrangThai = false`)
        public bool XoaDichVu(string idDichVu)
        {
            var dichVu = _context.DichVus.FirstOrDefault(dv => dv.IdDichVu == idDichVu);
            if (dichVu == null)
                return false;

            dichVu.TrangThai = false;
            _context.SaveChanges();
            return true;
        }

        // ✅ Xem danh sách dịch vụ (Chỉ hiển thị dịch vụ `TrangThai = true`)
        public List<DichVu> XemTatCaDichVu()
        {
            return _context.DichVus.Where(dv => dv.TrangThai == true).ToList();
        }

        // ✅ Xem chi tiết một dịch vụ
        public DichVu? XemChiTietDichVu(string idDichVu)
        {
            return _context.DichVus.FirstOrDefault(dv => dv.IdDichVu == idDichVu && dv.TrangThai == true);
        }

        // ✅ Hàm tạo ID dịch vụ tự động (VD: DV12345)
        private string CreateIdDichVu()
        {
            string newId;
            Random random = new Random();

            do
            {
                int number = random.Next(0, 10000); // Tạo số từ 0000 đến 9999
                newId = "DV" + number.ToString("D4"); // Format thành 4 chữ số

            } while (_context.DichVus.Any(dv => dv.IdDichVu == newId)); // Kiểm tra trùng trong DB

            return newId;
        }
    }
}
