using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.DTOs;
using QuanLyPhongTro.Models;
using System;
using System.Globalization;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace QuanLyPhongTro.Services
{
    public class ThanhToanService
    {
        private readonly ApplicationDbContext _context;

        public ThanhToanService(ApplicationDbContext context)
        {
            _context = context;
        }

        private static string NormalizeTenDichVu(string ten)
        {
            if (string.IsNullOrWhiteSpace(ten))
                return string.Empty;

            var s = ten.Trim().ToLowerInvariant();
            var normalized = s.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in normalized)
            {
                var uc = CharUnicodeInfo.GetUnicodeCategory(c);
                if (uc != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        private async Task<DichVu?> TimDichVuTheoTenAsync(string tenDichVu)
        {
            var target = NormalizeTenDichVu(tenDichVu);
            var list = await _context.DichVus.Where(dv => dv.TrangThai == true).ToListAsync();
            return list.FirstOrDefault(dv => NormalizeTenDichVu(dv.TenDv) == target);
        }

        // Lấy giá dịch vụ (điện, nước, v.v.) theo tên
        private async Task<double> LayGiaDichVuAsync(string tenDichVu)
        {
            var dichVu = await TimDichVuTheoTenAsync(tenDichVu);
            if (dichVu == null)
                throw new Exception($"Không tìm thấy dịch vụ: {tenDichVu}");

            return dichVu.Gia;
        }

        private static string TaoId6KyTu()
        {
            return Guid.NewGuid().ToString("N").Substring(0, 6).ToUpperInvariant();
        }

        private async Task<(int chiSoCu, int soTieuThu)> TinhSoTieuThuTuChiSoAsync(string soPhong, string tenDichVu, int chiSoMoi)
        {
            if (chiSoMoi < 0)
                throw new Exception($"Chỉ số {tenDichVu} mới phải >= 0");

            var dichVu = await TimDichVuTheoTenAsync(tenDichVu);
            if (dichVu == null)
                throw new Exception($"Không tìm thấy dịch vụ: {tenDichVu}");

            int chiSoCu;
            try
            {
                chiSoCu = await _context.ChiSoDongHos
                    .Where(x => x.SoPhong == soPhong && x.Loai == tenDichVu)
                    .OrderByDescending(x => x.NgayNhap)
                    .ThenByDescending(x => x.IdChiSo)
                    .Select(x => x.ChiSo)
                    .FirstOrDefaultAsync();
            }
            catch
            {
                chiSoCu = 0;
            }

            var soTieuThu = chiSoMoi - chiSoCu;

            if (soTieuThu < 0)
                throw new Exception($"Chỉ số {tenDichVu} mới ({chiSoMoi}) không được nhỏ hơn chỉ số cũ ({chiSoCu}).");

            return (chiSoCu, soTieuThu);
        }

        private async Task CapNhatChiSoMoiAsync(string soPhong, string tenDichVu, int chiSoMoi)
        {
            var user = await _context.Users.FirstOrDefaultAsync(u => u.SoPhong == soPhong && u.TrangThai == true);
            if (user == null)
                throw new Exception($"Không tìm thấy user đang thuê phòng {soPhong}.");

            var dichVu = await TimDichVuTheoTenAsync(tenDichVu);
            if (dichVu == null)
                throw new Exception($"Không tìm thấy dịch vụ: {tenDichVu}");

            string newIdChiSo;
            do
            {
                newIdChiSo = TaoId6KyTu();
            } while (await _context.ChiSoDongHos.AnyAsync(c => c.IdChiSo == newIdChiSo));

            _context.ChiSoDongHos.Add(new ChiSoDongHo
            {
                IdChiSo = newIdChiSo,
                SoPhong = soPhong,
                Loai = tenDichVu,
                ChiSo = chiSoMoi,
                NgayNhap = DateTime.Now,
                TrangThai = true
            });

            // Gộp SaveChangesAsync, cải thiện hiệu suất Database
            var canXoa = await _context.ChiSoDongHos
                .Where(x => x.SoPhong == soPhong && x.Loai == tenDichVu)
                .OrderByDescending(x => x.NgayNhap)
                .ThenByDescending(x => x.IdChiSo)
                .Skip(5)
                .ToListAsync();

            if (canXoa.Count > 0)
            {
                _context.ChiSoDongHos.RemoveRange(canXoa);
            }

            var suDung = await _context.SuDungs.FirstOrDefaultAsync(s => s.IdUser == user.IdUser && s.IdDichVu == dichVu.IdDichVu);
            if (suDung == null)
            {
                suDung = new SuDung
                {
                    IdUser = user.IdUser,
                    IdDichVu = dichVu.IdDichVu,
                    SoLuong = chiSoMoi,
                    TuNgay = DateTime.Now
                };
                _context.SuDungs.Add(suDung);
            }
            else
            {
                suDung.SoLuong = chiSoMoi;
                suDung.TuNgay = DateTime.Now;
            }

            await _context.SaveChangesAsync(); // Chỉ cần 1 lần Save duy nhất ở cuối hàm
        }

        public async Task<(int chiSoDienCu, int chiSoNuocCu)> LayChiSoCuAsync(string soPhong)
        {
            if (string.IsNullOrWhiteSpace(soPhong))
                return (0, 0);

            var soPhongStr = soPhong.Trim();

            var chiSoDienCu = await _context.ChiSoDongHos
                .Where(x => x.SoPhong == soPhongStr && x.Loai == "Dien")
                .OrderByDescending(x => x.NgayNhap)
                .ThenByDescending(x => x.IdChiSo)
                .Select(x => x.ChiSo)
                .FirstOrDefaultAsync();

            var chiSoNuocCu = await _context.ChiSoDongHos
                .Where(x => x.SoPhong == soPhongStr && x.Loai == "Nuoc")
                .OrderByDescending(x => x.NgayNhap)
                .ThenByDescending(x => x.IdChiSo)
                .Select(x => x.ChiSo)
                .FirstOrDefaultAsync();

            return (chiSoDienCu, chiSoNuocCu);
        }

        public async Task CapNhatChiSoCuAsync(CapNhatChiSoCuRequest request)
        {
            if (request == null)
                throw new Exception("Dữ liệu không hợp lệ.");

            if (string.IsNullOrWhiteSpace(request.SoPhong))
                throw new Exception("Số phòng không được để trống.");

            var soPhongStr = request.SoPhong.Trim();

            await CapNhatChiSoMoiAsync(soPhongStr, "Dien", request.ChiSoDienCu);
            await CapNhatChiSoMoiAsync(soPhongStr, "Nuoc", request.ChiSoNuocCu);
        }

        // Hàm tính tổng tiền cho 1 phòng (chỉ tính, không lưu DB)
        public async Task<double> TinhTongTienPhongAsync(CapNhatThanhToanRequest request)
        {
            // Lấy giá phòng
            var phong = await _context.Phongs.FirstOrDefaultAsync(p => p.SoPhong == request.SoPhong);
            if (phong == null)
                throw new Exception("Không tìm thấy thông tin phòng.");

            double giaPhong = phong.GiaPhong;

            // Lấy giá dịch vụ Điện, Nước (ví dụ)
            double giaDien = await LayGiaDichVuAsync("Dien");
            double giaNuoc = await LayGiaDichVuAsync("Nuoc");

            int soDien;
            if (request.SoDien.HasValue)
            {
                soDien = request.SoDien.Value;
            }
            else if (request.ChiSoDienMoi.HasValue)
            {
                var (_, tieuThuDien) = await TinhSoTieuThuTuChiSoAsync(request.SoPhong, "Dien", request.ChiSoDienMoi.Value);
                soDien = tieuThuDien;
            }
            else
            {
                throw new Exception("Vui lòng nhập chỉ số điện mới.");
            }

            int soNuoc;
            if (request.SoNuoc.HasValue)
            {
                soNuoc = request.SoNuoc.Value;
            }
            else if (request.ChiSoNuocMoi.HasValue)
            {
                var (_, tieuThuNuoc) = await TinhSoTieuThuTuChiSoAsync(request.SoPhong, "Nuoc", request.ChiSoNuocMoi.Value);
                soNuoc = tieuThuNuoc;
            }
            else
            {
                throw new Exception("Vui lòng nhập chỉ số nước mới.");
            }

            // Tính tiền dịch vụ = (Số điện tiêu thụ x Giá điện) + (Số nước tiêu thụ x Giá nước)
            double tongDichVu = (soDien * giaDien) + (soNuoc * giaNuoc);

            // Cộng thêm các dịch vụ khác (ngoài Điện/Nước): áp dụng cho mọi phòng
            var dvDien = await TimDichVuTheoTenAsync("Dien");
            var dvNuoc = await TimDichVuTheoTenAsync("Nuoc");

            var queryDichVuThem = _context.DichVus.Where(dv => dv.TrangThai == true);

            if (dvDien != null)
                queryDichVuThem = queryDichVuThem.Where(dv => dv.IdDichVu != dvDien.IdDichVu);
            if (dvNuoc != null)
                queryDichVuThem = queryDichVuThem.Where(dv => dv.IdDichVu != dvNuoc.IdDichVu);

            var tongDichVuThem = await queryDichVuThem
                .Select(dv => (double?)dv.Gia)
                .SumAsync() ?? 0;

            tongDichVu += tongDichVuThem;

            // Tổng tiền = Giá phòng + Tổng dịch vụ
            double tongTien = giaPhong + tongDichVu;

            return tongTien;
        }

        public async Task<ThanhToan> TaoPhieuThanhToanAsync(CapNhatThanhToanRequest request) 
        {
            var phong = await _context.Phongs.FirstOrDefaultAsync(p => p.SoPhong == request.SoPhong);
            if (phong == null)
                throw new Exception($"Không tìm thấy thông tin phòng với số phòng: {request.SoPhong}. Vui lòng nhập thông tin phòng hợp lệ.");

            var user = await _context.Users.FirstOrDefaultAsync(u => u.SoPhong == request.SoPhong && u.TrangThai == true);
            if (user == null)
                throw new Exception($"Không tìm thấy user đang thuê phòng {request.SoPhong}. Vui lòng nhập thông tin người thuê hợp lệ.");

            var dichVuDien = await TimDichVuTheoTenAsync("Dien");
            var dichVuNuoc = await TimDichVuTheoTenAsync("Nuoc");

            if (dichVuDien == null || dichVuNuoc == null)
                throw new Exception("Không tìm thấy dịch vụ hợp lệ.");

            if (!request.ChiSoDienMoi.HasValue && !request.SoDien.HasValue)
                throw new Exception("Vui lòng nhập chỉ số điện mới.");
            if (!request.ChiSoNuocMoi.HasValue && !request.SoNuoc.HasValue)
                throw new Exception("Vui lòng nhập chỉ số nước mới.");

            int soDienTieuThu;
            int soNuocTieuThu;

            if (request.SoDien.HasValue)
            {
                soDienTieuThu = request.SoDien.Value;
            }
            else
            {
                var (_, tieuThuDien) = await TinhSoTieuThuTuChiSoAsync(request.SoPhong, "Dien", request.ChiSoDienMoi!.Value);
                soDienTieuThu = tieuThuDien;
            }

            if (request.SoNuoc.HasValue)
            {
                soNuocTieuThu = request.SoNuoc.Value;
            }
            else
            {
                var (_, tieuThuNuoc) = await TinhSoTieuThuTuChiSoAsync(request.SoPhong, "Nuoc", request.ChiSoNuocMoi!.Value);
                soNuocTieuThu = tieuThuNuoc;
            }

            // Đảm bảo có bản ghi SuDung cho điện/nước để theo dõi chỉ số sử dụng của người thuê.
            // Nếu có chỉ số mới thì cập nhật (hoặc tạo mới). Nếu không có thì tạo mặc định 0 nếu chưa tồn tại.
            if (request.ChiSoDienMoi.HasValue)
            {
                await CapNhatChiSoMoiAsync(request.SoPhong, "Dien", request.ChiSoDienMoi.Value);
            }
            else
            {
                var suDungDien = await _context.SuDungs.FirstOrDefaultAsync(s => s.IdUser == user.IdUser && s.IdDichVu == dichVuDien.IdDichVu);
                if (suDungDien == null)
                {
                    _context.SuDungs.Add(new SuDung
                    {
                        IdUser = user.IdUser,
                        IdDichVu = dichVuDien.IdDichVu,
                        SoLuong = 0,
                        TuNgay = DateTime.Now
                    });
                }
            }

            if (request.ChiSoNuocMoi.HasValue)
            {
                await CapNhatChiSoMoiAsync(request.SoPhong, "Nuoc", request.ChiSoNuocMoi.Value);
            }
            else
            {
                var suDungNuoc = await _context.SuDungs.FirstOrDefaultAsync(s => s.IdUser == user.IdUser && s.IdDichVu == dichVuNuoc.IdDichVu);
                if (suDungNuoc == null)
                {
                    _context.SuDungs.Add(new SuDung
                    {
                        IdUser = user.IdUser,
                        IdDichVu = dichVuNuoc.IdDichVu,
                        SoLuong = 0,
                        TuNgay = DateTime.Now
                    });
                }
            }

            await _context.SaveChangesAsync();

            // Tạo phiếu thanh toán mới
            // Chuẩn hóa payload để tính tổng tiền theo số tiêu thụ đã suy ra
            var requestTinhTien = new CapNhatThanhToanRequest
            {
                SoPhong = request.SoPhong,
                SoDien = soDienTieuThu,
                SoNuoc = soNuocTieuThu
            };

            // Tạo phiếu thanh toán mới
            string newIdThanhToan;
            do
            {
                newIdThanhToan = TaoId6KyTu();
            }
            while (await _context.ThanhToans.AnyAsync(t => t.IdThanhToan == newIdThanhToan));

            // Logic tính toán Dịch vụ khác
            var queryDichVuThem = _context.DichVus.Where(dv => dv.TrangThai == true);
            if (dichVuDien != null) queryDichVuThem = queryDichVuThem.Where(dv => dv.IdDichVu != dichVuDien.IdDichVu);
            if (dichVuNuoc != null) queryDichVuThem = queryDichVuThem.Where(dv => dv.IdDichVu != dichVuNuoc.IdDichVu);
            var tongDichVuThem = await queryDichVuThem.Select(dv => (double?)dv.Gia).SumAsync() ?? 0;

            var thanhToan = new ThanhToan
            {
                IdThanhToan = newIdThanhToan,
                IdUser = user.IdUser,
                SoPhong = request.SoPhong,
                NgayTt = DateTime.Now,
                TongTien = await TinhTongTienPhongAsync(requestTinhTien),
                DaThanhToan = false,
                TrangThai = true,
                Pttt = "Chưa thanh toán",
                TuNgay = DateTime.Now.Date.AddMonths(-1),
                DenNgay = DateTime.Now.Date,
                
                // Lưu lại Data Integrity Snapshot (Đơn giá tính tại lúc xuất phiếu)
                GiaPhongSnapshot = phong.GiaPhong,
                DonGiaDienSnapshot = dichVuDien?.Gia ?? 0,
                DonGiaNuocSnapshot = dichVuNuoc?.Gia ?? 0,
                TienDichVuKhacSnapshot = tongDichVuThem
            };

            _context.ThanhToans.Add(thanhToan);
            await _context.SaveChangesAsync();

            return thanhToan;
        }

        public async Task<List<ThanhToan>> XemTatCaPhieuThuAsync(string soPhong)
        {
            return await _context.ThanhToans
                .Where(tt => tt.SoPhong == soPhong)
                .OrderByDescending(tt => tt.NgayTt)
                .ToListAsync();
        }

        public async Task<bool> CapNhatTrangThaiThanhToan(string idTt, string phuongThucTt)
        {
            var thanhToan = await _context.ThanhToans.FindAsync(idTt);
            if (thanhToan == null)
                return false;

            thanhToan.DaThanhToan = true;
            thanhToan.Pttt = phuongThucTt;
            thanhToan.NgayTt = DateTime.Now;

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<PhieuThuChiTietResponse> LayChiTietPhieuThuAsync(string idThanhToan)
        {
            if (string.IsNullOrWhiteSpace(idThanhToan))
                throw new Exception("IdThanhToan không được để trống.");

            var phieu = await _context.ThanhToans
                .Include(x => x.Phong)
                .Include(x => x.User)
                .FirstOrDefaultAsync(x => x.IdThanhToan == idThanhToan);

            if (phieu == null)
                throw new Exception("Không tìm thấy phiếu thu.");

            var giaPhong = phieu.GiaPhongSnapshot ?? phieu.Phong?.GiaPhong ?? 0;

            var denNgayInclusive = phieu.DenNgay.Date.AddDays(1).AddTicks(-1);
            var tuNgayStart = phieu.TuNgay.Date;

            var dvDien = await TimDichVuTheoTenAsync("Dien");
            var dvNuoc = await TimDichVuTheoTenAsync("Nuoc");

            double giaDien = phieu.DonGiaDienSnapshot ?? dvDien?.Gia ?? 0;
            double giaNuoc = phieu.DonGiaNuocSnapshot ?? dvNuoc?.Gia ?? 0;

            var dienReadingsToEnd = await _context.ChiSoDongHos
                .Where(x => x.SoPhong == phieu.SoPhong && x.Loai == "Dien" && x.NgayNhap <= denNgayInclusive)
                .OrderByDescending(x => x.NgayNhap)
                .ThenByDescending(x => x.IdChiSo)
                .Select(x => x.ChiSo)
                .Take(2)
                .ToListAsync();

            var nuocReadingsToEnd = await _context.ChiSoDongHos
                .Where(x => x.SoPhong == phieu.SoPhong && x.Loai == "Nuoc" && x.NgayNhap <= denNgayInclusive)
                .OrderByDescending(x => x.NgayNhap)
                .ThenByDescending(x => x.IdChiSo)
                .Select(x => x.ChiSo)
                .Take(2)
                .ToListAsync();

            int dienMoi = dienReadingsToEnd.Count > 0 ? dienReadingsToEnd[0] : 0;
            int nuocMoi = nuocReadingsToEnd.Count > 0 ? nuocReadingsToEnd[0] : 0;

            var dienCuDb = await _context.ChiSoDongHos
                .Where(x => x.SoPhong == phieu.SoPhong && x.Loai == "Dien" && x.NgayNhap < tuNgayStart)
                .OrderByDescending(x => x.NgayNhap)
                .ThenByDescending(x => x.IdChiSo)
                .Select(x => (int?)x.ChiSo)
                .FirstOrDefaultAsync();

            var nuocCuDb = await _context.ChiSoDongHos
                .Where(x => x.SoPhong == phieu.SoPhong && x.Loai == "Nuoc" && x.NgayNhap < tuNgayStart)
                .OrderByDescending(x => x.NgayNhap)
                .ThenByDescending(x => x.IdChiSo)
                .Select(x => (int?)x.ChiSo)
                .FirstOrDefaultAsync();

            int dienCu = dienCuDb ?? (dienReadingsToEnd.Count > 1 ? dienReadingsToEnd[1] : 0);
            int nuocCu = nuocCuDb ?? (nuocReadingsToEnd.Count > 1 ? nuocReadingsToEnd[1] : 0);

            int soDienTieuThu = Math.Max(0, dienMoi - dienCu);
            int soNuocTieuThu = Math.Max(0, nuocMoi - nuocCu);

            double tienDien = soDienTieuThu * giaDien;
            double tienNuoc = soNuocTieuThu * giaNuoc;

            var queryDichVuKhac = _context.DichVus.Where(dv => dv.TrangThai == true);
            if (dvDien != null)
                queryDichVuKhac = queryDichVuKhac.Where(dv => dv.IdDichVu != dvDien.IdDichVu);
            if (dvNuoc != null)
                queryDichVuKhac = queryDichVuKhac.Where(dv => dv.IdDichVu != dvNuoc.IdDichVu);

            List<PhieuThuChiTietDichVuItem> dichVuKhacList;
            if (phieu.TienDichVuKhacSnapshot.HasValue)
            {
                dichVuKhacList = new List<PhieuThuChiTietDichVuItem>
                {
                    new PhieuThuChiTietDichVuItem
                    {
                        IdDichVu = "DV_KHAC",
                        TenDv = "Phí dịch vụ khác (Snapshot lúc chi)",
                        DonVi = "Phòng",
                        Gia = phieu.TienDichVuKhacSnapshot.Value
                    }
                };
            }
            else
            {
                dichVuKhacList = await queryDichVuKhac
                    .Select(dv => new PhieuThuChiTietDichVuItem
                    {
                        IdDichVu = dv.IdDichVu,
                        TenDv = dv.TenDv,
                        DonVi = dv.DonVi,
                        Gia = dv.Gia
                    })
                    .ToListAsync();
            }

            var tongTienDichVuKhac = dichVuKhacList.Sum(x => x.Gia);
            var tongTienTinhLai = giaPhong + tienDien + tienNuoc + tongTienDichVuKhac;

            return new PhieuThuChiTietResponse
            {
                IdThanhToan = phieu.IdThanhToan,
                SoPhong = phieu.SoPhong,
                IdUser = phieu.IdUser,
                HoTen = phieu.User?.HoTen ?? string.Empty,

                NgayTt = phieu.NgayTt,
                TuNgay = phieu.TuNgay,
                DenNgay = phieu.DenNgay,

                DaThanhToan = phieu.DaThanhToan,
                Pttt = phieu.Pttt,
                TrangThai = phieu.TrangThai,

                GiaPhong = giaPhong,
                Dien = new PhieuThuChiTietDienNuoc
                {
                    ChiSoCu = dienCu,
                    ChiSoMoi = dienMoi,
                    SoTieuThu = soDienTieuThu,
                    DonGia = giaDien,
                    ThanhTien = tienDien
                },
                Nuoc = new PhieuThuChiTietDienNuoc
                {
                    ChiSoCu = nuocCu,
                    ChiSoMoi = nuocMoi,
                    SoTieuThu = soNuocTieuThu,
                    DonGia = giaNuoc,
                    ThanhTien = tienNuoc
                },
                DichVuKhac = dichVuKhacList,
                TongTien = phieu.TongTien,
                TongTienTinhLai = tongTienTinhLai
            };
        }

        public async Task<List<ThanhToan>> XemLichSuThanhToan(string? soPhong)
        {
            var query = _context.ThanhToans.AsQueryable();
            
            if (!string.IsNullOrEmpty(soPhong))
            {
                query = query.Where(t => t.SoPhong == soPhong);
            }

            return await query.OrderByDescending(t => t.NgayTt).ToListAsync();
        }
    }
}
