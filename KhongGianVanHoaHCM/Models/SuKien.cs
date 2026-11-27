using System.ComponentModel.DataAnnotations;

namespace KhongGianVanHoaHCM.Models;

/// <summary>
/// Mốc sự kiện trong biên niên cuộc đời và sự nghiệp của Chủ tịch Hồ Chí Minh.
/// </summary>
public class SuKien
{
    [Key]
    public int MaSuKien { get; set; }

    [Range(1800, 2100, ErrorMessage = "Năm không hợp lệ")]
    [Display(Name = "Năm")]
    public int Nam { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập thời gian")]
    [StringLength(50)]
    [Display(Name = "Thời gian (hiển thị)")]
    public string ThoiGian { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập tiêu đề")]
    [StringLength(200)]
    [Display(Name = "Sự kiện")]
    public string TieuDe { get; set; } = string.Empty;

    [StringLength(2000)]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [Range(0, 999)]
    [Display(Name = "Thứ tự trong năm")]
    public int ThuTu { get; set; }
}
