using QuanLyPhongTro.Data;
using QuanLyPhongTro.Models;
using QuanLyPhongTro.DTOs;
using System;
using System.Collections.Generic;
using System.Linq;

namespace QuanLyPhongTro.Services
{
    public class RoleService
    {
        private readonly ApplicationDbContext _context;

        public RoleService(ApplicationDbContext context)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
        }

        // ✅ Thêm Role
        public bool ThemRole(ThemRoleRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.TenRole) || request.TenRole.Length > 50)
                return false;

            if (_context?.Roles == null) return false; // Kiểm tra _context.Roles có null không

            var roleMoi = new Role
            {
                IdRole = CreateIdRole(),
                TenRole = request.TenRole,
                Mota = request.Mota,
                TrangThai = request.TrangThai
            };

            _context.Roles.Add(roleMoi);
            _context.SaveChanges();
            return true;
        }

        // ✅ Sửa Role
        public bool SuaRole(SuaRoleRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.IdRole)) return false;

            if (_context?.Roles == null) return false; // Kiểm tra _context.Roles có null không

            var role = _context.Roles.FirstOrDefault(r => r.IdRole == request.IdRole);
            if (role == null) return false;

            role.TenRole = request.TenRole ?? role.TenRole;
            role.Mota = request.Mota ?? role.Mota;
            role.TrangThai = request.TrangThai;
            _context.SaveChanges();
            return true;
        }

        // ✅ Xóa Role (Chỉ cập nhật TrangThai = false)
        public bool XoaRole(string idRole)
        {
            if (string.IsNullOrWhiteSpace(idRole)) return false;

            if (_context?.Roles == null) return false; // Kiểm tra _context.Roles có null không

            var role = _context.Roles.FirstOrDefault(r => r.IdRole == idRole);
            if (role == null) return false;

            role.TrangThai = false;
            _context.SaveChanges();
            return true;
        }

        // ✅ Xem danh sách Role (Chỉ lấy Role có TrangThai = true)
        public List<Role> XemTatCaRole()
        {
            if (_context?.Roles == null) return new List<Role>(); // Kiểm tra _context.Roles có null không

            return _context.Roles.Where(r => r.TrangThai).ToList();
        }

        // ✅ Tìm kiếm Role theo IdRole hoặc TenRole
        public List<Role> TimKiemRole(string keyword)
        {
            if (string.IsNullOrWhiteSpace(keyword)) return new List<Role>();

            if (_context?.Roles == null) return new List<Role>(); // Kiểm tra _context.Roles có null không

            return _context.Roles
                .Where(r => (r.IdRole.Contains(keyword) || r.TenRole.Contains(keyword)) && r.TrangThai)
                .ToList();
        }

        public Role GetRoleByID(string idRole)
        {
            if(string.IsNullOrWhiteSpace(idRole))
            {
                return null;
            }
            var result = _context.Roles.FirstOrDefault(r => r.IdRole == idRole);
            return result != null ? result : null;
        }

        // Tạo ID Role tự động (VD: ROL12345)
        private string CreateIdRole()
        {
            string newId;
            Random random = new Random();

            do
            {
                int number = random.Next(0, 10000); // Tạo số từ 0000 đến 9999
                newId = "ROL" + number.ToString("D4"); // Format thành 4 chữ số

            } while (_context.Roles.Any(r => r.IdRole == newId)); // Kiểm tra trùng trong DB

            return newId;
        }
    }
}
