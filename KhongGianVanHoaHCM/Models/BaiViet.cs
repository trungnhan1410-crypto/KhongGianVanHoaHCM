using System.ComponentModel.DataAnnotations;

namespace KhongGianVanHoaHCM.Models;

/// <summary>
/// Bài viết: tư liệu, câu chuyện về Bác, tin hoạt động học tập và làm theo.
/// </summary>
public class BaiViet
{
    [Key]
    public int MaBaiViet { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập tiêu đề")]
    [StringLength(300)]
    [Display(Name = "Tiêu đề")]
    public string TieuDe { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Tóm tắt")]
    public string? TomTat { get; set; }

    [Required(ErrorMessage = "Vui lòng nhập nội dung")]
    [Display(Name = "Nội dung")]
    public string NoiDung { get; set; } = string.Empty;

    [StringLength(255)]
    [Display(Name = "Ảnh đại diện")]
    public string? AnhDaiDien { get; set; }

    [Range(1, int.MaxValue, ErrorMessage = "Vui lòng chọn chuyên mục")]
    [Display(Name = "Chuyên mục")]
    public int MaChuyenMuc { get; set; }

    [StringLength(255)]
    [Display(Name = "Nguồn trích dẫn")]
    public string? NguonTrich { get; set; }

    [Display(Name = "Ngày đăng")]
    public DateTime NgayDang { get; set; } = DateTime.Now;

    [Display(Name = "Lượt xem")]
    public int LuotXem { get; set; }

    [Display(Name = "Bài nổi bật")]
    public bool NoiBat { get; set; }

    [Display(Name = "Hiển thị")]
    public bool HienThi { get; set; } = true;

    [StringLength(100)]
    [Display(Name = "Người đăng")]
    public string? NguoiDang { get; set; }

    public ChuyenMuc? ChuyenMuc { get; set; }
    public ICollection<BinhLuan> BinhLuans { get; set; } = new List<BinhLuan>();
}
