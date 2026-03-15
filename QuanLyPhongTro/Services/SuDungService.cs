using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.DTOs;
using QuanLyPhongTro.Models;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace QuanLyPhongTro.Services
{
    public class SuDungService
    {
        private readonly ApplicationDbContext _context;

        public SuDungService(ApplicationDbContext context)
        {
            _context = context;
        }

        // Tạo mới bản ghi SuDung
        public async Task<SuDungResponse> CreateSuDungAsync(CreateSuDungRequest request)
        {
            if (request == null)
                throw new Exception("Dữ liệu không hợp lệ.");

            var dv = await _context.DichVus.FirstOrDefaultAsync(x => x.IdDichVu == request.IdDichVu && x.TrangThai == true);
            if (dv == null)
                throw new Exception("Không tìm thấy dịch vụ.");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.IdUser == request.IdUser && u.TrangThai == true);
            if (user == null)
                throw new Exception("Không tìm thấy người dùng.");

            var existed = await _context.SuDungs.FirstOrDefaultAsync(x => x.IdUser == request.IdUser && x.IdDichVu == request.IdDichVu);
            if (existed != null)
                throw new Exception("Dịch vụ đã tồn tại cho người dùng này.");

            var suDung = new SuDung
            {
                IdUser = request.IdUser,
                IdDichVu = request.IdDichVu,
                SoLuong = request.SoLuong,
                TuNgay = request.TuNgay
            };

            _context.SuDungs.Add(suDung);
            await _context.SaveChangesAsync();

            return new SuDungResponse
            {
                IdUser = suDung.IdUser,
                IdDichVu = suDung.IdDichVu,
                SoLuong = suDung.SoLuong,
                TuNgay = suDung.TuNgay
            };
        }

        // Lấy danh sách tất cả bản ghi SuDung
        public async Task<List<SuDungResponse>> GetAllSuDungAsync()
        {
            var list = await _context.SuDungs.ToListAsync();
            var result = new List<SuDungResponse>();

            foreach (var sd in list)
            {
                result.Add(new SuDungResponse
                {
                    IdUser = sd.IdUser,
                    IdDichVu = sd.IdDichVu,
                    SoLuong = sd.SoLuong,
                    TuNgay = sd.TuNgay
                });
            }
            return result;
        }

        // Lấy thông tin SuDung theo cặp khóa (IdUser và IdDichVu)
        public async Task<SuDungResponse> GetSuDungAsync(string idUser, string idDichVu)
        {
            var sd = await _context.SuDungs.FirstOrDefaultAsync(x => x.IdUser == idUser && x.IdDichVu == idDichVu);
            if (sd == null)
                throw new Exception("Không tìm thấy thông tin sử dụng.");

            return new SuDungResponse
            {
                IdUser = sd.IdUser,
                IdDichVu = sd.IdDichVu,
                SoLuong = sd.SoLuong,
                TuNgay = sd.TuNgay
            };
        }

        // Cập nhật thông tin SuDung
        public async Task<SuDungResponse> UpdateSuDungAsync(CreateSuDungRequest request)
        {
            if (request == null)
                throw new Exception("Dữ liệu không hợp lệ.");

            var dv = await _context.DichVus.FirstOrDefaultAsync(x => x.IdDichVu == request.IdDichVu && x.TrangThai == true);
            if (dv == null)
                throw new Exception("Không tìm thấy dịch vụ.");

            var sd = await _context.SuDungs.FirstOrDefaultAsync(x => x.IdUser == request.IdUser && x.IdDichVu == request.IdDichVu);
            if (sd == null)
                throw new Exception("Không tìm thấy bản ghi sử dụng.");

            sd.SoLuong = request.SoLuong;
            sd.TuNgay = request.TuNgay;

            await _context.SaveChangesAsync();

            return new SuDungResponse
            {
                IdUser = sd.IdUser,
                IdDichVu = sd.IdDichVu,
                SoLuong = sd.SoLuong,
                TuNgay = sd.TuNgay
            };
        }

        // Xóa bản ghi SuDung theo idUser (xóa tất cả dịch vụ của user)
        public async Task<bool> DeleteSuDungAsync(string idUser)
        {
            var list = await _context.SuDungs.Where(x => x.IdUser == idUser).ToListAsync();
            if (list == null || list.Count == 0)
                throw new Exception("Không tìm thấy bản ghi sử dụng.");

            _context.SuDungs.RemoveRange(list);
            await _context.SaveChangesAsync();
            return true;
        }
    }
}
