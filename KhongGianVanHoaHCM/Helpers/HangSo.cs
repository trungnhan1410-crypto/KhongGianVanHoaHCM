namespace KhongGianVanHoaHCM.Helpers;

/// <summary>Tên các vai trò (role) trong hệ thống.</summary>
public static class VaiTro
{
    public const string Admin = "Admin";
    public const string ThanhVien = "ThanhVien";

    public static readonly string[] TatCa = { Admin, ThanhVien };

    public static string TenHienThi(string vaiTro) => vaiTro switch
    {
        Admin => "Quản trị viên",
        ThanhVien => "Thành viên",
        _ => vaiTro
    };
}

/// <summary>Các hằng số dùng chung.</summary>
public static class HangSo
{
    public const string TenDonVi = "Đại học Trà Vinh";
    public const string TenWebsite = "Không gian văn hóa Hồ Chí Minh";

    public static readonly string[] LoaiThanhVien = { "Sinh viên", "Giảng viên", "Cán bộ – Viên chức", "Khách" };
    public static readonly string[] XepLoaiLamTheo = { "Xuất sắc", "Tốt", "Khá", "Đạt", "Chưa đạt" };

    public const long DungLuongAnhToiDa = 5 * 1024 * 1024;      // 5 MB
    public const long DungLuongPdfToiDa = 50 * 1024 * 1024;     // 50 MB
    public static readonly string[] DuoiAnhHopLe = { ".jpg", ".jpeg", ".png", ".gif", ".webp" };
    public static readonly string[] DuoiPdfHopLe = { ".pdf" };

    /// <summary>Năm học hiện tại theo quy ước: từ tháng 8 là năm học mới.</summary>
    public static string NamHocHienTai()
    {
        var homNay = DateTime.Today;
        var namDau = homNay.Month >= 8 ? homNay.Year : homNay.Year - 1;
        return $"{namDau}-{namDau + 1}";
    }
}
