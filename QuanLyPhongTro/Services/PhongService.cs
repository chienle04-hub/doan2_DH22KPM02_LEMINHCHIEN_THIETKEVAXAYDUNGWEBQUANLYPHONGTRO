using QuanLyPhongTro.Data;
using QuanLyPhongTro.Models;
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;

public class PhongService
{
    private readonly ApplicationDbContext _context;

    public PhongService(ApplicationDbContext context)
    {
        _context = context;
    }

    // ✅ Thêm phòng
    public bool ThemPhong(string soPhong, double giaPhong, bool tinhTrang)
    {
        if (_context.Phongs.Any(p => p.SoPhong == soPhong))
        {
            return false;
        }

        Phong phongMoi = new Phong
        {
            SoPhong = soPhong,
            GiaPhong = giaPhong,
            TinhTrang = tinhTrang,
            TrangThai = true // Mặc định phòng mới khả dụng
        };

        _context.Phongs.Add(phongMoi);
        _context.SaveChanges();
        return true;
    }

    public (bool Ok, bool RequiresConfirm, object? Payload) XoaPhong(string soPhong, bool force)
    {
        soPhong = (soPhong ?? string.Empty).Trim();

        var phong = _context.Phongs.FirstOrDefault(p => p.SoPhong == soPhong);
        if (phong == null)
            return (false, false, null);

        var usersInRoom = _context.Users.Where(u => u.SoPhong == soPhong).ToList();
        var activeUsers = usersInRoom.Where(u => u.TrangThai).ToList();

        var chiSoByRoom = _context.ChiSoDongHos.Where(cs => cs.SoPhong == soPhong).ToList();
        var anhByRoom = _context.Anhs.Where(a => a.SoPhong == soPhong).ToList();
        var thanhToanByRoom = _context.ThanhToans.Where(tt => tt.SoPhong == soPhong).ToList();

        var userIds = usersInRoom.Select(u => u.IdUser).Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
        var thanhToanByUsers = userIds.Count == 0
            ? new List<ThanhToan>()
            : _context.ThanhToans.Where(tt => userIds.Contains(tt.IdUser)).ToList();
        var thanhToanAll = thanhToanByRoom
            .Concat(thanhToanByUsers)
            .GroupBy(x => x.IdThanhToan)
            .Select(g => g.First())
            .ToList();
        var thongBaoByUsers = userIds.Count == 0
            ? new List<ThongBao>()
            : _context.ThongBaos.Where(tb => userIds.Contains(tb.IdUserNhan) || userIds.Contains(tb.IdUserTao)).ToList();

        var hasRelated = usersInRoom.Any() || chiSoByRoom.Any() || anhByRoom.Any() || thongBaoByUsers.Any() || thanhToanAll.Any();

        if (hasRelated && !force)
        {
            var tenants = activeUsers.Select(u => new
            {
                idUser = u.IdUser,
                hoTen = u.HoTen,
                sdt = u.Sdt
            }).ToList();

            return (false, true, new
            {
                code = "ROOM_DELETE_CONFIRM",
                message = $"Bạn có chắc muốn xóa phòng {soPhong}? Thao tác này sẽ xóa phòng và toàn bộ dữ liệu liên quan (người dùng, ảnh, chỉ số, thông báo, phiếu thu/thanh toán).",
                tenantCount = tenants.Count,
                imageCount = anhByRoom.Count,
                chiSoCount = chiSoByRoom.Count,
                thongBaoCount = thongBaoByUsers.Count,
                phieuThuCount = thanhToanAll.Count,
                tenants
            });
        }

        if (thongBaoByUsers.Any())
            _context.ThongBaos.RemoveRange(thongBaoByUsers);

        // Xóa phiếu thu/thanh toán trước (do FK Restrict tới User/Phong/SuDung)
        if (thanhToanAll.Any())
            _context.ThanhToans.RemoveRange(thanhToanAll);

        // Xóa sử dụng theo user trong phòng sau khi đã xóa ThanhToan
        if (usersInRoom.Any())
        {
            var userIdsForDelete = usersInRoom.Select(u => u.IdUser).Where(x => !string.IsNullOrWhiteSpace(x)).ToList();
            if (userIdsForDelete.Count > 0)
            {
                var suDungsByUsers = _context.SuDungs.Where(sd => userIdsForDelete.Contains(sd.IdUser)).ToList();
                if (suDungsByUsers.Any())
                    _context.SuDungs.RemoveRange(suDungsByUsers);
            }
        }

        if (chiSoByRoom.Any())
            _context.ChiSoDongHos.RemoveRange(chiSoByRoom);

        if (anhByRoom.Any())
        {
            foreach (var a in anhByRoom)
            {
                var duongDan = (a.DuongDan ?? string.Empty).Trim();
                if (!string.IsNullOrWhiteSpace(duongDan))
                {
                    var filePath = Path.Combine(Directory.GetCurrentDirectory(), "wwwroot", duongDan.TrimStart('/'));
                    if (File.Exists(filePath))
                    {
                        File.Delete(filePath);
                    }
                }
            }

            _context.Anhs.RemoveRange(anhByRoom);
        }

        if (usersInRoom.Any())
            _context.Users.RemoveRange(usersInRoom);

        _context.Phongs.Remove(phong);
        _context.SaveChanges();

        return (true, false, new { message = "Xóa phòng thành công" });
    }

