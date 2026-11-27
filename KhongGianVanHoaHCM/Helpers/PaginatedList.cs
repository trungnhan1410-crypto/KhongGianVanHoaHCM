using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Helpers;

/// <summary>
/// Danh sách có phân trang, truy vấn Skip/Take trực tiếp trên cơ sở dữ liệu.
/// </summary>
public class PaginatedList<T> : List<T>
{
    public int TrangHienTai { get; }
    public int TongSoTrang { get; }
    public int TongSoMuc { get; }

    public PaginatedList(List<T> danhSach, int tongSoMuc, int trang, int kichThuocTrang)
    {
        TrangHienTai = trang;
        TongSoMuc = tongSoMuc;
        TongSoTrang = Math.Max(1, (int)Math.Ceiling(tongSoMuc / (double)kichThuocTrang));
        AddRange(danhSach);
    }

    public bool CoTrangTruoc => TrangHienTai > 1;
    public bool CoTrangSau => TrangHienTai < TongSoTrang;

    public static async Task<PaginatedList<T>> TaoAsync(IQueryable<T> nguon, int trang, int kichThuocTrang)
    {
        var tongSo = await nguon.CountAsync();
        var tongSoTrang = Math.Max(1, (int)Math.Ceiling(tongSo / (double)kichThuocTrang));
        trang = Math.Clamp(trang, 1, tongSoTrang);
        var danhSach = await nguon.Skip((trang - 1) * kichThuocTrang).Take(kichThuocTrang).ToListAsync();
        return new PaginatedList<T>(danhSach, tongSo, trang, kichThuocTrang);
    }
}

/// <summary>Dữ liệu cho partial view _PhanTrang.</summary>
public class PhanTrangViewModel
{
    public int TrangHienTai { get; set; }
    public int TongSoTrang { get; set; }
    public string Action { get; set; } = "Index";
    public Dictionary<string, string> ThamSo { get; set; } = new();

    public Dictionary<string, string> ThamSoTrang(int trang)
    {
        var ketQua = new Dictionary<string, string>(ThamSo) { ["trang"] = trang.ToString() };
        return ketQua;
    }

    public static PhanTrangViewModel Tao<T>(PaginatedList<T> ds, object? thamSo = null, string action = "Index")
    {
        var dict = new Dictionary<string, string>();
        if (thamSo != null)
        {
            foreach (var p in thamSo.GetType().GetProperties())
            {
                var giaTri = p.GetValue(thamSo);
                if (giaTri != null && !string.IsNullOrEmpty(giaTri.ToString()))
                    dict[p.Name] = giaTri.ToString()!;
            }
        }
        return new PhanTrangViewModel
        {
            TrangHienTai = ds.TrangHienTai,
            TongSoTrang = ds.TongSoTrang,
            Action = action,
            ThamSo = dict
        };
    }
}
