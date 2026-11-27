using KhongGianVanHoaHCM.Models;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Data;

/// <summary>
/// DbContext của hệ thống, kế thừa IdentityDbContext để dùng chung CSDL với ASP.NET Core Identity.
/// </summary>
public class KGVHDbContext : IdentityDbContext<ApplicationUser>
{
    public KGVHDbContext(DbContextOptions<KGVHDbContext> options) : base(options)
    {
    }

    public DbSet<ChuyenMuc> ChuyenMucs => Set<ChuyenMuc>();
    public DbSet<BaiViet> BaiViets => Set<BaiViet>();
    public DbSet<BinhLuan> BinhLuans => Set<BinhLuan>();
    public DbSet<TuLieu> TuLieus => Set<TuLieu>();
    public DbSet<HinhAnh> HinhAnhs => Set<HinhAnh>();
    public DbSet<Video> Videos => Set<Video>();
    public DbSet<SuKien> SuKiens => Set<SuKien>();
    public DbSet<CuocThi> CuocThis => Set<CuocThi>();
    public DbSet<CauHoi> CauHois => Set<CauHoi>();
    public DbSet<LuotThi> LuotThis => Set<LuotThi>();
    public DbSet<ChiTietLuotThi> ChiTietLuotThis => Set<ChiTietLuotThi>();
    public DbSet<DangKyLamTheo> DangKyLamTheos => Set<DangKyLamTheo>();
    public DbSet<SoCamTuong> SoCamTuongs => Set<SoCamTuong>();

    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ChuyenMuc>(e =>
        {
            e.ToTable("ChuyenMuc");
            e.HasIndex(x => x.TenChuyenMuc).IsUnique();
        });

        builder.Entity<BaiViet>(e =>
        {
            e.ToTable("BaiViet");
            e.Property(x => x.NoiDung).HasColumnType("nvarchar(max)");
            e.HasIndex(x => x.NgayDang);
            e.HasOne(x => x.ChuyenMuc)
             .WithMany(c => c.BaiViets)
             .HasForeignKey(x => x.MaChuyenMuc)
             .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<BinhLuan>(e =>
        {
            e.ToTable("BinhLuan");
            e.HasOne(x => x.BaiViet)
             .WithMany(b => b.BinhLuans)
             .HasForeignKey(x => x.MaBaiViet)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.User)
             .WithMany(u => u.BinhLuans)
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<TuLieu>(e =>
        {
            e.ToTable("TuLieu");
            e.Property(x => x.Loai).HasConversion<int>();
        });

        builder.Entity<HinhAnh>().ToTable("HinhAnh");
        builder.Entity<Video>().ToTable("Video");

        builder.Entity<SuKien>(e =>
        {
            e.ToTable("SuKien");
            e.HasIndex(x => new { x.Nam, x.ThuTu });
        });

        builder.Entity<CuocThi>().ToTable("CuocThi");

        builder.Entity<CauHoi>(e =>
        {
            e.ToTable("CauHoi");
            e.Property(x => x.DapAnDung).IsFixedLength();
            e.HasOne(x => x.CuocThi)
             .WithMany(c => c.CauHois)
             .HasForeignKey(x => x.MaCuocThi)
             .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<LuotThi>(e =>
        {
            e.ToTable("LuotThi");
            // Không cho xóa cuộc thi đã có người thi (tránh nhiều đường cascade trên SQL Server)
            e.HasOne(x => x.CuocThi)
             .WithMany(c => c.LuotThis)
             .HasForeignKey(x => x.MaCuocThi)
             .OnDelete(DeleteBehavior.Restrict);
            e.HasOne(x => x.User)
             .WithMany(u => u.LuotThis)
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<ChiTietLuotThi>(e =>
        {
            e.ToTable("ChiTietLuotThi");
            e.HasKey(x => new { x.MaLuotThi, x.MaCauHoi });
            e.Property(x => x.DapAnChon).IsFixedLength();
            e.HasOne(x => x.LuotThi)
             .WithMany(l => l.ChiTietLuotThis)
             .HasForeignKey(x => x.MaLuotThi)
             .OnDelete(DeleteBehavior.Cascade);
            e.HasOne(x => x.CauHoi)
             .WithMany(c => c.ChiTietLuotThis)
             .HasForeignKey(x => x.MaCauHoi)
             .OnDelete(DeleteBehavior.Restrict);
        });

        builder.Entity<DangKyLamTheo>(e =>
        {
            e.ToTable("DangKyLamTheo");
            e.Property(x => x.TrangThai).HasConversion<int>();
            e.HasOne(x => x.User)
             .WithMany(u => u.DangKyLamTheos)
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });

        builder.Entity<SoCamTuong>(e =>
        {
            e.ToTable("SoCamTuong");
            e.HasOne(x => x.User)
             .WithMany(u => u.SoCamTuongs)
             .HasForeignKey(x => x.UserId)
             .OnDelete(DeleteBehavior.Cascade);
        });
    }
}