    // ✅ Sửa phòng
    public bool SuaPhong(string soPhong, double giaPhong, bool tinhTrang, bool trangThai)
    {
        var phong = _context.Phongs.FirstOrDefault(p => p.SoPhong == soPhong);
        if (phong == null) return false;

        phong.GiaPhong = giaPhong;
        phong.TinhTrang = tinhTrang;
        phong.TrangThai = trangThai;

        _context.SaveChanges();
        return true;
    }

    // ✅ Xem tất cả phòng (BỎ PHÒNG `TrangThai = false`)
    public List<Phong> XemTatCaPhong()
    {
        return _context.Phongs.Where(p => p.TrangThai == true).ToList();
    }

    // ✅ Xem danh sách phòng đã thuê (TrangThai = true)
    public List<Phong> XemDanhSachPhongDaThue()
    {
        return _context.Phongs.Where(p => p.TinhTrang == true && p.TrangThai == true).ToList();
    }

    // ✅ Xem chi tiết một phòng (Chỉ lấy phòng có `TrangThai = true`)
    public Phong? XemChiTietPhong(string soPhong)
    {
        return _context.Phongs.FirstOrDefault(p => p.SoPhong == soPhong && p.TrangThai == true);
    }

    // ✅ Tìm kiếm phòng (Chỉ lấy phòng có `TrangThai = true`)
    public List<Phong> TimKiemPhong(string? soPhong, double? giaPhong, bool? tinhTrang)
    {
        var query = _context.Phongs.Where(p => p.TrangThai == true).AsQueryable();

        if (!string.IsNullOrEmpty(soPhong))
        {
            query = query.Where(p => p.SoPhong.Contains(soPhong));
        }

        if (giaPhong.HasValue)
        {
            query = query.Where(p => p.GiaPhong == giaPhong.Value);
        }

        if (tinhTrang.HasValue)
        {
            query = query.Where(p => p.TinhTrang == tinhTrang.Value);
        }

        return query.ToList();
    }

    public List<Phong> XemTatCaPhongWithImage()
    {
        return _context.Phongs
            .Where(p => p.TrangThai == true)
            .Select(p => new Phong
            {
                SoPhong = p.SoPhong,
                GiaPhong = p.GiaPhong,
                TinhTrang = p.TinhTrang,
                TrangThai = p.TrangThai,
                Anhs = _context.Anhs
                    .Where(a => a.SoPhong == p.SoPhong && a.TrangThai)
                    .Take(1) // Chỉ lấy 1 ảnh đầu tiên
                    .ToList()
            })
            .ToList();
    }

    public List<Phong> XemDanhSachPhongChuaThue()
    {
        return _context.Phongs
            .Where(p => p.TrangThai == true && p.TinhTrang == false)
            .Select(p => new Phong
            {
                SoPhong = p.SoPhong,
                GiaPhong = p.GiaPhong,
                TinhTrang = p.TinhTrang,
                TrangThai = p.TrangThai,
                Anhs = _context.Anhs
                    .Where(a => a.SoPhong == p.SoPhong && a.TrangThai)
                    .Take(1) // Chỉ lấy 1 ảnh đầu tiên
                    .ToList()
            })
            .ToList();
    }
}
