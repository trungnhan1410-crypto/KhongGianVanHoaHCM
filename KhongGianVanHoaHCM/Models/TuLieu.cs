using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace KhongGianVanHoaHCM.Models;

public enum LoaiTuLieu
{
    [Display(Name = "Sách")]
    Sach = 0,

    [Display(Name = "Tài liệu – Chuyên đề")]
    TaiLieu = 1,

    [Display(Name = "Văn kiện – Nghị quyết")]
    VanKien = 2
}

/// <summary>
/// Tủ sách điện tử: sách, tài liệu, văn kiện về Chủ tịch Hồ Chí Minh (có thể kèm tệp PDF).
/// </summary>
public class TuLieu
{
    [Key]
    public int MaTuLieu { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tên tư liệu")]
    [StringLength(300)]
    [Display(Name = "Tên tư liệu")]
    public string TenTuLieu { get; set; } = string.Empty;

    [StringLength(200)]
    [Display(Name = "Tác giả")]
    public string? TacGia { get; set; }

    [StringLength(200)]
    [Display(Name = "Nhà xuất bản / Cơ quan ban hành")]
    public string? NhaXuatBan { get; set; }

    [Range(1800, 2100, ErrorMessage = "Năm không hợp lệ")]
    [Display(Name = "Năm xuất bản")]
    public int? NamXuatBan { get; set; }

    [Display(Name = "Loại tư liệu")]
    public LoaiTuLieu Loai { get; set; } = LoaiTuLieu.Sach;

    [Display(Name = "Giới thiệu")]
    public string? MoTa { get; set; }

    [StringLength(255)]
    [Display(Name = "Ảnh bìa")]
    public string? AnhBia { get; set; }

    /// <summary>Tên tệp PDF lưu trong App_Data/tulieu (không công khai trực tiếp).</summary>
    [StringLength(255)]
    [Display(Name = "Tệp PDF")]
    public string? TepPdf { get; set; }

    [Display(Name = "Lượt đọc")]
    public int LuotXem { get; set; }

    [Display(Name = "Ngày cập nhật")]
    public DateTime NgayTao { get; set; } = DateTime.Now;

    [NotMapped]
    public bool CoBanDienTu => !string.IsNullOrEmpty(TepPdf);
}
