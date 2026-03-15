using Microsoft.EntityFrameworkCore;
using QuanLyPhongTro.Data;
using QuanLyPhongTro.Models;

namespace QuanLyPhongTro.Services
{
    public class ThongBaoService : IThongBaoService
    {
        private readonly ApplicationDbContext _context;

        public ThongBaoService(ApplicationDbContext context)
        {
            _context = context;
        }

        public async Task<IEnumerable<ThongBao>> GetThongBaosByUserIdAsync(string userId)
        {
            Console.WriteLine($"Querying notifications for userId: {userId}");
            var thongBaos = await _context.ThongBaos
                .Where(t => t.IdUserNhan == userId)
                .OrderByDescending(t => t.NgayTao)
                .ToListAsync();
            
            Console.WriteLine($"Database query returned {thongBaos.Count} notifications");
            foreach (var tb in thongBaos)
            {
                Console.WriteLine($"Notification: {tb.IdThongBao}, Title: {tb.TieuDe}, Read: {tb.DaDoc}");
            }
            
            return thongBaos;
        }

        public async Task<ThongBao> GetThongBaoByIdAsync(string id)
        {
            return await _context.ThongBaos.FindAsync(id);
        }

        public async Task<bool> DaDocThongBaoAsync(string id)
        {
            var thongBao = await _context.ThongBaos.FindAsync(id);
            if (thongBao == null) return false;

            thongBao.DaDoc = true;
            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<bool> DaDocTatCaAsync(string userId)
        {
            var thongBaos = await _context.ThongBaos
                .Where(t => t.IdUserNhan == userId && !t.DaDoc)
                .ToListAsync();

            foreach (var tb in thongBaos)
            {
                tb.DaDoc = true;
            }

            await _context.SaveChangesAsync();
            return true;
        }

        public async Task<ThongBao> TaoThongBaoAsync(string tieuDe, string noiDung, string idUserNhan, string? idUserTao, string loaiThongBao, string? duongDan)
        {
            Console.WriteLine($"Creating notification: {tieuDe} for user {idUserNhan}");
            
            var thongBao = new ThongBao
            {
                IdThongBao = GenerateId(),
                TieuDe = tieuDe,
                NoiDung = noiDung,
                NgayTao = DateTime.Now,
                DaDoc = false,
                IdUserNhan = idUserNhan,
                IdUserTao = idUserTao,
                LoaiThongBao = loaiThongBao,
                DuongDan = duongDan
            };

            Console.WriteLine($"Notification details: ID={thongBao.IdThongBao}, Type={loaiThongBao}, Created={thongBao.NgayTao}");

            _context.ThongBaos.Add(thongBao);
            await _context.SaveChangesAsync();
            
            Console.WriteLine($"Notification saved to database successfully");
            
            return thongBao;
        }

        public async Task<int> GetSoThongBaoChuaDocAsync(string userId)
        {
            return await _context.ThongBaos
                .CountAsync(t => t.IdUserNhan == userId && !t.DaDoc);
        }

        private string GenerateId()
        {
            // "TB" (2 ký tự) + 18 ký tự hex từ Guid = đúng 20 ký tự (bằng giới hạn [StringLength(20)])
            // Guid.NewGuid() đảm bảo tính duy nhất tuyệt đối, thread-safe
            // Không bị trùng dù gọi đồng thời hàng loạt (ví dụ: NhacNhoThanhToanService)
            return "TB" + Guid.NewGuid().ToString("N")[..18].ToUpperInvariant();
        }
    }
}
