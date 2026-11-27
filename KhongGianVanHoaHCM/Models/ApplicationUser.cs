using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Identity;

namespace KhongGianVanHoaHCM.Models;

/// <summary>
/// Người dùng hệ thống (mở rộng từ IdentityUser của ASP.NET Core Identity).
/// </summary>
public class ApplicationUser : IdentityUser
{
    [Required, StringLength(100)]
    [Display(Name = "Họ và tên")]
    public string HoTen { get; set; } = string.Empty;

    [StringLength(150)]
    [Display(Name = "Đơn vị (Khoa/Lớp/Phòng ban)")]
    public string? DonVi { get; set; }

    [StringLength(30)]
    [Display(Name = "Đối tượng")]
    public string? LoaiThanhVien { get; set; }

    [Display(Name = "Ngày tạo")]
    public DateTime NgayTao { get; set; } = DateTime.Now;

    public ICollection<BinhLuan> BinhLuans { get; set; } = new List<BinhLuan>();
    public ICollection<LuotThi> LuotThis { get; set; } = new List<LuotThi>();
    public ICollection<DangKyLamTheo> DangKyLamTheos { get; set; } = new List<DangKyLamTheo>();
    public ICollection<SoCamTuong> SoCamTuongs { get; set; } = new List<SoCamTuong>();
}
