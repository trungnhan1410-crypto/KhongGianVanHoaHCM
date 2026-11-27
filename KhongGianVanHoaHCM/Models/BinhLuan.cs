using System.ComponentModel.DataAnnotations;

namespace KhongGianVanHoaHCM.Models;

/// <summary>
/// Bình luận của thành viên trên bài viết (phải được quản trị viên duyệt mới hiển thị).
/// </summary>
public class BinhLuan
{
    [Key]
    public int MaBinhLuan { get; set; }

    public int MaBaiViet { get; set; }

    [Required, StringLength(450)]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập nội dung bình luận")]
    [StringLength(1000, ErrorMessage = "Bình luận tối đa 1000 ký tự")]
    [Display(Name = "Nội dung")]
    public string NoiDung { get; set; } = string.Empty;

    [Display(Name = "Thời gian gửi")]
    public DateTime NgayGui { get; set; } = DateTime.Now;

    [Display(Name = "Đã duyệt")]
    public bool DaDuyet { get; set; }

    public BaiViet? BaiViet { get; set; }
    public ApplicationUser? User { get; set; }
}
