using KhongGianVanHoaHCM.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Controllers;

/// <summary>Biên niên sự kiện cuộc đời, sự nghiệp Chủ tịch Hồ Chí Minh (dạng dòng thời gian).</summary>
public class BienNienController : Controller
{
    private readonly KGVHDbContext _db;

    public BienNienController(KGVHDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index()
    {
        var suKiens = await _db.SuKiens.AsNoTracking()
            .OrderBy(s => s.Nam).ThenBy(s => s.ThuTu)
            .ToListAsync();
        return View(suKiens);
    }
}
