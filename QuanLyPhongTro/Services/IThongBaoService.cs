using QuanLyPhongTro.Models;

namespace QuanLyPhongTro.Services
{
    public interface IThongBaoService
    {
        Task<IEnumerable<ThongBao>> GetThongBaosByUserIdAsync(string userId);
        Task<ThongBao> GetThongBaoByIdAsync(string id);
        Task<bool> DaDocThongBaoAsync(string id);
        Task<bool> DaDocTatCaAsync(string userId);
        Task<ThongBao> TaoThongBaoAsync(string tieuDe, string noiDung, string idUserNhan, string? idUserTao, string loaiThongBao, string? duongDan);
        Task<int> GetSoThongBaoChuaDocAsync(string userId);
    }
}
