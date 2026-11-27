using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KhongGianVanHoaHCM.Models;

/// <summary>
/// Câu hỏi được phát cho một lượt thi và đáp án thí sinh đã chọn.
/// Khóa chính kép (MaLuotThi, MaCauHoi) – cấu hình trong DbContext.
/// </summary>
public class ChiTietLuotThi
{
    public int MaLuotThi { get; set; }

    public int MaCauHoi { get; set; }

    [Display(Name = "Thứ tự câu")]
    public int ThuTu { get; set; }

    [StringLength(1)]
    [Display(Name = "Đáp án chọn")]
    public string? DapAnChon { get; set; }

    public LuotThi? LuotThi { get; set; }
    public CauHoi? CauHoi { get; set; }

    [NotMapped]
    public bool DungHayKhong => CauHoi != null && DapAnChon == CauHoi.DapAnDung;
}
