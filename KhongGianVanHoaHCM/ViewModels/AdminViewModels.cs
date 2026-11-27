using KhongGianVanHoaHCM.Models;

namespace KhongGianVanHoaHCM.ViewModels;

public class ThongKeItem
{
    public string Nhan { get; set; } = string.Empty;
    public int GiaTri { get; set; }
}

public class DashboardViewModel
{
    public int TongBaiViet { get; set; }
    public int TongLuotXemBaiViet { get; set; }
    public int TongTuLieu { get; set; }
    public int TongHinhAnh { get; set; }
    public int TongVideo { get; set; }
    public int TongThanhVien { get; set; }
    public int TongLuotThi { get; set; }
    public decimal DiemTrungBinh { get; set; }
    public int BinhLuanChoDuyet { get; set; }
    public int DangKyChoDuyet { get; set; }
    public int CamTuongChoDuyet { get; set; }

    public List<ThongKeItem> LuotThiTheoThang { get; set; } = new();
    public List<ThongKeItem> BaiVietTheoChuyenMuc { get; set; } = new();
    public List<BaiViet> BaiXemNhieu { get; set; } = new();
    public List<LuotThi> LuotThiMoi { get; set; } = new();
}

public class NguoiDungViewModel
{
    public string Id { get; set; } = string.Empty;
    public string HoTen { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? DonVi { get; set; }
    public string? LoaiThanhVien { get; set; }
    public string VaiTro { get; set; } = string.Empty;
    public bool BiKhoa { get; set; }
    public DateTime NgayTao { get; set; }
}
