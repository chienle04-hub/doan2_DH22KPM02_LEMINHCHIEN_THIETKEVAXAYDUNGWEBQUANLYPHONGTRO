using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.Services;

namespace QuanLyPhongTro.Services
{
    /// <summary>
    /// Background Service chạy mỗi ngày lúc 8:00 sáng.
    /// Gửi thông báo nhắc nhở cho:
    ///   - Khách thuê: phòng có phiếu thu chưa thanh toán
    ///   - Chủ trọ + Admin: danh sách phòng chưa thanh toán
    /// </summary>
    public class NhacNhoThanhToanService : BackgroundService
    {
        private readonly IServiceScopeFactory _scopeFactory;
        private readonly ILogger<NhacNhoThanhToanService> _logger;

        public NhacNhoThanhToanService(IServiceScopeFactory scopeFactory, ILogger<NhacNhoThanhToanService> logger)
        {
            _scopeFactory = scopeFactory;
            _logger = logger;
        }

        protected override async Task ExecuteAsync(CancellationToken stoppingToken)
        {
            _logger.LogInformation("NhacNhoThanhToanService khởi động.");

            while (!stoppingToken.IsCancellationRequested)
            {
                // Tính thời gian đến 8:00 sáng hôm nay hoặc ngày mai
                var now = DateTime.Now;
                var next8AM = now.Hour >= 8
                    ? now.Date.AddDays(1).AddHours(8)
                    : now.Date.AddHours(8);

                var delay = next8AM - now;
                _logger.LogInformation(
                    "Lần kiểm tra nhắc nhở tiếp theo: {Time} (sau {Minutes} phút)",
                    next8AM.ToString("dd/MM/yyyy HH:mm:ss"),
                    (int)delay.TotalMinutes
                );

                try
                {
                    await Task.Delay(delay, stoppingToken);
                }
                catch (OperationCanceledException)
                {
                    break;
                }

                if (!stoppingToken.IsCancellationRequested)
                {
                    await GuiNhacNhoChuaThanhToanAsync();
                }
            }

            _logger.LogInformation("NhacNhoThanhToanService dừng.");
        }

        private async Task GuiNhacNhoChuaThanhToanAsync()
        {
            _logger.LogInformation("Bắt đầu gửi nhắc nhở phiếu chưa thanh toán...");

            try
            {
                using var scope = _scopeFactory.CreateScope();
                var context = scope.ServiceProvider.GetRequiredService<ApplicationDbContext>();
                var thongBaoService = scope.ServiceProvider.GetRequiredService<IThongBaoService>();

                var today = DateTime.Now.Date;

                // Lấy tất cả phiếu chưa thanh toán và còn hoạt động
                var phieuChuaThanhToan = await context.ThanhToans
                    .Where(tt => !tt.DaThanhToan && tt.TrangThai)
                    .ToListAsync();

                if (!phieuChuaThanhToan.Any())
                {
                    _logger.LogInformation("Không có phiếu nào chưa thanh toán.");
                    return;
                }

                // Lấy chủ trọ và admin để gửi nhắc nhở
                var chuTroList = await context.Users
                    .Where(u => u.IdRole == "RL5059" && u.TrangThai)
                    .ToListAsync();

                var adminList = await context.Users
                    .Where(u => u.IdRole == "RL8989" && u.TrangThai)
                    .ToListAsync();

                int soPhieuNhacNho = 0;

                foreach (var phieu in phieuChuaThanhToan)
                {
                    // Chỉ nhắc khi đã qua ít nhất 1 ngày kể từ ngày tạo phiếu
                    var soNgay = (today - phieu.NgayTt.Date).Days;
                    if (soNgay < 1)
                        continue;

                    // Kiểm tra đã gửi nhắc nhở hôm nay cho phiếu này chưa (tránh spam)
                    bool daGuiHomNay = await context.ThongBaos.AnyAsync(tb =>
                        tb.LoaiThongBao == "NHAC_NHO" &&
                        tb.NoiDung.Contains(phieu.IdThanhToan) &&
                        tb.NgayTao.Date == today);

                    if (daGuiHomNay)
                    {
                        _logger.LogInformation(
                            "Đã gửi nhắc nhở hôm nay cho phiếu {Id}, bỏ qua.",
                            phieu.IdThanhToan
                        );
                        continue;
                    }

                    // --- Gửi cho khách thuê ---
                    try
                    {
                        await thongBaoService.TaoThongBaoAsync(
                            "⏰ Nhắc nhở thanh toán",
                            $"Phòng {phieu.SoPhong} có phiếu thu (mã: {phieu.IdThanhToan}) " +
                            $"tổng tiền {phieu.TongTien:N0} VNĐ chưa được thanh toán từ " +
                            $"ngày {phieu.NgayTt:dd/MM/yyyy}. Vui lòng thanh toán sớm.",
                            phieu.IdUser,
                            null,
                            "NHAC_NHO",
                            "/khachthue"
                        );
                    }
                    catch (Exception ex)
                    {
                        _logger.LogError(ex, "Lỗi khi gửi nhắc nhở cho khách {UserId}", phieu.IdUser);
                    }

                    // --- Gửi cho chủ trọ ---
                    string tieuDeChuTro = "⚠️ Phòng chưa thanh toán";
                    string noiDungChuTro =
                        $"Phòng {phieu.SoPhong} chưa thanh toán phiếu thu (mã: {phieu.IdThanhToan}), " +
                        $"tổng tiền {phieu.TongTien:N0} VNĐ từ ngày {phieu.NgayTt:dd/MM/yyyy} " +
                        $"(đã {soNgay} ngày).";

                    foreach (var chuTro in chuTroList)
                    {
                        try
                        {
                            await thongBaoService.TaoThongBaoAsync(
                                tieuDeChuTro,
                                noiDungChuTro,
                                chuTro.IdUser,
                                null,
                                "NHAC_NHO",
                                "/chutro"
                            );
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Lỗi khi gửi nhắc nhở cho chủ trọ {UserId}", chuTro.IdUser);
                        }
                    }

                    // --- Gửi cho admin ---
                    foreach (var admin in adminList)
                    {
                        try
                        {
                            await thongBaoService.TaoThongBaoAsync(
                                tieuDeChuTro,
                                noiDungChuTro,
                                admin.IdUser,
                                null,
                                "NHAC_NHO",
                                "/admin"
                            );
                        }
                        catch (Exception ex)
                        {
                            _logger.LogError(ex, "Lỗi khi gửi nhắc nhở cho admin {UserId}", admin.IdUser);
                        }
                    }

                    soPhieuNhacNho++;
                }

                _logger.LogInformation(
                    "Hoàn tất gửi nhắc nhở. Đã xử lý {Count}/{Total} phiếu.",
                    soPhieuNhacNho,
                    phieuChuaThanhToan.Count
                );
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Lỗi trong job nhắc nhở hàng ngày.");
            }
        }
    }
}
