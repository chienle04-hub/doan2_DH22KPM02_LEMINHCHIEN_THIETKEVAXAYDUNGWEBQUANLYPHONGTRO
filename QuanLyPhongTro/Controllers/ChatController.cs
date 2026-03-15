using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.DTOs;
using System.Globalization;
using System.Text;

namespace QuanLyPhongTro.Controllers
{
    [ApiController]
    [Route("api/chat")]
    public class ChatController : ControllerBase
    {
        private readonly ApplicationDbContext _context;

        // ── THÔNG TIN CHỦ TRỌ ────────────────────────────────────────
        private const string CHU_TRO_TEN   = "Lê Minh Chiến";
        private const string CHU_TRO_SDT   = "0817723304";
        private const string CHU_TRO_ZALO  = "0817723304";
        private const string CHU_TRO_EMAIL = "leminhchientbs@gmail.com";
        private const string NGAN_HANG     = "AGRIBANK";
        private const string SO_TK         = "7607205188276";
        private const string CHU_TK        = "LE MINH CHIEN";
        // ─────────────────────────────────────────────────────────────

        public ChatController(ApplicationDbContext context)
        {
            _context = context;
        }

        // ── API ENDPOINT ──────────────────────────────────────────────
        [HttpPost("hoi")]
        public async Task<IActionResult> HoiChatBot([FromBody] ChatRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.Message))
                return BadRequest(new ChatResponse { Reply = "Vui lòng nhập câu hỏi.", Success = false });

