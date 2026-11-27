using System.ComponentModel.DataAnnotations;

namespace KhongGianVanHoaHCM.Models;

public enum TrangThaiDangKy
{
    [Display(Name = "Chờ duyệt")]
    ChoDuyet = 0,

    [Display(Name = "Đã duyệt – đang thực hiện")]
    DaDuyet = 1,

    [Display(Name = "Hoàn thành")]
    HoanThanh = 2,

    [Display(Name = "Không duyệt")]
    KhongDuyet = 3
}

/// <summary>
/// Bản đăng ký "Học tập và làm theo tư tưởng, đạo đức, phong cách Hồ Chí Minh" của thành viên.
/// </summary>
public class DangKyLamTheo
{
    [Key]
    public int MaDangKy { get; set; }

    [Required, StringLength(450)]
    public string UserId { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập năm học")]
    [StringLength(20)]
    [Display(Name = "Năm học")]
    public string NamHoc { get; set; } = string.Empty;

    [Required(ErrorMessage = "Vui lòng nhập nội dung đăng ký")]
    [StringLength(2000)]
    [Display(Name = "Nội dung đăng ký làm theo")]
    public string NoiDungDangKy { get; set; } = string.Empty;

    [StringLength(2000)]
    [Display(Name = "Kết quả thực hiện")]
    public string? KetQuaThucHien { get; set; }

    [Display(Name = "Ngày đăng ký")]
    public DateTime NgayDangKy { get; set; } = DateTime.Now;

    [Display(Name = "Cập nhật lần cuối")]
    public DateTime? NgayCapNhat { get; set; }

    [Display(Name = "Trạng thái")]
    public TrangThaiDangKy TrangThai { get; set; } = TrangThaiDangKy.ChoDuyet;

    [StringLength(30)]
    [Display(Name = "Xếp loại")]
    public string? XepLoai { get; set; }

    [StringLength(1000)]
    [Display(Name = "Nhận xét của đơn vị")]
    public string? NhanXet { get; set; }

    public ApplicationUser? User { get; set; }
}
