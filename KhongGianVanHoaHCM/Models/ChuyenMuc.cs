using System.ComponentModel.DataAnnotations;

namespace KhongGianVanHoaHCM.Models;

/// <summary>
/// Chuyên mục bài viết (Tiểu sử – Sự nghiệp, Tư tưởng Hồ Chí Minh, ...).
/// </summary>
public class ChuyenMuc
{
    [Key]
    public int MaChuyenMuc { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên chuyên mục")]
    [StringLength(150)]
    [Display(Name = "Tên chuyên mục")]
    public string TenChuyenMuc { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [Range(0, 999)]
    [Display(Name = "Thứ tự hiển thị")]
    public int ThuTu { get; set; }

    [Display(Name = "Hiển thị trên menu")]
    public bool HienThi { get; set; } = true;

    public ICollection<BaiViet> BaiViets { get; set; } = new List<BaiViet>();
}
