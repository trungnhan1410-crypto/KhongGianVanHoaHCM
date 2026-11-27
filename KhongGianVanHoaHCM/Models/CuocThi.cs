using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KhongGianVanHoaHCM.Models;

/// <summary>
/// Cuộc thi trắc nghiệm trực tuyến tìm hiểu về cuộc đời, sự nghiệp của Bác.
/// </summary>
public class CuocThi
{
    [Key]
    public int MaCuocThi { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên cuộc thi")]
    [StringLength(250)]
    [Display(Name = "Tên cuộc thi")]
    public string TenCuocThi { get; set; } = string.Empty;

    [Display(Name = "Thể lệ / Mô tả")]
    public string? MoTa { get; set; }

    [DataType(DataType.DateTime)]
    [Display(Name = "Bắt đầu")]
    public DateTime NgayBatDau { get; set; } = DateTime.Today;

    [DataType(DataType.DateTime)]
    [Display(Name = "Kết thúc")]
    public DateTime NgayKetThuc { get; set; } = DateTime.Today.AddDays(30);

    [Range(1, 180, ErrorMessage = "Thời gian làm bài từ 1 đến 180 phút")]
    [Display(Name = "Thời gian làm bài (phút)")]
    public int ThoiGianLamBai { get; set; } = 15;

    [Range(1, 100, ErrorMessage = "Số câu mỗi lượt từ 1 đến 100")]
    [Display(Name = "Số câu hỏi mỗi lượt")]
    public int SoCauHoi { get; set; } = 10;

    [Range(1, 20, ErrorMessage = "Số lượt thi từ 1 đến 20")]
    [Display(Name = "Số lượt thi tối đa")]
    public int SoLanThiToiDa { get; set; } = 3;

    [Display(Name = "Đang mở")]
    public bool DangMo { get; set; } = true;

    public ICollection<CauHoi> CauHois { get; set; } = new List<CauHoi>();
    public ICollection<LuotThi> LuotThis { get; set; } = new List<LuotThi>();

    [NotMapped]
    public bool DangDienRa => DangMo && DateTime.Now >= NgayBatDau && DateTime.Now <= NgayKetThuc;
}
