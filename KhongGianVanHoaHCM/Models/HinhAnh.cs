using System.ComponentModel.DataAnnotations;

namespace KhongGianVanHoaHCM.Models;

/// <summary>
/// Hình ảnh tư liệu và hoạt động trong thư viện ảnh.
/// </summary>
public class HinhAnh
{
    [Key]
    public int MaHinhAnh { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tiêu đề ảnh")]
    [StringLength(200)]
    [Display(Name = "Tiêu đề")]
    public string TieuDe { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Chú thích")]
    public string? MoTa { get; set; }

    [Required, StringLength(255)]
    [Display(Name = "Đường dẫn ảnh")]
    public string DuongDan { get; set; } = string.Empty;

    [StringLength(100)]
    [Display(Name = "Chủ đề")]
    public string? ChuDe { get; set; }

    [Display(Name = "Ngày đăng")]
    public DateTime NgayDang { get; set; } = DateTime.Now;
}
