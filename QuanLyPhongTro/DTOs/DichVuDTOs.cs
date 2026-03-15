    using System.ComponentModel.DataAnnotations;

    namespace QuanLyPhongTro.DTOs
    {
        public class ThemDichVuRequest
        {
            [Required(ErrorMessage = "Tên dịch vụ không được để trống")]
            [StringLength(50, ErrorMessage = "Tên dịch vụ không được vượt quá 50 ký tự")]
            [Display(Name = "Tên dịch vụ")]
            public string TenDv { get; set; } = string.Empty;

            [Required(ErrorMessage = "Đơn vị không được để trống")]
            [StringLength(5, ErrorMessage = "Đơn vị không được vượt quá 5 ký tự")]
            [Display(Name = "Đơn vị tính")]
            public string DonVi { get; set; } = string.Empty;

            [Required(ErrorMessage = "Giá không được để trống")]
            [Range(0.01, double.MaxValue, ErrorMessage = "Giá phải là số dương lớn hơn 0")]
            [Display(Name = "Giá dịch vụ")]
            public double Gia { get; set; }
        }

        public class SuaDichVuRequest
        {
            [Required(ErrorMessage = "ID dịch vụ không được để trống")]
            [StringLength(6, MinimumLength = 6, ErrorMessage = "ID dịch vụ phải có đúng 6 ký tự")]
            [RegularExpression(@"^DV\d{4}$", ErrorMessage = "ID dịch vụ phải có định dạng 'DVxxxx' với 4 số cuối")]
            [Display(Name = "ID dịch vụ")]
            public string IdDichVu { get; set; } = string.Empty;

            [Required(ErrorMessage = "Tên dịch vụ không được để trống")]
            [StringLength(50, ErrorMessage = "Tên dịch vụ không được vượt quá 50 ký tự")]
            [Display(Name = "Tên dịch vụ")]
            public string TenDv { get; set; } = string.Empty;

            [Required(ErrorMessage = "Đơn vị không được để trống")]
            [StringLength(5, ErrorMessage = "Đơn vị không được vượt quá 5 ký tự")]
            [Display(Name = "Đơn vị tính")]
            public string DonVi { get; set; } = string.Empty;

            [Required(ErrorMessage = "Giá không được để trống")]
            [Range(0.01, double.MaxValue, ErrorMessage = "Giá phải là số dương lớn hơn 0")]
            [Display(Name = "Giá dịch vụ")]
            public double Gia { get; set; }

            [Required(ErrorMessage = "Trạng thái không được để trống")]
            [Display(Name = "Trạng thái dịch vụ")]
            public bool TrangThai { get; set; }
        }

        public class XoaDichVuRequest
        {
            [Required(ErrorMessage = "ID dịch vụ không được để trống")]
            [StringLength(6, MinimumLength = 6, ErrorMessage = "ID dịch vụ phải có đúng 6 ký tự")]
            [RegularExpression(@"^DV\d{4}$", ErrorMessage = "ID dịch vụ phải có định dạng 'DVxxxx' với 4 số cuối")]
            [Display(Name = "ID dịch vụ")]
            public string IdDichVu { get; set; } = string.Empty;
        }
    }
