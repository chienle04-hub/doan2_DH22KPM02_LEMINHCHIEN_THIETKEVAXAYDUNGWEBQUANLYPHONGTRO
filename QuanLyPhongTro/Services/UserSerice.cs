using BCrypt.Net;
using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.DTOs;
using QuanLyPhongTro.Models;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Security.Cryptography;

namespace QuanLyPhongTro.Services
{
    public class UserService
    {
        private readonly ApplicationDbContext _context;
        private readonly EmailService _emailService;

        public UserService(ApplicationDbContext context, EmailService emailService)
        {
            _context = context ?? throw new ArgumentNullException(nameof(context));
            _emailService = emailService;
        }
        public User? GetUserBySDT(string sdt)
        {
            return _context.Users.FirstOrDefault(u => u.Sdt == sdt && u.TrangThai);
        }

        public bool RegisterUser(string hoTen, string sdt, string matKhau, string cccd, string soPhong, string email)
        {
            hoTen = (hoTen ?? string.Empty).Trim();
            sdt = (sdt ?? string.Empty).Trim();
            cccd = (cccd ?? string.Empty).Trim();
            soPhong = (soPhong ?? string.Empty).Trim();

            // Kiểm tra dữ liệu đầu vào không được rỗng
            if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(sdt) ||
                string.IsNullOrWhiteSpace(matKhau) || string.IsNullOrWhiteSpace(cccd))
            {
                Console.WriteLine("Dữ liệu đầu vào không hợp lệ.");
                return false;
            }

            // Kiểm tra xem số điện thoại đã tồn tại chưa
            var existingUser = _context.Users.FirstOrDefault(u => u.Sdt == sdt);
            if (existingUser != null)
            {
                return false; // Ngăn chặn đăng ký trùng lặp
            }

            // Kiểm tra phòng
            var phong = _context.Phongs.FirstOrDefault(p => p.SoPhong == soPhong);
            if (phong != null)
            {
                phong.TinhTrang = true;
                _context.SaveChanges();
            }

            // Hash mật khẩu
            (byte[] Salt, byte[] Hash) = PasswordHasher.HashPassword(matKhau);

            // Tạo User mới
            User newUser = new User
            {
                IdUser = CreateIdUser(),
                HoTen = hoTen,
                Sdt = sdt,
                HashPassword = Hash,
                NgayBd = DateTime.Now,
                NgayKt = default(DateTime), // Giá trị mặc định
                Cccd = cccd,
                TrangThai = true, // User active
                IdRole = "RL2222",
                SoPhong = soPhong,
                Email = email,
                Salt = Salt
            };

            // Thêm user vào database
            _context.Users.Add(newUser);
            _context.SaveChanges();

            return true;
        }

        public (bool Ok, string Message, User? CreatedUser) ThemUser(ThemUserRequest request)
        {
            if (request == null)
                return (false, "Dữ liệu không hợp lệ.", null);

            var hoTen = (request.TenUser ?? string.Empty).Trim();
            var sdt = (request.SDT ?? string.Empty).Trim();
            var cccd = (request.CCCD ?? string.Empty).Trim();
            var soPhong = (request.SoPhong ?? string.Empty).Trim();
            var idRole = (request.IdRole ?? string.Empty).Trim();

            if (string.IsNullOrWhiteSpace(hoTen) || string.IsNullOrWhiteSpace(sdt) || string.IsNullOrWhiteSpace(request.Password) || string.IsNullOrWhiteSpace(cccd) || string.IsNullOrWhiteSpace(soPhong) || string.IsNullOrWhiteSpace(idRole))
                return (false, "Vui lòng nhập đầy đủ thông tin.", null);

            var existingUser = _context.Users.FirstOrDefault(u => u.Sdt == sdt);
            if (existingUser != null)
                return (false, "Số điện thoại đã tồn tại.", null);

            var role = _context.Roles.FirstOrDefault(r => r.IdRole == idRole && r.TrangThai);
            if (role == null)
                return (false, "Vai trò không tồn tại hoặc đã bị vô hiệu hóa.", null);

            var phong = _context.Phongs.FirstOrDefault(p => p.SoPhong == soPhong);
            if (phong == null)
                return (false, "Số phòng không tồn tại.", null);

            if (!phong.TrangThai)
                return (false, "Phòng không khả dụng.", null);

            // Nếu tạo người thuê thì phòng phải đang trống
            if (idRole == "RL2222" && phong.TinhTrang)
                return (false, "Phòng hiện đã có người thuê.", null);

            // Hash mật khẩu
            (byte[] Salt, byte[] Hash) = PasswordHasher.HashPassword(request.Password);

            var newUser = new User
            {
                IdUser = CreateIdUser(),
                HoTen = hoTen,
                Sdt = sdt,
                HashPassword = Hash,
                NgayBd = DateTime.Now,
                NgayKt = default(DateTime),
                Cccd = cccd,
                TrangThai = true,
                IdRole = idRole,
                SoPhong = soPhong,
                Email = request.Email,
                Salt = Salt
            };

            _context.Users.Add(newUser);

            // Nếu tạo user Khách thuê thì đánh dấu phòng đang có người thuê
            if (idRole == "RL2222")
            {
                phong.TinhTrang = true;
            }

            _context.SaveChanges();
            return (true, "Thêm người dùng thành công", newUser);
        }

