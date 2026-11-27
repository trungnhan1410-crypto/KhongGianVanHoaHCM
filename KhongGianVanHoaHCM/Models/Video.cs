using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using KhongGianVanHoaHCM.Helpers;

namespace KhongGianVanHoaHCM.Models;

/// <summary>
/// Video tư liệu (nhúng từ YouTube).
/// </summary>
public class Video
{
    [Key]
    public int MaVideo { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tiêu đề video")]
    [StringLength(200)]
    [Display(Name = "Tiêu đề")]
    public string TieuDe { get; set; } = string.Empty;

    [StringLength(1000)]
    [Display(Name = "Mô tả")]
    public string? MoTa { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập liên kết YouTube")]
    [StringLength(255)]
    [Display(Name = "Liên kết YouTube")]
    public string LienKetYoutube { get; set; } = string.Empty;

    [StringLength(20)]
    [Display(Name = "Thời lượng")]
    public string? ThoiLuong { get; set; }

    [Display(Name = "Ngày đăng")]
    public DateTime NgayDang { get; set; } = DateTime.Now;

    [Display(Name = "Lượt xem")]
    public int LuotXem { get; set; }

    [NotMapped]
    public string? MaYoutube => YoutubeHelper.LayMaVideo(LienKetYoutube);
}
