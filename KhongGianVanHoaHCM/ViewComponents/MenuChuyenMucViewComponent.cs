using KhongGianVanHoaHCM.Data;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.ViewComponents;

/// <summary>ViewComponent hiển thị menu chuyên mục bài viết trên thanh điều hướng.</summary>
public class MenuChuyenMucViewComponent : ViewComponent
{
    private readonly KGVHDbContext _db;

    public MenuChuyenMucViewComponent(KGVHDbContext db)
    {
        _db = db;
    }

    public async Task<IViewComponentResult> InvokeAsync()
    {
        var ds = await _db.ChuyenMucs.AsNoTracking()
            .Where(c => c.HienThi)
            .OrderBy(c => c.ThuTu)
            .ToListAsync();
        return View(ds);
    }
}
