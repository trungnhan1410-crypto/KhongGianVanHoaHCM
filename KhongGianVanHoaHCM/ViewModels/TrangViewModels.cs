using KhongGianVanHoaHCM.Helpers;
using KhongGianVanHoaHCM.Models;

namespace KhongGianVanHoaHCM.ViewModels;

public class TrangChuViewModel
{
    public List<BaiViet> BaiNoiBat { get; set; } = new();
    public List<BaiViet> BaiMoi { get; set; } = new();
    public List<SuKien> SuKienTieuBieu { get; set; } = new();
    public List<TuLieu> TuLieuMoi { get; set; } = new();
    public List<Video> VideoMoi { get; set; } = new();
    public List<CuocThi> CuocThiDangMo { get; set; } = new();
    public List<SoCamTuong> CamTuongMoi { get; set; } = new();
    public int TongBaiViet { get; set; }
    public int TongTuLieu { get; set; }
    public int TongThanhVien { get; set; }
    public int TongLuotThi { get; set; }
}

public class BaiVietIndexViewModel
{
    public string? TuKhoa { get; set; }
    public int? ChuyenMuc { get; set; }
    public ChuyenMuc? ChuyenMucDangXem { get; set; }
    public PaginatedList<BaiViet> BaiViets { get; set; } = null!;
    public List<BaiViet> XemNhieu { get; set; } = new();
}

public class BaiVietChiTietViewModel
{
    public BaiViet BaiViet { get; set; } = null!;
    public List<BinhLuan> BinhLuans { get; set; } = new();
    public List<BaiViet> BaiLienQuan { get; set; } = new();
}

public class TuSachIndexViewModel
{
    public string? TuKhoa { get; set; }
    public LoaiTuLieu? Loai { get; set; }
    public bool ChiBanDienTu { get; set; }
    public PaginatedList<TuLieu> TuLieus { get; set; } = null!;
}

public class LamBaiViewModel
{
    public LuotThi LuotThi { get; set; } = null!;
    public List<ChiTietLuotThi> CauHois { get; set; } = new();
    public int SoGiayConLai { get; set; }
}

public class XepHangItem
{
    public string HoTen { get; set; } = string.Empty;
    public string? DonVi { get; set; }
    public decimal DiemCaoNhat { get; set; }
    public double ThoiGianNhanhNhat { get; set; }
    public int SoLuot { get; set; }
}

public class CuocThiChiTietViewModel
{
    public CuocThi CuocThi { get; set; } = null!;
    public int SoCauTrongNganHang { get; set; }
    public List<LuotThi> LuotThiCuaToi { get; set; } = new();
    public List<XepHangItem> BangXepHang { get; set; } = new();
}
