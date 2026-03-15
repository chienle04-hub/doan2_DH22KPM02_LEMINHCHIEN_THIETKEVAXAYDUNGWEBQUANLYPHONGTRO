using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;

namespace QuanLyPhongTro.DTOs
{
    public class CapNhatThanhToanRequest
    {
        [Required(ErrorMessage = "Số phòng không được để trống")]
        public required string SoPhong { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Chỉ số điện mới phải >= 0")]
        public int? ChiSoDienMoi { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Chỉ số nước mới phải >= 0")]
        public int? ChiSoNuocMoi { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Số điện phải >= 0")]
        public int? SoDien { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Số nước phải >= 0")]
        public int? SoNuoc { get; set; }
    }

    public class CapNhatChiSoCuRequest
    {
        [Required(ErrorMessage = "Số phòng không được để trống")]
        public required string SoPhong { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Chỉ số điện cũ phải >= 0")]
        public required int ChiSoDienCu { get; set; }

        [Range(0, int.MaxValue, ErrorMessage = "Chỉ số nước cũ phải >= 0")]
        public required int ChiSoNuocCu { get; set; }
    }

    public class PhieuThuChiTietDichVuItem
    {
        public string IdDichVu { get; set; } = string.Empty;
        public string TenDv { get; set; } = string.Empty;
        public string DonVi { get; set; } = string.Empty;
        public double Gia { get; set; }
    }

    public class PhieuThuChiTietDienNuoc
    {
        public int ChiSoCu { get; set; }
        public int ChiSoMoi { get; set; }
        public int SoTieuThu { get; set; }
        public double DonGia { get; set; }
        public double ThanhTien { get; set; }
    }

    public class PhieuThuChiTietResponse
    {
        public string IdThanhToan { get; set; } = string.Empty;
        public string SoPhong { get; set; } = string.Empty;
        public string IdUser { get; set; } = string.Empty;
        public string HoTen { get; set; } = string.Empty;

        public DateTime NgayTt { get; set; }
        public DateTime TuNgay { get; set; }
        public DateTime DenNgay { get; set; }

        public bool DaThanhToan { get; set; }
        public string Pttt { get; set; } = string.Empty;
        public bool TrangThai { get; set; }

        public double GiaPhong { get; set; }
        public PhieuThuChiTietDienNuoc Dien { get; set; } = new PhieuThuChiTietDienNuoc();
        public PhieuThuChiTietDienNuoc Nuoc { get; set; } = new PhieuThuChiTietDienNuoc();

        public List<PhieuThuChiTietDichVuItem> DichVuKhac { get; set; } = new List<PhieuThuChiTietDichVuItem>();

        public double TongTien { get; set; }
        public double TongTienTinhLai { get; set; }
    }
}
