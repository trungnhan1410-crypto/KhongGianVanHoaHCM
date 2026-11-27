using System.ComponentModel.DataAnnotations;

namespace KhongGianVanHoaHCM.Models;

/// <summary>
/// Sổ cảm tưởng trực tuyến: thành viên ghi cảm nghĩ sau khi tham quan không gian.
/// </summary>
public class SoCamTuong
{
    [Key]
    public int MaCamTuong { get; set; }

    [Required, StringLength(450)]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập cảm tưởng")]
    [StringLength(2000, MinimumLength = 10, ErrorMessage = "Cảm tưởng từ 10 đến 2000 ký tự")]
    [Display(Name = "Cảm tưởng")]
    public string NoiDung { get; set; } = string.Empty;

    [Display(Name = "Ngày viết")]
    public DateTime NgayViet { get; set; } = DateTime.Now;

    [Display(Name = "Hiển thị công khai")]
    public bool HienThi { get; set; }

    public ApplicationUser? User { get; set; }
}
