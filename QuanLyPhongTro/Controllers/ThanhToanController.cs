using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Data; // Đảm bảo đã import namespace chứa ApplicationDbContext
using QuanLyPhongTro.DTOs;
using QuanLyPhongTro.Services;
using System;
using System.Threading.Tasks;

namespace QuanLyPhongTro.Controllers
{
    [ApiController]
    [Route("api/thanh-toan")]
    public class ThanhToanController : ControllerBase
    {
        private readonly ThanhToanService _thanhToanService;
        private readonly ApplicationDbContext _context;
        private readonly IThongBaoService _thongBaoService;

        public ThanhToanController(ThanhToanService thanhToanService, ApplicationDbContext context, IThongBaoService thongBaoService)
        {
            _thanhToanService = thanhToanService;
            _context = context;
            _thongBaoService = thongBaoService;
        }


        // 1. Tính tổng tiền (chỉ tính, không lưu DB)
        [HttpPost("tinh-tong-tien")]
        public async Task<IActionResult> TinhTongTienPhong([FromBody] CapNhatThanhToanRequest request)
        {
            try
            {
                double tongTien = await _thanhToanService.TinhTongTienPhongAsync(request);
                return Ok(new { tongTien });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        [HttpGet("chi-tiet-phieu/{idThanhToan}")]
        public async Task<IActionResult> LayChiTietPhieuThu(string idThanhToan)
        {
            try
            {
                var data = await _thanhToanService.LayChiTietPhieuThuAsync(idThanhToan);
                return Ok(data);
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Lấy chỉ số điện/nước cũ (gần nhất) theo số phòng
        [HttpGet("chi-so-cu")]
        public async Task<IActionResult> LayChiSoCu([FromQuery] string soPhong)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(soPhong))
                    return BadRequest(new { message = "Vui lòng nhập số phòng." });

                var (chiSoDienCu, chiSoNuocCu) = await _thanhToanService.LayChiSoCuAsync(soPhong);
                return Ok(new { chiSoDienCu, chiSoNuocCu });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // Cập nhật chỉ số điện/nước cũ cho phòng (để đồng bộ với frontend)
        [HttpPut("cap-nhat-chi-so-cu")]
        public async Task<IActionResult> CapNhatChiSoCu([FromBody] CapNhatChiSoCuRequest request)
        {
            try
            {
                await _thanhToanService.CapNhatChiSoCuAsync(request);
                return Ok(new { message = "Cập nhật chỉ số cũ thành công!" });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }

        // 2. Tạo phiếu thanh toán (lưu DB)
        [HttpPost("tao-phieu")]
        //[Authorize(Roles = "ChuPhong")]
        public async Task<IActionResult> TaoPhieuThanhToan([FromBody] CapNhatThanhToanRequest request)
        {
            try
            {
                Console.WriteLine($"Received request: {request}"); 
                var thanhToan = await _thanhToanService.TaoPhieuThanhToanAsync(request);

                // Gửi thông báo cho khách thuê khi chủ trọ tạo phiếu mới
                try
                {
                    await _thongBaoService.TaoThongBaoAsync(
                        "📋 Phiếu thu tháng mới",
                        $"Chủ trọ đã lập phiếu thu cho phòng {thanhToan.SoPhong}, tổng tiền {thanhToan.TongTien:N0} VNĐ. Vui lòng thanh toán trước ngày {thanhToan.DenNgay:dd/MM/yyyy}.",
                        thanhToan.IdUser,
                        null,
                        "PHIEU_MOI",
                        "/khachthue"
                    );
                }
                catch (Exception notifyEx)
                {
                    Console.WriteLine($"Error sending new invoice notification: {notifyEx.Message}");
                }

                return Ok(new
                {
                    message = "Tạo phiếu thanh toán thành công!",
                    data = new
                    {
                        IdThanhToan = thanhToan.IdThanhToan,
                        TongTien = thanhToan.TongTien,
                        NgayTt = thanhToan.NgayTt,
                        Pttt = thanhToan.Pttt,
                        TuNgay = thanhToan.TuNgay,
                        DenNgay = thanhToan.DenNgay,
                        DaThanhToan = thanhToan.DaThanhToan,
                        TrangThai = thanhToan.TrangThai,
                        SoPhong = thanhToan.SoPhong,
                        IdUser = thanhToan.IdUser
                        // ... Bạn có thể bổ sung các thuộc tính khác nếu muốn
                    }
                });
            }
            catch (Exception ex)
            {
                string errorDetail = ex.InnerException != null ? ex.InnerException.Message : ex.Message;
                return BadRequest(new { message = errorDetail });
            }
        }
        [HttpGet("xem-phieu")]
        public async Task<IActionResult> XemPhieuThu([FromQuery] string? soPhong)
        {
            try
            {
                if (string.IsNullOrEmpty(soPhong))
                    return BadRequest(new { message = "Vui lòng nhập số phòng." });

                // Gọi service để lấy danh sách phiếu thu theo số phòng
                var phieuThus = await _thanhToanService.XemTatCaPhieuThuAsync(soPhong);

                if (!phieuThus.Any())
                    return NotFound(new { message = "Phòng này chưa có phiếu thu nào." });

                return Ok(phieuThus.Select(phieuThu => new
                {
                    IdThanhToan = phieuThu.IdThanhToan,
                    TongTien = phieuThu.TongTien,
                    NgayTt = phieuThu.NgayTt,
                    Pttt = phieuThu.Pttt,
                    TuNgay = phieuThu.TuNgay,
                    DenNgay = phieuThu.DenNgay,
                    DaThanhToan = phieuThu.DaThanhToan,
                    TrangThai = phieuThu.TrangThai,
                    SoPhong = phieuThu.SoPhong,
                    IdUser = phieuThu.IdUser
                }));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("xem-tat-ca")]
        public async Task<IActionResult> XemTatCaPhieuThu()
        {
            var phieuThus = await _context.ThanhToans
                .OrderByDescending(tt => tt.NgayTt)
                .ToListAsync();

            if (!phieuThus.Any())
                return NotFound(new { message = "Không có phiếu thu nào." });

            return Ok(phieuThus.Select(phieuThu => new
            {
                IdThanhToan = phieuThu.IdThanhToan,
                TongTien = phieuThu.TongTien,
                NgayTt = phieuThu.NgayTt,
                Pttt = phieuThu.Pttt,
                TuNgay = phieuThu.TuNgay,
                DenNgay = phieuThu.DenNgay,
                DaThanhToan = phieuThu.DaThanhToan,
                TrangThai = phieuThu.TrangThai,
                SoPhong = phieuThu.SoPhong,
                IdUser = phieuThu.IdUser
            }));
        }
        [HttpPut("cap-nhat-pttt")]
        public async Task<IActionResult> CapNhatPhuongThucThanhToan([FromBody] CapNhatPtttRequest request)
        {
            try
            {
                // Tìm phiếu thanh toán theo Id
                var phieuThu = await _context.ThanhToans
                    .FirstOrDefaultAsync(tt => tt.IdThanhToan == request.IdThanhToan);

                if (phieuThu == null)
                    return NotFound(new { message = "Không tìm thấy phiếu thanh toán với Id: " + request.IdThanhToan });

                // Cập nhật PTTT với giá trị người dùng chọn
                phieuThu.Pttt = request.Pttt;

                // Lưu thay đổi vào DB
                await _context.SaveChangesAsync();

                // Gửi thông báo cho chủ trọ và admin khi khách chọn phương thức thanh toán
                try
                {
                    var chuTroNotify = await _context.Users.Where(u => u.IdRole == "RL5059" && u.TrangThai).ToListAsync();
                    var adminNotify = await _context.Users.Where(u => u.IdRole == "RL8989" && u.TrangThai).ToListAsync();
                    string tieuDePttt = "💳 Khách xác nhận phương thức thanh toán";
                    string noiDungPttt = $"Người thuê phòng {phieuThu.SoPhong} đã chọn phương thức thanh toán: {request.Pttt} cho phiếu thu {request.IdThanhToan}.";
                    foreach (var ct in chuTroNotify)
                        await _thongBaoService.TaoThongBaoAsync(tieuDePttt, noiDungPttt, ct.IdUser, phieuThu.IdUser, "THANHTOAN", "/chutro");
                    foreach (var ad in adminNotify)
                        await _thongBaoService.TaoThongBaoAsync(tieuDePttt, noiDungPttt, ad.IdUser, phieuThu.IdUser, "THANHTOAN", "/admin");
                }
                catch (Exception notifyEx)
                {
                    Console.WriteLine($"Error sending PTTT notification: {notifyEx.Message}");
                }

                return Ok(new
                {
                    message = "Cập nhật phương thức thanh toán thành công!",
                    data = new
                    {
                        IdThanhToan = phieuThu.IdThanhToan,
                        TongTien = phieuThu.TongTien,
                        Pttt = phieuThu.Pttt
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpPut("cap-nhat-da-thanh-toan")]
        public async Task<IActionResult> CapNhatDaThanhToan([FromBody] UpdateDaThanhToanRequest request)
        {
            try
            {
                var phieuThu = await _context.ThanhToans.FirstOrDefaultAsync(tt => tt.IdThanhToan == request.IdThanhToan);
                if (phieuThu == null)
                    return NotFound(new { message = "Không tìm thấy phiếu thanh toán với Id: " + request.IdThanhToan });

                phieuThu.DaThanhToan = request.DaThanhToan;
                await _context.SaveChangesAsync();

                // Khi chủ trọ xác nhận đã thanh toán → chỉ gửi thông báo cho khách thuê phòng đó
                if (request.DaThanhToan)
                {
                    try
                    {
                        await _thongBaoService.TaoThongBaoAsync(
                            "✅ Chủ trọ đã xác nhận thanh toán thành công",
                            $"Phiếu thu phòng {phieuThu.SoPhong} kỳ này (tổng {phieuThu.TongTien:N0} VNĐ) đã được chủ trọ xác nhận thanh toán thành công vào ngày {DateTime.Now:dd/MM/yyyy}. Cảm ơn bạn!",
                            phieuThu.IdUser,
                            null,
                            "THANHTOAN",
                            "/khachthue"
                        );
                        Console.WriteLine($"Sent payment confirmed notification to tenant: {phieuThu.IdUser} for room {phieuThu.SoPhong}");
                    }
                    catch (Exception notifyEx)
                    {
                        // Không để lỗi thông báo ảnh hưởng đến thao tác chính
                        Console.WriteLine($"Error sending confirmed notification to tenant: {notifyEx.Message}");
                    }
                }

                return Ok(new
                {
                    message = "Cập nhật 'Đã thanh toán' thành công!",
                    data = new
                    {
                        IdThanhToan = phieuThu.IdThanhToan,
                        TongTien = phieuThu.TongTien,
                        DaThanhToan = phieuThu.DaThanhToan
                    }
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        // Thêm chức năng thống kê phiếu thu theo ngày thanh toán và số phòng
        [HttpGet("thong-ke")]
        public async Task<IActionResult> ThongKePhieuThu([FromQuery] string? soPhong, [FromQuery] DateTime? ngayTt)
        {
            try
            {
                // Khởi tạo truy vấn từ DbSet ThanhToans
                var query = _context.ThanhToans.AsQueryable();

                // Nếu có số phòng thì lọc theo số phòng
                if (!string.IsNullOrEmpty(soPhong))
                {
                    query = query.Where(tt => tt.SoPhong == soPhong);
                }

                // Nếu có ngày thanh toán thì lọc theo ngày (chỉ so sánh phần Date)
                if (ngayTt.HasValue)
                {
                    query = query.Where(tt => tt.NgayTt.Date == ngayTt.Value.Date);
                }

                // Lấy danh sách phiếu thu sau khi áp dụng các tiêu chí lọc và sắp xếp theo ngày thanh toán giảm dần
                var phieuThus = await query.OrderByDescending(tt => tt.NgayTt).ToListAsync();

                // Trả về kết quả dạng danh sách các phiếu thu với thông tin cần thiết
                return Ok(phieuThus.Select(phieuThu => new
                {
                    IdThanhToan = phieuThu.IdThanhToan,
                    TongTien = phieuThu.TongTien,
                    NgayTt = phieuThu.NgayTt,
                    Pttt = phieuThu.Pttt,
                    TuNgay = phieuThu.TuNgay,
                    DenNgay = phieuThu.DenNgay,
                    DaThanhToan = phieuThu.DaThanhToan,
                    TrangThai = phieuThu.TrangThai,
                    SoPhong = phieuThu.SoPhong,
                    IdUser = phieuThu.IdUser
                }));
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
        [HttpGet("thong-ke-doanh-thu")]
        public async Task<IActionResult> ThongKeDoanhThu([FromQuery] DateTime? tuNgay, [FromQuery] DateTime? denNgay)
        {
            try
            {
                // Nếu không có khoảng thời gian, đặt mặc định là 1 tháng trước đến hiện tại
                if (!tuNgay.HasValue)
                {
                    tuNgay = DateTime.Now.AddMonths(-1);
                }
                if (!denNgay.HasValue)
                {
                    denNgay = DateTime.Now;
                }

                // Lọc phiếu thanh toán theo khoảng thời gian (so sánh theo phần Date)
                var query = _context.ThanhToans.AsQueryable();
                query = query.Where(tt => tt.NgayTt.Date >= tuNgay.Value.Date && tt.NgayTt.Date <= denNgay.Value.Date);

                // Lấy danh sách phiếu thu theo tiêu chí đã cho và sắp xếp giảm dần theo ngày thanh toán
                var phieuThuList = await query.OrderByDescending(tt => tt.NgayTt).ToListAsync();

                // Tính tổng doanh thu (an toàn khi không có dữ liệu)
                double tongDoanhThu = await query.Select(tt => (double?)tt.TongTien).SumAsync() ?? 0;

                // Trả về kết quả với danh sách phiếu thu đã được chuyển đổi (để hiển thị các thuộc tính cần thiết)
                return Ok(new
                {
                    TongDoanhThu = tongDoanhThu,
                    phieuThu = phieuThuList.Select(phieuThu => new
                    {
                        IdThanhToan = phieuThu.IdThanhToan,
                        TongTien = phieuThu.TongTien,
                        NgayTt = phieuThu.NgayTt,
                        Pttt = phieuThu.Pttt,
                        TuNgay = phieuThu.TuNgay,
                        DenNgay = phieuThu.DenNgay,
                        DaThanhToan = phieuThu.DaThanhToan,
                        TrangThai = phieuThu.TrangThai,
                        SoPhong = phieuThu.SoPhong,
                        IdUser = phieuThu.IdUser
                    }),
                    TuNgay = tuNgay.Value,
                    DenNgay = denNgay.Value
                });
            }
            catch (Exception ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }


    }
}