            try
            {
                var msg  = LoaiBoDau(request.Message.Trim().ToLower());
                var page = (request.PageContext ?? "/").Trim().ToLower();

                Models.User? user = null;
                if (!string.IsNullOrWhiteSpace(request.UserId))
                    user = await _context.Users
                        .Include(u => u.Phong)
                        .FirstOrDefaultAsync(u => u.IdUser == request.UserId && u.TrangThai);

                var (reply, suggested) = await TraLoi(msg, user, page);
                return Ok(new ChatResponse { Reply = reply, Success = true, SuggestedQuestions = suggested });
            }
            catch (Exception ex)
            {
                Console.WriteLine($"[Chat] {ex.Message}");
                return Ok(new ChatResponse
                {
                    Reply = "Xin lỗi, tôi gặp sự cố kỹ thuật.\n\n"
                          + "📞 Liên hệ trực tiếp chủ trọ:\n"
                          + $"• SĐT/Zalo: **{CHU_TRO_SDT}**\n"
                          + $"• Gmail: **{CHU_TRO_EMAIL}**",
                    Success = false,
                    SuggestedQuestions = new List<string> { "Liên hệ chủ trọ?" }
                });
            }
        }

        // ── ĐIỀU PHỐI CHÍNH (SCORE-BASED) ────────────────────────────
        private async Task<(string, List<string>)> TraLoi(string msg, Models.User? user, string page)
        {
            // Chào hỏi & cảm ơn — luôn trả lời dù không phải chủ đề nhà trọ
            if (D(msg, "chao", "hello", "hi", "hey", "alo", "xin chao") > 0)
                return page == "/" ? await ChaoKhach() : ChaoUser(user);

            if (D(msg, "cam on", "thanks", "thank you", "tuyet voi", "hay qua", "ok cam on") > 0)
                return ("Không có gì! 😊 Rất vui được hỗ trợ bạn. Nếu còn câu hỏi, cứ hỏi nhé!",
                    Gs("Tiền phòng?", "Xem phiếu thu?", "Liên hệ chủ trọ?"));

            // Tính điểm cho 19 category
            var sc = new Dictionary<string, int>
            {
                ["phong_trong"]  = D(msg, "phong trong", "con phong", "dat phong", "xem phong",
                                       "muon thue", "can thue", "tim phong", "co phong khong",
                                       "phong cho thue", "phong de thue", "thue duoc khong", "co cho thue"),

                ["gia_phong"]    = D(msg, "tien phong", "gia phong", "tien thue", "thue bao nhieu",
                                       "phong bao nhieu", "gia thue", "chi phi thue", "thang bao nhieu",
                                       "mat bao nhieu", "gia bao nhieu", "thue gia", "bao nhieu 1 thang"),

                ["no_tien"]      = D(msg, "no tien", "phieu no", "chua thanh toan", "con no khong",
                                       "tien con no", "phieu chua dong", "no bao nhieu",
                                       "toi con no", "con thieu tien", "co phieu chua", "kiem tra no"),

                ["phieu_moi"]    = D(msg, "phieu moi nhat", "tien thang nay", "thang nay bao nhieu",
                                       "phi thang nay", "tien can dong", "phi thang nay la",
                                       "hoa don thang nay", "phieu thu thang nay", "thang vua roi",
                                       "so tien can tra", "tien thang moi"),

                ["phieu_thu"]    = D(msg, "phieu thu", "hoa don", "xem phieu", "in phieu", "xuat phieu",
                                       "lich su thanh toan", "toan bo phieu", "tat ca phieu",
                                       "phieu thanh toan", "kiem tra phieu"),

                ["thanh_toan"]   = D(msg, "thanh toan", "chuyen khoan", "tra tien", "nop tien",
                                       "quet qr", "ma qr", "ngan hang", "stk", "so tai khoan",
                                       "tien mat", "dong tien", "hinh thuc tt",
                                       "banking", "thanh toan nhu the nao", "cach dong"),

                ["dien_nuoc"]    = D(msg, "tien dien", "gia dien", "tien nuoc", "gia nuoc",
                                       "dien nuoc", "kwh", "m3", "dien bao nhieu", "nuoc bao nhieu",
                                       "phi dien", "phi nuoc", "gia dien la", "gia nuoc la"),

                ["chi_so"]       = D(msg, "chi so dien", "chi so nuoc", "dong ho dien", "dong ho nuoc",
                                       "so dien hien tai", "so nuoc hien tai", "chi so hien tai",
                                       "so kwh", "chỉ số", "chi so la bao nhieu"),

                ["hop_dong"]     = D(msg, "hop dong", "thoi han", "het han", "gia han", "ky hop dong",
                                       "ngay ket thuc", "bao gio het", "con bao lau", "khi nao het",
                                       "den han", "sap het han", "ky lai", "tiep tuc thue"),

                ["dich_vu"]      = D(msg, "wifi", "internet", "mang", "dich vu", "tien ich",
                                       "gom gi", "bao gom", "co nhung gi", "co wifi", "co internet",
                                       "gia wifi", "mang toc do", "dich vu gi"),

                ["tien_nghi"]    = D(msg, "may lanh", "dieu hoa", "quat", "tu lanh", "may giat",
                                       "bep", "nau an", "nha ve sinh", "wc", "phong tam",
                                       "co may lanh", "co tu lanh", "co bep", "noi that",
                                       "phong co gi", "trang bi", "may giat rieng"),

                ["cho_xe"]       = D(msg, "de xe", "gui xe", "phi xe", "bai xe",
                                       "xe may", "o to", "xe dap", "cho de xe",
                                       "phi gui xe", "co bai xe", "trong xe"),

                ["an_ninh"]      = D(msg, "an ninh", "an toan", "bao ve", "camera",
                                       "khoa so", "trom", "yen tam", "co camera",
                                       "co bao ve", "an toan khong"),

                ["vi_tri"]       = D(msg, "o dau", "dia chi", "gan truong", "vi tri", "khu vuc",
                                       "quan nao", "duong nao", "gan cho", "di lai", "phuong",
                                       "gan dau", "giao thong", "cach bao xa"),

                ["so_nguoi"]     = D(msg, "bao nhieu nguoi", "o nhieu nguoi", "mot minh",
                                       "doi", "cap", "cung o", "nguoi o chung",
                                       "toi da nguoi", "o 2 nguoi", "o mot nguoi"),

                ["quy_dinh"]     = D(msg, "quy dinh", "noi quy", "duoc phep",
                                       "co the lam", "cam", "khong duoc", "quy tac",
                                       "22h", "nuoi thu", "thu cung", "khach den"),

                ["lien_he"]      = D(msg, "lien he", "chu tro", "chu nha", "sdt",
                                       "so dien thoai", "zalo", "gmail", "email",
                                       "contact", "thong tin chu tro", "lien lac",
                                       "so may chu", "gap chu", "nhan tin chu tro",
                                       "thong tin lien lac", "thong tin lien he"),

                ["thong_tin_phong"] = D(msg, "so phong", "phong cua toi", "phong may",
                                           "thong tin phong", "phong nao"),

                ["dang_ky"]      = D(msg, "dang ky", "tao tai khoan", "dang nhap",
                                       "cach dang ky", "thu tuc thue", "the nao de thue",
                                       "dieu kien thue", "can gi de thue", "muon thue phong"),
            };

            var best = sc.Where(x => x.Value > 0).OrderByDescending(x => x.Value).FirstOrDefault();

            if (best.Value == 0)
            {
                if (!LaLQ(msg))
                    return ("🤔 Xin lỗi, tôi chỉ hỗ trợ các câu hỏi liên quan đến **phòng trọ**.\n"
                          + "Ví dụ:\n• Giá phòng, tiền điện nước\n• Cách thanh toán\n"
                          + "• Tiện nghi, hợp đồng, quy định\n• Liên hệ chủ trọ",
                        Gs("Giá phòng?", "Tiền điện nước?", "Liên hệ chủ trọ?"));

                return ("🏠 Bạn có thể hỏi cụ thể hơn như:\n"
                      + "• \"Phòng còn trống không?\"\n"
                      + "• \"Giá phòng bao nhiêu một tháng?\"\n"
                      + "• \"Tôi còn nợ phiếu nào không?\"\n"
                      + "• \"Chỉ số điện hiện tại là bao nhiêu?\"\n"
                      + "• \"Liên hệ chủ trọ qua đâu?\"",
                    Gs("Phòng trống?", "Giá phòng?", "Liên hệ chủ trọ?"));
            }

            return best.Key switch
            {
                "phong_trong"    => await H_PhongTrong(),
                "gia_phong"      => await H_GiaPhong(user),
                "no_tien"        => await H_NoTien(user),
                "phieu_moi"      => await H_PhieuMoiNhat(user),
                "phieu_thu"      => H_PhieuThu(page),
                "thanh_toan"     => H_ThanhToan(),
                "dien_nuoc"      => await H_DienNuoc(),
                "chi_so"         => await H_ChiSo(user),
                "hop_dong"       => H_HopDong(user),
                "dich_vu"        => await H_DichVu(),
                "tien_nghi"      => H_TienNghi(),
                "cho_xe"         => H_ChoXe(),
                "an_ninh"        => H_AnNinh(),
                "vi_tri"         => H_ViTri(),
                "so_nguoi"       => H_SoNguoi(),
                "quy_dinh"       => H_QuyDinh(),
                "lien_he"        => H_LienHe(),
                "thong_tin_phong"=> H_ThongTinPhong(user),
                "dang_ky"        => H_DangKy(),
                _                => (Fallback(), Gs("Giá phòng?", "Tiện nghi?", "Liên hệ chủ trọ?"))
            };
        }

        // ── HANDLERS ─────────────────────────────────────────────────

        private async Task<(string, List<string>)> ChaoKhach()
        {
            var phongs = await _context.Phongs.Where(p => p.TrangThai).ToListAsync();
            var trong  = phongs.Count(p => !p.TinhTrang);
            var sb     = new StringBuilder("👋 Xin chào! Tôi là **Trợ Lý AI** của hệ thống phòng trọ.\n\n");
            if (phongs.Any())
            {
                sb.AppendLine($"🏠 Hiện có **{phongs.Count} phòng**, còn **{trong} phòng trống**.");
                var min = phongs.Min(p => p.GiaPhong);
                var max = phongs.Max(p => p.GiaPhong);
                sb.AppendLine($"💰 Giá từ **{min:N0}** – **{max:N0} VND/tháng**.");
            }
            sb.Append("\nBạn muốn hỏi về phòng trống, giá phòng, tiện nghi hay liên hệ chủ trọ?");
            return (sb.ToString(), Gs("Còn phòng trống không?", "Giá phòng bao nhiêu?", "Có wifi không?", "Liên hệ chủ trọ?"));
        }

        private (string, List<string>) ChaoUser(Models.User? user)
        {
            var ten = user?.HoTen?.Split(' ').LastOrDefault() ?? "bạn";
            return ($"Xin chào **{ten}**! 👋 Tôi là Trợ Lý AI của hệ thống nhà trọ.\n"
                  + "Tôi có thể giúp bạn về: tiền phòng, phiếu thu, chỉ số điện nước, hợp đồng, thanh toán... 😊",
                Gs("Tiền phòng của tôi?", "Tôi còn nợ phiếu nào?", "Chỉ số điện hiện tại?"));
        }

        private async Task<(string, List<string>)> H_PhongTrong()
        {
            var trong = await _context.Phongs.Where(p => p.TrangThai && !p.TinhTrang).ToListAsync();
            if (!trong.Any())
                return ("😔 Hiện tại **không còn phòng trống**.\n\n"
                      + "Bạn có thể liên hệ để đăng ký chờ:\n"
                      + $"📱 SĐT/Zalo: **{CHU_TRO_SDT}**\n"
                      + $"📧 Gmail: **{CHU_TRO_EMAIL}**",
                    Gs("Giá phòng?", "Liên hệ chủ trọ?"));

            var ds = string.Join("\n", trong.Take(6).Select(p => $"• Phòng **{p.SoPhong}** — {p.GiaPhong:N0} VND/tháng"));
            return ($"🏠 Hiện có **{trong.Count} phòng trống**:\n{ds}\n\n"
                  + "Liên hệ đặt lịch xem phòng:\n"
                  + $"📱 SĐT/Zalo: **{CHU_TRO_SDT}**",
                Gs("Giá phòng bao nhiêu?", "Tiện nghi phòng?", "Liên hệ chủ trọ?"));
        }

        private async Task<(string, List<string>)> H_GiaPhong(Models.User? user)
        {
            if (user?.Phong != null)
                return ($"💰 Giá phòng **{user.SoPhong}** của bạn: **{user.Phong.GiaPhong:N0} VND/tháng**.\n"
                      + "Xem hóa đơn chi tiết tại mục **Phiếu Thu**.",
                    Gs("Tôi còn nợ phiếu nào?", "Tiền điện nước?", "Thanh toán thế nào?"));

            var prices = await _context.Phongs.Where(p => p.TrangThai).Select(p => p.GiaPhong).ToListAsync();
            if (!prices.Any())
                return ($"Chưa có thông tin giá phòng. Liên hệ:\n📱 **{CHU_TRO_SDT}**",
                    Gs("Liên hệ chủ trọ?"));

            return ($"💰 Giá phòng hiện tại:\n"
                  + $"• Từ **{prices.Min():N0}** đến **{prices.Max():N0} VND/tháng**\n"
                  + $"• Trung bình: **{prices.Average():N0} VND/tháng**\n\n"
                  + $"Liên hệ xem phòng cụ thể:\n📱 SĐT/Zalo: **{CHU_TRO_SDT}**",
                Gs("Phòng trống?", "Tiện nghi phòng?", "Liên hệ chủ trọ?"));
        }

        // ★ SMART: Kiểm tra phiếu chưa thanh toán từ DB thực
        private async Task<(string, List<string>)> H_NoTien(Models.User? user)
        {
            if (user == null)
                return ("Vui lòng đăng nhập để kiểm tra tình trạng thanh toán của bạn.",
                    Gs("Cách đăng nhập?", "Liên hệ chủ trọ?"));

            var phieuNo = await _context.ThanhToans
                .Where(t => t.SoPhong == user.SoPhong && !t.DaThanhToan && t.TrangThai)
                .OrderByDescending(t => t.NgayTt)
                .ToListAsync();

            if (!phieuNo.Any())
                return ($"✅ Tốt lắm **{user.HoTen?.Split(' ').LastOrDefault()}**! Bạn **không có phiếu nào chưa thanh toán**. 🎉",
                    Gs("Xem phiếu thu?", "Tiền điện nước?"));

            var tong = phieuNo.Sum(t => t.TongTien);
            var ds   = string.Join("\n", phieuNo.Take(3).Select(t =>
                $"• Phiếu **{t.IdThanhToan}**: **{t.TongTien:N0} VND** (ngày {t.NgayTt:dd/MM/yyyy})"));

            return ($"⚠️ Bạn có **{phieuNo.Count} phiếu chưa thanh toán**, tổng: **{tong:N0} VND**\n\n{ds}\n\n"
                  + "Vào mục **Phiếu Thu** để thanh toán ngay!",
                Gs("Cách thanh toán?", "Xem phiếu thu?", "Liên hệ chủ trọ?"));
        }

        // ★ SMART: Lấy phiếu thu mới nhất từ DB thực
        private async Task<(string, List<string>)> H_PhieuMoiNhat(Models.User? user)
        {
            if (user == null)
                return ("Vui lòng đăng nhập để xem phiếu thu của bạn.",
                    Gs("Liên hệ chủ trọ?"));

            var phieu = await _context.ThanhToans
                .Where(t => t.SoPhong == user.SoPhong && t.TrangThai)
                .OrderByDescending(t => t.NgayTt)
                .FirstOrDefaultAsync();

            if (phieu == null)
                return ("Hiện chưa có phiếu thu nào cho phòng của bạn. Hãy liên hệ chủ trọ nếu cần hỗ trợ.",
                    Gs("Liên hệ chủ trọ?"));

            var tt = phieu.DaThanhToan ? "✅ Đã thanh toán" : "⏳ Chưa thanh toán";
            return ($"📄 **Phiếu thu gần nhất — Phòng {user.SoPhong}:**\n"
                  + $"• Mã phiếu: **{phieu.IdThanhToan}**\n"
                  + $"• Số tiền: **{phieu.TongTien:N0} VND**\n"
                  + $"• Ngày tạo: {phieu.NgayTt:dd/MM/yyyy}\n"
                  + $"• Kỳ: {phieu.TuNgay:dd/MM} – {phieu.DenNgay:dd/MM/yyyy}\n"
                  + $"• Trạng thái: **{tt}**",
                !phieu.DaThanhToan
                    ? Gs("Cách thanh toán?", "Xem chi tiết phiếu?", "Tôi còn nợ phiếu nào?")
                    : Gs("Xem phiếu thu?", "Tiền điện nước?"));
        }

        private (string, List<string>) H_PhieuThu(string page)
        {
            var hint = page.Contains("khachthue")
                ? "💡 Bạn đang ở trang Khách Thuê — nhấn tab **Phiếu Thu** ở menu bên trái ngay!"
                : "💡 Đăng nhập → vào menu **Phiếu Thu** để xem danh sách.";
            return ("📋 **Cách xem phiếu thu:**\n"
                  + "1. Đăng nhập vào hệ thống\n"
                  + "2. Vào menu **Phiếu Thu**\n"
                  + "3. Nhấn **Chi tiết** để xem từng tháng (điện, nước, dịch vụ)\n"
                  + "4. Nhấn **Xuất file** để in hoặc lưu PDF\n"
                  + "5. Cuối phiếu có **mã QR** để quét và thanh toán ngay!\n\n" + hint,
                Gs("Tôi còn nợ phiếu nào?", "Cách thanh toán?", "Tiền điện nước?"));
        }

        private (string, List<string>) H_ThanhToan()
            => ("💳 **Các hình thức thanh toán:**\n\n"
              + "**① Chuyển khoản ngân hàng:**\n"
              + $"• Ngân hàng: **{NGAN_HANG}**\n"
              + $"• Số TK: **{SO_TK}**\n"
              + $"• Chủ TK: **{CHU_TK}**\n"
              + "• Nội dung: Phong [số phòng] – Tên bạn\n\n"
              + "**② Quét mã QR:**\nMở phiếu thu → cuộn xuống cuối → quét QR (tự điền đúng số tiền)\n\n"
              + "**③ Tiền mặt:**\nNộp trực tiếp cho chủ trọ\n\n"
              + "💡 Sau thanh toán, cập nhật **Đã thanh toán** trên hệ thống để chủ trọ xác nhận!",
            Gs("Xem phiếu thu?", "Tôi còn nợ phiếu nào?"));

        private async Task<(string, List<string>)> H_DienNuoc()
        {
            var dvs  = await _context.DichVus.Where(d => d.TrangThai).ToListAsync();
            var dien = dvs.FirstOrDefault(d => LoaiBoDau(d.TenDv.ToLower()).Contains("dien"));
            var nuoc = dvs.FirstOrDefault(d => LoaiBoDau(d.TenDv.ToLower()).Contains("nuoc"));
            if (dien == null && nuoc == null)
                return ($"Thông tin giá điện nước chưa được cập nhật.\n\nLiên hệ:\n📱 SĐT/Zalo: **{CHU_TRO_SDT}**",
                    Gs("Liên hệ chủ trọ?"));
            var sb = new StringBuilder("⚡ **Giá dịch vụ điện nước:**\n");
            if (dien != null) sb.AppendLine($"• Điện: **{dien.Gia:N0} VND/{dien.DonVi}**");
            if (nuoc != null) sb.AppendLine($"• Nước: **{nuoc.Gia:N0} VND/{nuoc.DonVi}**");
            sb.Append("\nChỉ số ghi nhận hàng tháng và được tính vào phiếu thu tự động.");
            return (sb.ToString(), Gs("Chỉ số điện nước hiện tại?", "Xem phiếu thu?", "Giá phòng?"));
        }

        // ★ SMART: Đọc chỉ số điện nước thực từ ChiSoDongHo
        private async Task<(string, List<string>)> H_ChiSo(Models.User? user)
        {
            if (user?.SoPhong == null)
                return ("Vui lòng đăng nhập để xem chỉ số điện nước phòng bạn.",
                    Gs("Liên hệ chủ trọ?"));

            var dien = await _context.ChiSoDongHos
                .Where(c => c.SoPhong == user.SoPhong && c.Loai == "Dien" && c.TrangThai)
                .OrderByDescending(c => c.NgayNhap)
                .Take(2).ToListAsync();

            var nuoc = await _context.ChiSoDongHos
                .Where(c => c.SoPhong == user.SoPhong && c.Loai == "Nuoc" && c.TrangThai)
                .OrderByDescending(c => c.NgayNhap)
                .Take(2).ToListAsync();

            if (!dien.Any() && !nuoc.Any())
                return ($"Chưa có dữ liệu chỉ số điện nước cho phòng **{user.SoPhong}**.\n"
                      + "Liên hệ chủ trọ để cập nhật: 📱 **{CHU_TRO_SDT}**",
                    Gs("Liên hệ chủ trọ?", "Tiền điện nước?"));

            var sb = new StringBuilder($"⚡ **Chỉ số điện nước — Phòng {user.SoPhong}:**\n\n");
            if (dien.Any())
            {
                sb.AppendLine($"**Điện (kWh):**");
                sb.AppendLine($"• Mới nhất: **{dien[0].ChiSo}** (ngày {dien[0].NgayNhap:dd/MM/yyyy})");
                if (dien.Count > 1)
                {
                    var td = dien[0].ChiSo - dien[1].ChiSo;
                    sb.AppendLine($"• Kỳ trước: {dien[1].ChiSo} → Tiêu thụ: **{td} kWh**");
                }
            }
            if (nuoc.Any())
            {
                sb.AppendLine($"\n**Nước (m³):**");
                sb.AppendLine($"• Mới nhất: **{nuoc[0].ChiSo}** (ngày {nuoc[0].NgayNhap:dd/MM/yyyy})");
                if (nuoc.Count > 1)
                {
                    var tn = nuoc[0].ChiSo - nuoc[1].ChiSo;
                    sb.AppendLine($"• Kỳ trước: {nuoc[1].ChiSo} → Tiêu thụ: **{tn} m³**");
                }
            }
            return (sb.ToString().Trim(), Gs("Tiền điện nước bao nhiêu?", "Tôi còn nợ phiếu nào?"));
        }

        private (string, List<string>) H_HopDong(Models.User? user)
        {
            if (user != null)
            {
                var cl  = (user.NgayKt - DateTime.Now).Days;
                var tt  = cl > 30  ? $"✅ Còn **{cl} ngày** — hợp đồng còn hiệu lực"
                        : cl > 0   ? $"⚠️ Còn **{cl} ngày** — sắp hết hạn, liên hệ gia hạn sớm!"
                                   : $"⛔ **Hợp đồng đã hết hạn** — liên hệ ngay chủ trọ!";
                return ($"📄 **Hợp đồng phòng {user.SoPhong}:**\n"
                      + $"• Ngày bắt đầu: **{user.NgayBd:dd/MM/yyyy}**\n"
                      + $"• Ngày kết thúc: **{user.NgayKt:dd/MM/yyyy}**\n"
                      + $"• {tt}",
                    cl <= 30
                        ? Gs($"Liên hệ gia hạn? 📱 {CHU_TRO_SDT}", "Tiền phòng?")
                        : Gs("Tiền phòng?", "Xem phiếu thu?"));
            }
            return ($"📄 Thông tin hợp đồng có trong tài khoản sau khi đăng nhập.\n\n"
                  + $"Muốn ký hoặc gia hạn, liên hệ:\n"
                  + $"📱 SĐT/Zalo: **{CHU_TRO_SDT}**\n"
                  + $"📧 Gmail: **{CHU_TRO_EMAIL}**",
                Gs("Liên hệ chủ trọ?", "Thuê phòng?"));
        }

        private async Task<(string, List<string>)> H_DichVu()
        {
            var dvs = await _context.DichVus.Where(d => d.TrangThai).ToListAsync();
            if (!dvs.Any())
                return ($"Thông tin dịch vụ chưa cập nhật.\n📱 Liên hệ: **{CHU_TRO_SDT}**",
                    Gs("Liên hệ chủ trọ?"));
            var ds = string.Join("\n", dvs.Select(d => $"• {d.TenDv}: **{d.Gia:N0} VND/{d.DonVi}**"));
            return ($"🛎️ **Dịch vụ tiện ích:**\n{ds}\n\nTất cả tính vào phiếu thu hàng tháng.",
                Gs("Tiền điện nước?", "Xem phiếu thu?", "Cách thanh toán?"));
        }

        private (string, List<string>) H_TienNghi()
            => ("🛋️ **Tiện nghi phòng** (tùy từng phòng — hỏi chủ trọ để xác nhận):\n"
              + "• Máy lạnh / Quạt\n"
              + "• Bếp nấu ăn (khu bếp chung hoặc riêng)\n"
              + "• Nhà vệ sinh riêng\n"
              + "• Máy giặt (chung hoặc riêng theo thỏa thuận)\n"
              + "• Tủ lạnh (tùy phòng)\n\n"
              + "Hỏi chi tiết & xem phòng:\n"
              + $"📱 SĐT/Zalo: **{CHU_TRO_SDT}**",
            Gs("Giá phòng?", "Còn phòng trống không?", "Liên hệ chủ trọ?"));

        private (string, List<string>) H_ChoXe()
            => ("🏍️ **Chỗ để xe:**\n"
              + "• Có bãi gửi xe trong khuôn viên\n"
              + "• Phí gửi xe tính riêng hàng tháng\n\n"
              + $"Hỏi chi tiết phí và sức chứa:\n📱 SĐT/Zalo: **{CHU_TRO_SDT}**",
            Gs("Giá phòng?", "Tiện nghi phòng?", "Liên hệ chủ trọ?"));

        private (string, List<string>) H_AnNinh()
            => ("🔒 **An ninh & an toàn:**\n"
              + "• Có camera an ninh tại khu vực chung\n"
              + "• Cổng ra vào có khóa, đóng sau 22h\n"
              + "• Khu vực yên tĩnh, dân cư ổn định\n\n"
              + $"Báo sự cố ngay:\n📱 SĐT/Zalo: **{CHU_TRO_SDT}**",
            Gs("Quy định nhà trọ?", "Liên hệ chủ trọ?"));

        private (string, List<string>) H_ViTri()
            => ("📍 **Vị trí & địa chỉ:**\n"
              + "Để biết địa chỉ chính xác và đường đi, liên hệ trực tiếp:\n\n"
              + $"📱 SĐT/Zalo: **{CHU_TRO_SDT}**\n"
              + $"📧 Gmail: **{CHU_TRO_EMAIL}**\n\n"
              + "💡 Bạn cũng có thể xem hình ảnh phòng ngay trên trang chủ!",
            Gs("Còn phòng trống?", "Giá phòng?", "Liên hệ chủ trọ?"));

        private (string, List<string>) H_SoNguoi()
            => ("👥 **Số người ở:**\n"
              + "• Thông thường: **1–2 người/phòng**\n"
              + "• Tối đa tùy diện tích từng phòng\n"
              + "• Người ở thêm cần đăng ký với chủ trọ\n"
              + "• Khách qua đêm phải báo trước\n\n"
              + $"Hỏi thêm: 📱 SĐT/Zalo: **{CHU_TRO_SDT}**",
            Gs("Giá phòng?", "Quy định nhà trọ?", "Liên hệ chủ trọ?"));

        private (string, List<string>) H_QuyDinh()
            => ("📜 **Nội quy nhà trọ:**\n"
              + "• Giữ vệ sinh khu vực chung, không xả rác bừa bãi\n"
              + "• Không gây tiếng ồn sau **22:00**\n"
              + "• Đăng ký người ở chung / khách qua đêm với chủ trọ\n"
              + "• Không tự ý sửa chữa kết cấu phòng\n"
              + "• Nộp tiền phòng trước **ngày 10 hàng tháng**\n"
              + "• Không nuôi thú cưng (nếu không được phép)\n"
              + "• Khóa cửa, tắt điện khi ra ngoài\n\n"
              + "Nội quy đầy đủ có trong hợp đồng thuê phòng.",
            Gs("Thanh toán thế nào?", "Liên hệ chủ trọ?", "Hợp đồng của tôi?"));

        // ★ LỢI THẾ: Thông tin liên hệ LUÔN ở cuối (visible sau khi chat auto-scroll)
        private (string, List<string>) H_LienHe()
            => ("📞 **Thông tin liên hệ chủ trọ:**\n\n"
              + $"• Qua **Thông Báo** trên hệ thống (chủ trọ nhận ngay)\n\n"
              + "— Liên hệ trực tiếp —\n"
              + $"👤 Tên: **{CHU_TRO_TEN}**\n"
              + $"📱 SĐT: **{CHU_TRO_SDT}**\n"
              + $"💬 Zalo: **{CHU_TRO_ZALO}**\n"
              + $"📧 Gmail: **{CHU_TRO_EMAIL}**",
            Gs("Quy định nhà trọ?", "Hợp đồng của tôi?", "Cách thanh toán?"));

        private (string, List<string>) H_ThongTinPhong(Models.User? user)
        {
            if (user?.Phong != null)
                return ($"🏠 **Thông tin phòng của bạn:**\n"
                      + $"• Số phòng: **{user.SoPhong}**\n"
                      + $"• Giá phòng: **{user.Phong.GiaPhong:N0} VND/tháng**",
                    Gs("Chỉ số điện nước?", "Hợp đồng của tôi?", "Tôi còn nợ phiếu nào?"));
            return ("Vui lòng đăng nhập để xem thông tin phòng của bạn.",
                Gs("Liên hệ chủ trọ?", "Thuê phòng?"));
        }

        private (string, List<string>) H_DangKy()
            => ("📝 **Thủ tục thuê phòng:**\n"
              + "1. Liên hệ chủ trọ để xem phòng & thỏa thuận giá\n"
              + "2. Ký hợp đồng thuê phòng\n"
              + "3. Nộp tiền đặt cọc (thường 1 tháng tiền phòng)\n"
              + "4. Chủ trọ tạo tài khoản hệ thống cho bạn\n"
              + "5. Đăng nhập để xem phiếu thu, dịch vụ, thông báo...\n\n"
              + $"📱 SĐT/Zalo: **{CHU_TRO_SDT}**\n"
              + $"📧 Gmail: **{CHU_TRO_EMAIL}**",
            Gs("Phòng trống?", "Giá phòng?", "Tiện nghi phòng?"));

        private string Fallback()
            => "🏠 Tôi đã nhận câu hỏi của bạn! Hãy thử hỏi cụ thể hơn:\n"
             + "• \"Phòng còn trống không?\"\n"
             + "• \"Tôi còn nợ phiếu nào không?\"\n"
             + "• \"Tiền điện nước bao nhiêu?\"\n"
             + "• \"Hợp đồng của tôi còn bao lâu?\"\n"
             + "• \"Liên hệ chủ trọ qua đâu?\"";

        // ── TIỆN ÍCH ─────────────────────────────────────────────────

        private static readonly string[] _lqKw = {
            "phong", "thue", "tro", "nha", "gia", "tien", "hop dong",
            "thanh toan", "dich vu", "dien", "nuoc", "wifi", "may lanh",
            "bep", "wc", "quy dinh", "lien he", "chu", "phieu", "hoa don",
            "chuyen khoan", "qr", "ngan hang", "xe", "bai xe", "an ninh",
            "dia chi", "so nguoi", "dang ky", "dat phong", "chi so",
            "dong ho", "no tien", "gia han", "hop dong"
        };

        private static bool LaLQ(string msg) => _lqKw.Any(k => msg.Contains(k));

        /// <summary>Đếm số keyword khớp — điểm càng cao → category càng phù hợp</summary>
        private static int D(string msg, params string[] kws) => kws.Count(k => msg.Contains(k));

        private static List<string> Gs(params string[] items) => new List<string>(items);

        private static string LoaiBoDau(string text)
        {
            if (string.IsNullOrEmpty(text)) return text;
            var n  = text.Normalize(NormalizationForm.FormD);
            var sb = new StringBuilder();
            foreach (var c in n)
                if (CharUnicodeInfo.GetUnicodeCategory(c) != UnicodeCategory.NonSpacingMark)
                    sb.Append(c);
            return sb.ToString().Normalize(NormalizationForm.FormC)
                     .Replace('đ', 'd').Replace('Đ', 'D');
        }
    }
}