        public bool LoginUser(string sdt, string password)
        {
            sdt = (sdt ?? string.Empty).Trim();
            if (string.IsNullOrWhiteSpace(sdt) || string.IsNullOrWhiteSpace(password))
                return false;

            var user = _context.Users.FirstOrDefault(u => u.Sdt == sdt && u.TrangThai);
            if (user == null)
                return false;

            return PasswordHasher.VerifyPassword(password, user.Salt, user.HashPassword);
        }

        public (bool Ok, bool RequiresConfirm, object? Payload) XoaUser(XoaUserRequest request)
        {
            if (request == null || string.IsNullOrWhiteSpace(request.IdUser))
                return (false, false, null);

            var idUser = (request.IdUser ?? string.Empty).Trim();
            var user = _context.Users.FirstOrDefault(u => u.IdUser == idUser);
            if (user == null)
                return (false, false, null);

            // Kiểm tra đã bị vô hiệu hóa chưa
            if (!user.TrangThai)
                return (false, false, new { message = "Tài khoản này đã bị vô hiệu hóa rồi." });

            var soPhong = user.SoPhong;
            var isTenant = user.IdRole == "RL2222";

            // Đếm phiếu thu để hiển thị trong xác nhận (giữ lại, không xóa)
            var phieuThuCount = _context.ThanhToans.Count(tt => tt.IdUser == user.IdUser);

            // Yêu cầu xác nhận trước khi vô hiệu hóa
            if (!request.Force)
            {
                return (false, true, new
                {
                    code = "USER_DELETE_CONFIRM",
                    message = $"Tài khoản {user.HoTen} ({user.Sdt}) sẽ bị VÔ HIỆU HÓA. " +
                              $"Toàn bộ {phieuThuCount} phiếu thu lịch sử sẽ được GIỮ LẠI. " +
                              $"Bạn có muốn tiếp tục?",
                    phieuThuCount = phieuThuCount
                });
            }

            // ── SOFT DELETE: chỉ đổi TrangThai = false, KHÔNG xóa user, phiếu thu, hay dữ liệu liên quan ──
            user.TrangThai = false;

            // Xóa thông báo cũ của user (không còn liên quan sau khi vô hiệu hóa)
            var thongBao = _context.ThongBaos
                .Where(tb => tb.IdUserNhan == user.IdUser || tb.IdUserTao == user.IdUser)
                .ToList();
            if (thongBao.Any())
                _context.ThongBaos.RemoveRange(thongBao);

            // Nếu là khách thuê thì cập nhật tình trạng phòng (đánh dấu phòng trống)
            if (isTenant && !string.IsNullOrWhiteSpace(soPhong))
            {
                var phong = _context.Phongs.FirstOrDefault(p => p.SoPhong == soPhong);
                if (phong != null)
                {
                    var conNguoiThueActive = _context.Users.Any(u =>
                        u.SoPhong == soPhong &&
                        u.TrangThai &&
                        u.IdRole == "RL2222" &&
                        u.IdUser != user.IdUser);

                    if (!conNguoiThueActive)
                        phong.TinhTrang = false;
                }
            }

            _context.SaveChanges();
            return (true, false, new { message = $"Đã vô hiệu hóa tài khoản {user.HoTen}. Toàn bộ phiếu thu lịch sử được giữ lại." });
        }

        public bool SuaUser(SuaUserRequest request)
        {
            if (string.IsNullOrWhiteSpace(request.SDT) || string.IsNullOrWhiteSpace(request.TenUser) ||
                string.IsNullOrWhiteSpace(request.CCCD) || string.IsNullOrWhiteSpace(request.Email))
            {
                return false;
            }

            var user = _context.Users.FirstOrDefault(u => u.Sdt == request.SDT);
            if (user == null)
                return false;

            user.HoTen = request.TenUser;
            user.Cccd = request.CCCD;
            user.Email = request.Email;
            _context.SaveChanges();
            return true;
        }

        public bool DoiMatKhau(string sdt, string matKhauCu, string matKhauMoi)
        {
            if (string.IsNullOrWhiteSpace(sdt) || string.IsNullOrWhiteSpace(matKhauCu) || string.IsNullOrWhiteSpace(matKhauMoi))
                return false;

            var user = _context.Users.FirstOrDefault(u => u.Sdt == sdt);
            if (user == null)
                return false;
            if (!PasswordHasher.VerifyPassword(matKhauCu, user.Salt, user.HashPassword))
            {
                return false;
            }

            // Kiểm tra nếu mật khẩu mới trùng mật khẩu cũ (so sánh chuỗi raw)
            if (matKhauCu == matKhauMoi)
            {
                return false;
            }

            (byte[] SaltMoi, byte[] HashMoi) = PasswordHasher.HashPassword(matKhauMoi);
            user.HashPassword = HashMoi;
            user.Salt = SaltMoi;
            _context.SaveChanges();
            return true;
        }

