using System.ComponentModel.DataAnnotations;

namespace KhongGianVanHoaHCM.Models;

/// <summary>
/// Câu hỏi trắc nghiệm 4 phương án thuộc một cuộc thi.
/// </summary>
public class CauHoi
{
    [Key]
    public int MaCauHoi { get; set; }

    public int MaCuocThi { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập nội dung câu hỏi")]
    [StringLength(1000)]
    [Display(Name = "Nội dung câu hỏi")]
    public string NoiDung { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nhập phương án A"), StringLength(500)]
    [Display(Name = "Phương án A")]
    public string PhuongAnA { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nhập phương án B"), StringLength(500)]
    [Display(Name = "Phương án B")]
    public string PhuongAnB { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nhập phương án C"), StringLength(500)]
    [Display(Name = "Phương án C")]
    public string PhuongAnC { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nhập phương án D"), StringLength(500)]
    [Display(Name = "Phương án D")]
    public string PhuongAnD { get; set; } = string.Empty;

    [Required(ErrorMessage = "Chọn đáp án đúng")]
    [RegularExpression("^[ABCD]$", ErrorMessage = "Đáp án phải là A, B, C hoặc D")]
    [StringLength(1)]
    [Display(Name = "Đáp án đúng")]
    public string DapAnDung { get; set; } = "A";

    [StringLength(1000)]
    [Display(Name = "Giải thích")]
    public string? GiaiThich { get; set; }

    public CuocThi? CuocThi { get; set; }
    public ICollection<ChiTietLuotThi> ChiTietLuotThis { get; set; } = new List<ChiTietLuotThi>();

    /// <summary>Lấy nội dung phương án theo ký tự A/B/C/D.</summary>
    public string LayPhuongAn(string? kyTu) => kyTu switch
    {
        "A" => PhuongAnA,
        "B" => PhuongAnB,
        "C" => PhuongAnC,
        "D" => PhuongAnD,
        _ => string.Empty
    };
}
