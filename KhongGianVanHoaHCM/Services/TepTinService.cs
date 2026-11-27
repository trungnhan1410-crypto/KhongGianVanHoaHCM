using KhongGianVanHoaHCM.Helpers;

namespace KhongGianVanHoaHCM.Services;

public interface ITepTinService
{
    /// <summary>Lưu ảnh vào wwwroot/uploads/{thuMuc}, trả về URL tương đối (vd: /uploads/baiviet/abc.jpg).</summary>
    Task<string?> LuuAnhAsync(IFormFile? tep, string thuMuc);

    /// <summary>Lưu PDF vào App_Data/tulieu (ngoài wwwroot), trả về tên tệp.</summary>
    Task<string?> LuuPdfAsync(IFormFile? tep);

    /// <summary>Đường dẫn vật lý của tệp PDF tư liệu.</summary>
    string? LayDuongDanPdf(string? tenTep);

    void XoaAnh(string? duongDanAnh);
    void XoaPdf(string? tenTep);
}

/// <summary>
/// Dịch vụ lưu trữ tệp tải lên: kiểm tra phần mở rộng, dung lượng và đặt tên ngẫu nhiên (GUID)
/// để tránh trùng lặp và tấn công path traversal.
/// </summary>
public class TepTinService : ITepTinService
{
    private readonly IWebHostEnvironment _env;

    public TepTinService(IWebHostEnvironment env)
    {
        _env = env;
    }

    private string ThuMucPdf => Path.Combine(_env.ContentRootPath, "App_Data", "tulieu");

    public async Task<string?> LuuAnhAsync(IFormFile? tep, string thuMuc)
    {
        if (tep == null || tep.Length == 0) return null;
        KiemTra(tep, HangSo.DuoiAnhHopLe, HangSo.DungLuongAnhToiDa);

        var duoi = Path.GetExtension(tep.FileName).ToLowerInvariant();
        var thuMucLuu = Path.Combine(_env.WebRootPath, "uploads", thuMuc);
        Directory.CreateDirectory(thuMucLuu);

        var tenTep = $"{Guid.NewGuid():N}{duoi}";
        await using (var luong = new FileStream(Path.Combine(thuMucLuu, tenTep), FileMode.Create))
        {
            await tep.CopyToAsync(luong);
        }
        return $"/uploads/{thuMuc}/{tenTep}";
    }

    public async Task<string?> LuuPdfAsync(IFormFile? tep)
    {
        if (tep == null || tep.Length == 0) return null;
        KiemTra(tep, HangSo.DuoiPdfHopLe, HangSo.DungLuongPdfToiDa);

        // Kiểm tra chữ ký tệp PDF (%PDF) để chặn tệp giả mạo phần mở rộng
        using (var doc = tep.OpenReadStream())
        {
            var dau = new byte[4];
            var soByte = await doc.ReadAsync(dau.AsMemory(0, 4));
            if (soByte < 4 || dau[0] != 0x25 || dau[1] != 0x50 || dau[2] != 0x44 || dau[3] != 0x46)
                throw new InvalidOperationException("Tệp tải lên không phải là tệp PDF hợp lệ.");
        }

        Directory.CreateDirectory(ThuMucPdf);
        var tenTep = $"{Guid.NewGuid():N}.pdf";
        await using (var luong = new FileStream(Path.Combine(ThuMucPdf, tenTep), FileMode.Create))
        {
            await tep.CopyToAsync(luong);
        }
        return tenTep;
    }

    public string? LayDuongDanPdf(string? tenTep)
    {
        if (string.IsNullOrWhiteSpace(tenTep)) return null;
        // Chỉ lấy phần tên tệp, bỏ mọi thành phần thư mục
        var duongDan = Path.Combine(ThuMucPdf, Path.GetFileName(tenTep));
        return System.IO.File.Exists(duongDan) ? duongDan : null;
    }

    public void XoaAnh(string? duongDanAnh)
    {
        if (string.IsNullOrWhiteSpace(duongDanAnh) || !duongDanAnh.StartsWith("/uploads/")) return;
        var duongDan = Path.Combine(_env.WebRootPath, duongDanAnh.TrimStart('/').Replace('/', Path.DirectorySeparatorChar));
        if (System.IO.File.Exists(duongDan)) System.IO.File.Delete(duongDan);
    }

    public void XoaPdf(string? tenTep)
    {
        var duongDan = LayDuongDanPdf(tenTep);
        if (duongDan != null) System.IO.File.Delete(duongDan);
    }

    private static void KiemTra(IFormFile tep, string[] duoiHopLe, long dungLuongToiDa)
    {
        var duoi = Path.GetExtension(tep.FileName).ToLowerInvariant();
        if (!duoiHopLe.Contains(duoi))
            throw new InvalidOperationException($"Chỉ chấp nhận tệp có phần mở rộng: {string.Join(", ", duoiHopLe)}.");
        if (tep.Length > dungLuongToiDa)
            throw new InvalidOperationException($"Dung lượng tệp vượt quá {dungLuongToiDa / 1024 / 1024} MB.");
    }
}
