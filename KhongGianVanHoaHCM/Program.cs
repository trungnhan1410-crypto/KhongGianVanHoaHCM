using System.Globalization;
using KhongGianVanHoaHCM.Data;
using KhongGianVanHoaHCM.Models;
using KhongGianVanHoaHCM.Services;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Localization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

// ===== 1. Cơ sở dữ liệu (Entity Framework Core + SQL Server) =====
var chuoiKetNoi = builder.Configuration.GetConnectionString("KGVHConnection")
    ?? throw new InvalidOperationException("Không tìm thấy chuỗi kết nối 'KGVHConnection' trong appsettings.json.");
builder.Services.AddDbContext<KGVHDbContext>(options => options.UseSqlServer(chuoiKetNoi));

// ===== 2. Xác thực và phân quyền (ASP.NET Core Identity, Role-based) =====
builder.Services.AddIdentity<ApplicationUser, IdentityRole>(options =>
    {
        options.Password.RequiredLength = 6;
        options.Password.RequireDigit = true;
        options.Password.RequireLowercase = true;
        options.Password.RequireUppercase = false;
        options.Password.RequireNonAlphanumeric = false;
        options.User.RequireUniqueEmail = true;
        options.Lockout.MaxFailedAccessAttempts = 5;
        options.Lockout.DefaultLockoutTimeSpan = TimeSpan.FromMinutes(5);
        options.SignIn.RequireConfirmedAccount = false;
    })
    .AddEntityFrameworkStores<KGVHDbContext>()
    .AddDefaultTokenProviders()
    .AddClaimsPrincipalFactory<KGVHClaimsPrincipalFactory>();

builder.Services.ConfigureApplicationCookie(options =>
{
    options.LoginPath = "/TaiKhoan/DangNhap";
    options.LogoutPath = "/TaiKhoan/DangXuat";
    options.AccessDeniedPath = "/TaiKhoan/TuChoiTruyCap";
    options.ExpireTimeSpan = TimeSpan.FromHours(8);
    options.SlidingExpiration = true;
    options.Cookie.HttpOnly = true;
});

// ===== 3. MVC: tự động kiểm tra Anti-Forgery Token cho mọi request POST =====
builder.Services.AddControllersWithViews(options =>
{
    options.Filters.Add(new AutoValidateAntiforgeryTokenAttribute());
    options.SuppressImplicitRequiredAttributeForNonNullableReferenceTypes = true;
});

// Cho phép tải tệp PDF dung lượng lớn (tối đa 50 MB)
builder.Services.Configure<Microsoft.AspNetCore.Http.Features.FormOptions>(o => o.MultipartBodyLengthLimit = 60 * 1024 * 1024);

// ===== 4. Đăng ký các service nghiệp vụ (Dependency Injection) =====
builder.Services.AddScoped<ITepTinService, TepTinService>();
builder.Services.AddScoped<ICuocThiService, CuocThiService>();

var app = builder.Build();

// ===== 5. Pipeline xử lý request =====
if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Home/Error");
    app.UseHsts();
}

var vanHoaViet = new CultureInfo("vi-VN");
app.UseRequestLocalization(new RequestLocalizationOptions
{
    DefaultRequestCulture = new RequestCulture(vanHoaViet),
    SupportedCultures = new[] { vanHoaViet },
    SupportedUICultures = new[] { vanHoaViet }
});

app.UseHttpsRedirection();
app.UseStaticFiles();
app.UseStatusCodePagesWithReExecute("/Home/LoiTrang", "?ma={0}");
app.UseRouting();
app.UseAuthentication();
app.UseAuthorization();

app.MapControllerRoute(
    name: "areas",
    pattern: "{area:exists}/{controller=Dashboard}/{action=Index}/{id?}");

app.MapControllerRoute(
    name: "default",
    pattern: "{controller=Home}/{action=Index}/{id?}");

// ===== 6. Khởi tạo CSDL và dữ liệu mẫu =====
await DbSeeder.KhoiTaoAsync(app.Services);

app.Run();