        public List<User> XemTatCaUser()
        {
            return _context.Users.Where(u => u.TrangThai).ToList();
        }

        public User? XemChiTietUser(string idUser)
        {
            if (string.IsNullOrWhiteSpace(idUser))
            {
                Console.WriteLine("idUser nhận được là null hoặc rỗng!");
                return null;
            }

            var user = _context.Users.FirstOrDefault(u => u.IdUser == idUser && u.TrangThai);
            if (user == null)
            {
                Console.WriteLine($"Không tìm thấy user với ID: {idUser}");
            }

            return user;
        }


        public bool DangXuat(string token)
        {
            if (string.IsNullOrWhiteSpace(token))
                return false;
            return true;
        }
        public List<User> SearchUsers(string searchTerm)
        {
            if (string.IsNullOrWhiteSpace(searchTerm))
            {
                return XemTatCaUser();
            }
            searchTerm = searchTerm.ToLower();
            return _context.Users
                .Where(u => u.TrangThai &&
                            (u.HoTen.ToLower().Contains(searchTerm) || u.Sdt.ToLower().Contains(searchTerm)))
                .ToList();
        }


        public async Task<(bool Ok, string Message)> SendResetOtp(string sdt)
        {
            var user = _context.Users.FirstOrDefault(u => u.Sdt == sdt && u.TrangThai);
            if (user == null) return (false, "Số điện thoại không tồn tại.");
            if (string.IsNullOrEmpty(user.Email)) return (false, "Tài khoản chưa cập nhật Email. Vui lòng liên hệ chủ trọ.");

            // Tạo mã OTP 6 số
            string otp = new Random().Next(100000, 999999).ToString();
            user.ResetOtp = otp;
            user.ResetOtpExpiry = DateTime.Now.AddMinutes(5);

            _context.SaveChanges();

            // Gửi Mail
            string subject = "Ma xac thuc quen mat khau - QUAN LY PHONG TRO";
            string body = $@"
                <h3>Yeu cau khoi phuc mat khau</h3>
                <p>Ma OTP cua ban la: <b>{otp}</b></p>
                <p>Ma nay co hieu luc trong 5 phut. Vui long khong chia se ma nay cho bat ky ai.</p>";
            
            bool isSent = await _emailService.SendEmailAsync(user.Email, subject, body);
            if (!isSent) return (false, "Lỗi gửi Email. Vui lòng thử lại sau.");

            return (true, "Mã xác thực đã được gửi đến Email của bạn.");
        }

        public bool VerifyOtp(string sdt, string otp)
        {
            var user = _context.Users.FirstOrDefault(u => u.Sdt == sdt && u.TrangThai);
            if (user == null || user.ResetOtp != otp || user.ResetOtpExpiry < DateTime.Now)
                return false;
            
            return true;
        }

        public bool ResetPasswordWithOtp(string sdt, string otp, string newPassword)
        {
            var user = _context.Users.FirstOrDefault(u => u.Sdt == sdt && u.TrangThai);
            if (user == null || user.ResetOtp != otp || user.ResetOtpExpiry < DateTime.Now)
                return false;

            (byte[] SaltMoi, byte[] HashMoi) = PasswordHasher.HashPassword(newPassword);
            user.HashPassword = HashMoi;
            user.Salt = SaltMoi;
            
            // Xóa OTP sau khi dùng xong
            user.ResetOtp = null;
            user.ResetOtpExpiry = null;

            _context.SaveChanges();
            return true;
        }

        private string CreateIdUser()
        {
            string newId;
            do
            {
                newId = "U" + Guid.NewGuid().ToString("N").Substring(0, 5).ToUpper();
            }
            while (_context.Users.Any(u => u.IdUser == newId));
            return newId;
        }
    }

    public class PasswordHasher
    {
        private const int SaltSize = 16;
        private const int HashSize = 64;
        private const int Iterations = 200000;

        internal static (byte[] Salt, byte[] Hash) HashPassword(string password)
        {
            byte[] salt = GenerateSalt();
            byte[] hash = HashPassword(password, salt, Iterations, HashSize);
            return (salt, hash);
        }

        private static byte[] GenerateSalt()
        {
            byte[] salt = new byte[SaltSize];
            using (var rng = RandomNumberGenerator.Create())
            {
                rng.GetBytes(salt);
            }
            return salt;
        }

        internal static byte[] HashPassword(string password, byte[] salt, int iterations, int hashSize)
        {
            using (var pbkdf2 = new Rfc2898DeriveBytes(password, salt, iterations, HashAlgorithmName.SHA256))
            {
                return pbkdf2.GetBytes(hashSize);
            }
        }

        private static bool FixedTimeEquals(byte[] a, byte[] b)
        {
            if (a.Length != b.Length)
                return false;
            int result = 0;
            for (int i = 0; i < a.Length; i++)
            {
                result |= a[i] ^ b[i];
            }
            return result == 0;
        }

        public static bool VerifyPassword(string password, byte[] saltBase64, byte[] hashBase64)
        {
            byte[] testHash = HashPassword(password, saltBase64, Iterations, HashSize);
            return FixedTimeEquals(hashBase64, testHash);
        }


    }
}