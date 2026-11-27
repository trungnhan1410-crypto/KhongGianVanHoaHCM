using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KhongGianVanHoaHCM.Models;

/// <summary>
/// Một lượt làm bài thi của thành viên.
/// </summary>
public class LuotThi
{
    [Key]
    public int MaLuotThi { get; set; }

    public int MaCuocThi { get; set; }

    [Required, StringLength(450)]
    public string UserId { get; set; } = string.Empty;

    [Display(Name = "Bắt đầu lúc")]
    public DateTime ThoiGianBatDau { get; set; } = DateTime.Now;

    [Display(Name = "Nộp bài lúc")]
    public DateTime? ThoiGianNop { get; set; }

    [Display(Name = "Số câu đúng")]
    public int SoCauDung { get; set; }

    [Display(Name = "Tổng số câu")]
    public int TongSoCau { get; set; }

    [Column(TypeName = "decimal(5,2)")]
    [Display(Name = "Điểm (thang 10)")]
    public decimal Diem { get; set; }

    [Display(Name = "Đã nộp")]
    public bool DaNop { get; set; }

    public CuocThi? CuocThi { get; set; }
    public ApplicationUser? User { get; set; }
    public ICollection<ChiTietLuotThi> ChiTietLuotThis { get; set; } = new List<ChiTietLuotThi>();

    [NotMapped]
    public TimeSpan? ThoiGianLam => ThoiGianNop.HasValue ? ThoiGianNop.Value - ThoiGianBatDau : null;
}
