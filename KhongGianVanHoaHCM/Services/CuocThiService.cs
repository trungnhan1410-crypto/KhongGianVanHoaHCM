using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Models;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Services;

/// <summary>Kết quả xử lý nghiệp vụ trả về cho Controller.</summary>
public record KetQuaXuLy(bool ThanhCong, string ThongBao, int? Ma = null)
{
    public static KetQuaXuLy ThanhCongVoi(string thongBao, int? ma = null) => new(true, thongBao, ma);
    public static KetQuaXuLy Loi(string thongBao) => new(false, thongBao);
}

public interface ICuocThiService
{
    /// <summary>Tạo lượt thi mới: kiểm tra điều kiện và bốc ngẫu nhiên câu hỏi.</summary>
    Task<KetQuaXuLy> BatDauLuotThiAsync(int maCuocThi, string userId);

    /// <summary>Chấm điểm và lưu bài làm.</summary>
    Task<KetQuaXuLy> NopBaiAsync(int maLuotThi, string userId, IDictionary<int, string?> traLoi);

    /// <summary>Thời điểm hết giờ làm bài của một lượt thi.</summary>
    DateTime ThoiDiemHetGio(LuotThi luotThi);
}

public class CuocThiService : ICuocThiService
{
    // Cho phép trễ tối đa 30 giây do độ trễ mạng khi tự động nộp bài
    private static readonly TimeSpan ThoiGianAnHan = TimeSpan.FromSeconds(30);

    private readonly KGVHDbContext _db;

    public CuocThiService(KGVHDbContext db)
    {
        _db = db;
    }

    public DateTime ThoiDiemHetGio(LuotThi luotThi) =>
        luotThi.ThoiGianBatDau.AddMinutes(luotThi.CuocThi?.ThoiGianLamBai ?? 0);

    public async Task<KetQuaXuLy> BatDauLuotThiAsync(int maCuocThi, string userId)
    {
        var cuocThi = await _db.CuocThis.FirstOrDefaultAsync(c => c.MaCuocThi == maCuocThi);
        if (cuocThi == null) return KetQuaXuLy.Loi("Cuộc thi không tồn tại.");
        if (!cuocThi.DangDienRa) return KetQuaXuLy.Loi("Cuộc thi chưa mở hoặc đã kết thúc.");

        // Nếu còn lượt chưa nộp và chưa hết giờ thì cho làm tiếp
        var luotDangLam = await _db.LuotThis
            .Include(l => l.CuocThi)
            .Where(l => l.MaCuocThi == maCuocThi && l.UserId == userId && !l.DaNop)
            .OrderByDescending(l => l.ThoiGianBatDau)
            .FirstOrDefaultAsync();
        if (luotDangLam != null && DateTime.Now <= ThoiDiemHetGio(luotDangLam))
            return KetQuaXuLy.ThanhCongVoi("Tiếp tục lượt thi đang làm dở.", luotDangLam.MaLuotThi);

        // Lượt quá giờ mà chưa nộp -> tự động chấm với các câu đã lưu
        if (luotDangLam != null)
            await ChamDiemAsync(luotDangLam, new Dictionary<int, string?>());

        var soLuotDaThi = await _db.LuotThis.CountAsync(l => l.MaCuocThi == maCuocThi && l.UserId == userId);
        if (soLuotDaThi >= cuocThi.SoLanThiToiDa)
            return KetQuaXuLy.Loi($"Bạn đã dùng hết {cuocThi.SoLanThiToiDa} lượt thi của cuộc thi này.");

        var tongCauHoi = await _db.CauHois.CountAsync(c => c.MaCuocThi == maCuocThi);
        if (tongCauHoi == 0) return KetQuaXuLy.Loi("Cuộc thi chưa có câu hỏi.");

        // Bốc ngẫu nhiên câu hỏi: ORDER BY NEWID() trên SQL Server
        var dsMaCauHoi = await _db.CauHois
            .Where(c => c.MaCuocThi == maCuocThi)
            .OrderBy(c => Guid.NewGuid())
            .Take(cuocThi.SoCauHoi)
            .Select(c => c.MaCauHoi)
            .ToListAsync();

        var luotThi = new LuotThi
        {
            MaCuocThi = maCuocThi,
            UserId = userId,
            ThoiGianBatDau = DateTime.Now,
            TongSoCau = dsMaCauHoi.Count
        };
        for (var i = 0; i < dsMaCauHoi.Count; i++)
        {
            luotThi.ChiTietLuotThis.Add(new ChiTietLuotThi { MaCauHoi = dsMaCauHoi[i], ThuTu = i + 1 });
        }

        _db.LuotThis.Add(luotThi);
        await _db.SaveChangesAsync();
        return KetQuaXuLy.ThanhCongVoi("Bắt đầu làm bài.", luotThi.MaLuotThi);
    }

    public async Task<KetQuaXuLy> NopBaiAsync(int maLuotThi, string userId, IDictionary<int, string?> traLoi)
    {
        var luotThi = await _db.LuotThis
            .Include(l => l.CuocThi)
            .Include(l => l.ChiTietLuotThis).ThenInclude(ct => ct.CauHoi)
            .FirstOrDefaultAsync(l => l.MaLuotThi == maLuotThi && l.UserId == userId);

        if (luotThi == null) return KetQuaXuLy.Loi("Không tìm thấy lượt thi.");
        if (luotThi.DaNop) return KetQuaXuLy.ThanhCongVoi("Bài thi đã được nộp trước đó.", luotThi.MaLuotThi);

        // Nộp quá hạn: chỉ chấm các câu đã lưu trước đó, bỏ qua dữ liệu gửi lên
        var quaGio = DateTime.Now > ThoiDiemHetGio(luotThi).Add(ThoiGianAnHan);
        await ChamDiemAsync(luotThi, quaGio ? new Dictionary<int, string?>() : traLoi);

        var thongBao = quaGio
            ? "Đã quá thời gian làm bài, hệ thống tự động chấm các câu đã lưu."
            : $"Nộp bài thành công. Bạn đạt {luotThi.Diem:0.##} điểm.";
        return KetQuaXuLy.ThanhCongVoi(thongBao, luotThi.MaLuotThi);
    }

    private async Task ChamDiemAsync(LuotThi luotThi, IDictionary<int, string?> traLoi)
    {
        if (!_db.Entry(luotThi).Collection(l => l.ChiTietLuotThis).IsLoaded)
            await _db.Entry(luotThi).Collection(l => l.ChiTietLuotThis).Query().Include(ct => ct.CauHoi).LoadAsync();

        var soCauDung = 0;
        foreach (var chiTiet in luotThi.ChiTietLuotThis)
        {
            if (traLoi.TryGetValue(chiTiet.MaCauHoi, out var dapAn) && !string.IsNullOrEmpty(dapAn))
            {
                dapAn = dapAn.Trim().ToUpperInvariant();
                chiTiet.DapAnChon = "ABCD".Contains(dapAn) && dapAn.Length == 1 ? dapAn : null;
            }
            if (chiTiet.CauHoi != null && chiTiet.DapAnChon == chiTiet.CauHoi.DapAnDung) soCauDung++;
        }

        luotThi.SoCauDung = soCauDung;
        luotThi.TongSoCau = luotThi.ChiTietLuotThis.Count;
        luotThi.Diem = luotThi.TongSoCau == 0 ? 0 : Math.Round(10m * soCauDung / luotThi.TongSoCau, 2);
        luotThi.ThoiGianNop = DateTime.Now;
        luotThi.DaNop = true;
        await _db.SaveChangesAsync();
    }
}
