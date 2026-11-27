using KhongGianVanHoaHCM.Helpers;
using KhongGianVanHoaHCM.Models;
using Microsoft.AspNetCore.Identity;
using Microsoft.EntityFrameworkCore;

namespace KhongGianVanHoaHCM.Data;

/// <summary>
/// Khởi tạo cơ sở dữ liệu, vai trò, tài khoản mặc định và dữ liệu mẫu ở lần chạy đầu tiên.
/// </summary>
public static class DbSeeder
{
    public static async Task KhoiTaoAsync(IServiceProvider services)
    {
        using var scope = services.CreateScope();
        var sp = scope.ServiceProvider;
        var db = sp.GetRequiredService<KGVHDbContext>();
        var userManager = sp.GetRequiredService<UserManager<ApplicationUser>>();
        var roleManager = sp.GetRequiredService<RoleManager<IdentityRole>>();
        var config = sp.GetRequiredService<IConfiguration>();
        var env = sp.GetRequiredService<IWebHostEnvironment>();
        var logger = sp.GetRequiredService<ILoggerFactory>().CreateLogger("DbSeeder");

        // Nếu dự án đã có Migration thì áp dụng Migration, ngược lại tạo CSDL trực tiếp từ mô hình (Code First)
        if (db.Database.GetMigrations().Any())
            await db.Database.MigrateAsync();
        else
            await db.Database.EnsureCreatedAsync();

        foreach (var vaiTro in VaiTro.TatCa)
        {
            if (!await roleManager.RoleExistsAsync(vaiTro))
                await roleManager.CreateAsync(new IdentityRole(vaiTro));
        }

        var admin = await TaoTaiKhoanAsync(userManager, logger,
            config["TaiKhoanMacDinh:AdminEmail"] ?? "admin@kgvhhcm.local",
            config["TaiKhoanMacDinh:AdminMatKhau"] ?? "Admin@123",
            "Quản trị viên", "Đoàn Thanh niên – Hội Sinh viên", "Cán bộ – Viên chức", VaiTro.Admin);

        var thanhVien = await TaoTaiKhoanAsync(userManager, logger,
            config["TaiKhoanMacDinh:ThanhVienEmail"] ?? "thanhvien@kgvhhcm.local",
            config["TaiKhoanMacDinh:ThanhVienMatKhau"] ?? "ThanhVien@123",
            "Thành viên Demo", "Khoa Công nghệ Thông tin", "Sinh viên", VaiTro.ThanhVien);

        // Video tư liệu từ các kênh chính thống (VTV24, VNAMedia, THVL) – thêm nếu bảng còn trống
        if (!await db.Videos.AnyAsync())
        {
            db.Videos.AddRange(
                new Video { TieuDe = "Hành trình ra đi tìm đường cứu nước của Bác Hồ", LienKetYoutube = "https://www.youtube.com/watch?v=MaUMTKuHFrI", MoTa = "Chương trình \"Người là Hồ Chí Minh\". Nguồn: VTV24.", NgayDang = DateTime.Now.AddDays(-12) },
                new Video { TieuDe = "Tròn 113 năm ngày Chủ tịch Hồ Chí Minh ra đi tìm đường cứu nước", LienKetYoutube = "https://www.youtube.com/watch?v=eH7ePyAVURM", MoTa = "Nguồn: VTV24.", NgayDang = DateTime.Now.AddDays(-11) },
                new Video { TieuDe = "Ký ức hào hùng ngày Quốc khánh 2/9/1945", LienKetYoutube = "https://www.youtube.com/watch?v=t64U1YhgHbo", MoTa = "Nguồn: VTV24.", NgayDang = DateTime.Now.AddDays(-10) },
                new Video { TieuDe = "Bác Hồ ở Thái Lan", LienKetYoutube = "https://www.youtube.com/watch?v=lkE_MBEsEzw", MoTa = "Nguồn: VNAMedia – Thông tấn xã Việt Nam.", NgayDang = DateTime.Now.AddDays(-9) },
                new Video { TieuDe = "Đền thờ Chủ tịch Hồ Chí Minh – Công trình của trái tim", LienKetYoutube = "https://www.youtube.com/watch?v=fK1ySGUuZ6o", MoTa = "Phóng sự về Đền thờ Bác Hồ ở Long Đức, Trà Vinh. Nguồn: THVL 24News.", NgayDang = DateTime.Now.AddDays(-8) },
                new Video { TieuDe = "Chủ tịch nước dâng hương Đền thờ Chủ tịch Hồ Chí Minh ở Trà Vinh", LienKetYoutube = "https://www.youtube.com/watch?v=xXYxzetuUiQ", MoTa = "Nguồn: VNews – VNAMedia.", NgayDang = DateTime.Now.AddDays(-7) }
            );
            await db.SaveChangesAsync();
        }

        if (await db.ChuyenMucs.AnyAsync()) return; // Đã có dữ liệu mẫu

        // ===== 1. Chuyên mục =====
        var cmTieuSu = new ChuyenMuc { TenChuyenMuc = "Tiểu sử – Sự nghiệp", ThuTu = 1, MoTa = "Cuộc đời và sự nghiệp cách mạng của Chủ tịch Hồ Chí Minh." };
        var cmTuTuong = new ChuyenMuc { TenChuyenMuc = "Tư tưởng Hồ Chí Minh", ThuTu = 2, MoTa = "Những nội dung cơ bản của tư tưởng Hồ Chí Minh." };
        var cmDaoDuc = new ChuyenMuc { TenChuyenMuc = "Đạo đức – Phong cách", ThuTu = 3, MoTa = "Tấm gương đạo đức và phong cách Hồ Chí Minh." };
        var cmTraVinh = new ChuyenMuc { TenChuyenMuc = "Bác Hồ với Trà Vinh", ThuTu = 4, MoTa = "Tình cảm của nhân dân Trà Vinh với Bác." };
        var cmLamTheo = new ChuyenMuc { TenChuyenMuc = "Học tập và làm theo", ThuTu = 5, MoTa = "Học tập và làm theo tư tưởng, đạo đức, phong cách Hồ Chí Minh." };
        var cmTinTuc = new ChuyenMuc { TenChuyenMuc = "Tin hoạt động", ThuTu = 6, MoTa = "Tin tức hoạt động tại Không gian văn hóa Hồ Chí Minh." };
        db.ChuyenMucs.AddRange(cmTieuSu, cmTuTuong, cmDaoDuc, cmTraVinh, cmLamTheo, cmTinTuc);

        // ===== 2. Bài viết =====
        var nguoiDang = admin?.HoTen ?? "Quản trị viên";
        var baiViets = new List<BaiViet>
        {
            new()
            {
                ChuyenMuc = cmTieuSu, NoiBat = true, NguoiDang = nguoiDang, NgayDang = DateTime.Now.AddDays(-20), LuotXem = 152,
                TieuDe = "Tóm tắt tiểu sử Chủ tịch Hồ Chí Minh (1890 – 1969)",
                TomTat = "Những mốc chính trong cuộc đời của Chủ tịch Hồ Chí Minh – anh hùng giải phóng dân tộc, nhà văn hóa kiệt xuất của Việt Nam.",
                NguonTrich = "Tổng hợp từ tư liệu của Bảo tàng Hồ Chí Minh",
                NoiDung = """
                <p>Chủ tịch Hồ Chí Minh, lúc nhỏ tên là Nguyễn Sinh Cung, sinh ngày 19 tháng 5 năm 1890 tại quê ngoại làng Hoàng Trù, xã Kim Liên, huyện Nam Đàn, tỉnh Nghệ An, trong một gia đình nhà nho yêu nước. Khi đi học, Người mang tên Nguyễn Tất Thành.</p>
                <p>Ngày 5 tháng 6 năm 1911, từ bến cảng Nhà Rồng (Sài Gòn), Người ra đi tìm đường cứu nước. Năm 1919, với tên Nguyễn Ái Quốc, Người gửi tới Hội nghị Versailles bản Yêu sách của nhân dân An Nam. Năm 1920, sau khi đọc luận cương của V.I. Lênin về vấn đề dân tộc và thuộc địa, Người tham gia sáng lập Đảng Cộng sản Pháp tại Đại hội Tours.</p>
                <p>Năm 1925, Người thành lập Hội Việt Nam Cách mạng Thanh niên. Ngày 3 tháng 2 năm 1930, Người chủ trì hội nghị hợp nhất các tổ chức cộng sản, thành lập Đảng Cộng sản Việt Nam. Đầu năm 1941, sau 30 năm hoạt động ở nước ngoài, Người trở về Tổ quốc trực tiếp lãnh đạo cách mạng.</p>
                <p>Ngày 2 tháng 9 năm 1945, tại Quảng trường Ba Đình, Người đọc Tuyên ngôn Độc lập khai sinh nước Việt Nam Dân chủ Cộng hòa. Người lãnh đạo nhân dân tiến hành hai cuộc kháng chiến chống thực dân Pháp và đế quốc Mỹ, xây dựng chủ nghĩa xã hội ở miền Bắc.</p>
                <p>Chủ tịch Hồ Chí Minh từ trần ngày 2 tháng 9 năm 1969 tại Hà Nội, hưởng thọ 79 tuổi. Năm 1987, Đại hội đồng UNESCO đã ra nghị quyết tôn vinh Người là Anh hùng giải phóng dân tộc, nhà văn hóa kiệt xuất của Việt Nam.</p>
                """
            },
            new()
            {
                ChuyenMuc = cmTieuSu, NguoiDang = nguoiDang, NgayDang = DateTime.Now.AddDays(-18), LuotXem = 97,
                TieuDe = "Hành trình 30 năm tìm đường cứu nước (1911 – 1941)",
                TomTat = "Ba mươi năm bôn ba qua nhiều châu lục, Nguyễn Ái Quốc đã tìm ra con đường giải phóng dân tộc cho cách mạng Việt Nam.",
                NguonTrich = "Tổng hợp",
                NoiDung = """
                <p>Rời Tổ quốc năm 1911 trên con tàu Amiral Latouche-Tréville với tên gọi Văn Ba, người thanh niên Nguyễn Tất Thành làm nhiều nghề để sinh sống, đi qua nhiều nước ở châu Âu, châu Phi, châu Mỹ. Qua thực tiễn, Người nhận thấy nhân dân lao động ở các nước thuộc địa đều chung cảnh ngộ bị áp bức.</p>
                <p>Thời gian hoạt động tại Pháp, Người tham gia phong trào công nhân, viết báo, xuất bản tờ Le Paria và tác phẩm Bản án chế độ thực dân Pháp (1925). Năm 1923, Người sang Liên Xô học tập, làm việc tại Quốc tế Cộng sản.</p>
                <p>Năm 1924 – 1927, tại Quảng Châu (Trung Quốc), Người mở các lớp huấn luyện cán bộ; các bài giảng được tập hợp thành tác phẩm Đường Kách mệnh (1927). Ngày 28 tháng 1 năm 1941, Người về nước, đặt cơ quan lãnh đạo tại Pác Bó (Cao Bằng), chuẩn bị cho Tổng khởi nghĩa giành chính quyền.</p>
                """
            },
            new()
            {
                ChuyenMuc = cmTuTuong, NoiBat = true, NguoiDang = nguoiDang, NgayDang = DateTime.Now.AddDays(-15), LuotXem = 84,
                TieuDe = "Tư tưởng Hồ Chí Minh về độc lập dân tộc",
                TomTat = "Độc lập, tự do là khát vọng cháy bỏng và là nội dung cốt lõi xuyên suốt trong tư tưởng Hồ Chí Minh.",
                NguonTrich = "Giáo trình Tư tưởng Hồ Chí Minh (tổng hợp)",
                NoiDung = """
                <p>Trong tư tưởng Hồ Chí Minh, độc lập dân tộc là quyền thiêng liêng, bất khả xâm phạm của mọi dân tộc. Độc lập phải là độc lập thật sự, hoàn toàn, gắn với quyền tự quyết về chính trị, kinh tế, quân sự, ngoại giao và toàn vẹn lãnh thổ.</p>
                <p>Người khẳng định độc lập dân tộc phải gắn liền với tự do, cơm no, áo ấm và hạnh phúc của nhân dân. Tư tưởng ấy được kết tinh trong chân lý được Người nêu năm 1966: không có gì quý hơn độc lập, tự do.</p>
                <p>Đối với sinh viên hôm nay, học tập tư tưởng Hồ Chí Minh về độc lập dân tộc là nền tảng để bồi dưỡng lòng yêu nước, ý thức trách nhiệm xây dựng và bảo vệ Tổ quốc.</p>
                """
            },
            new()
            {
                ChuyenMuc = cmTuTuong, NguoiDang = nguoiDang, NgayDang = DateTime.Now.AddDays(-12), LuotXem = 63,
                TieuDe = "Bác Hồ với công tác giáo dục và thế hệ trẻ",
                TomTat = "Bác luôn đặt niềm tin vào thế hệ trẻ và coi giáo dục là sự nghiệp trồng người lâu dài.",
                NguonTrich = "Tổng hợp",
                NoiDung = """
                <p>Ngay sau khi nước Việt Nam Dân chủ Cộng hòa ra đời, trong Thư gửi học sinh nhân ngày khai trường tháng 9 năm 1945, Bác đã gửi gắm kỳ vọng vào thế hệ trẻ: tương lai của non sông Việt Nam phụ thuộc phần lớn vào công học tập của các em.</p>
                <p>Bác coi thanh niên là người chủ tương lai của nước nhà, là lực lượng xung kích trong mọi nhiệm vụ. Người căn dặn thanh niên phải có lý tưởng, có đạo đức cách mạng, vừa hồng vừa chuyên, rèn luyện ý chí vượt khó.</p>
                <p>Tư tưởng ấy là kim chỉ nam để sinh viên Đại học Trà Vinh không ngừng học tập, nghiên cứu, rèn luyện, tham gia tích cực các phong trào tình nguyện vì cộng đồng.</p>
                """
            },
            new()
            {
                ChuyenMuc = cmDaoDuc, NoiBat = true, NguoiDang = nguoiDang, NgayDang = DateTime.Now.AddDays(-10), LuotXem = 110,
                TieuDe = "Phong cách sống giản dị của Chủ tịch Hồ Chí Minh",
                TomTat = "Ngôi nhà sàn đơn sơ, bữa cơm đạm bạc, bộ quần áo kaki và đôi dép cao su đã trở thành biểu tượng của lối sống giản dị.",
                NguonTrich = "Khu di tích Chủ tịch Hồ Chí Minh tại Phủ Chủ tịch (tổng hợp)",
                NoiDung = """
                <p>Dù ở cương vị Chủ tịch nước, Bác Hồ vẫn sống trong ngôi nhà sàn gỗ nhỏ đơn sơ bên ao cá trong khuôn viên Phủ Chủ tịch. Đồ dùng của Bác ít ỏi, chỉ những vật dụng thiết yếu cho làm việc và sinh hoạt.</p>
                <p>Bữa ăn của Bác đạm bạc với những món quê hương. Bác mặc bộ quần áo kaki giản dị, đi đôi dép cao su đã theo Người qua nhiều năm kháng chiến. Sự giản dị ấy xuất phát từ lối sống vì dân, gần dân, không xa hoa lãng phí.</p>
                <p>Học tập phong cách sống giản dị của Bác, mỗi sinh viên có thể bắt đầu từ việc sống tiết kiệm, khiêm tốn, chân thành, biết chia sẻ với bạn bè và cộng đồng.</p>
                """
            },
            new()
            {
                ChuyenMuc = cmDaoDuc, NguoiDang = nguoiDang, NgayDang = DateTime.Now.AddDays(-8), LuotXem = 58,
                TieuDe = "Cần, kiệm, liêm, chính, chí công vô tư",
                TomTat = "Những phẩm chất cốt lõi của đạo đức cách mạng theo tư tưởng Hồ Chí Minh.",
                NguonTrich = "Tổng hợp",
                NoiDung = """
                <p>Theo Chủ tịch Hồ Chí Minh, cần là siêng năng, chăm chỉ, cố gắng dẻo dai; kiệm là tiết kiệm thời gian, công sức, của cải; liêm là trong sạch, không tham lam; chính là thẳng thắn, đứng đắn. Chí công vô tư là đặt lợi ích chung lên trên lợi ích riêng.</p>
                <p>Người coi đạo đức là gốc của người cách mạng; có tài mà không có đức là người vô dụng, có đức mà không có tài thì làm việc gì cũng khó. Đạo đức không phải tự nhiên mà có, mà phải được rèn luyện bền bỉ hằng ngày.</p>
                """
            },
            new()
            {
                ChuyenMuc = cmTraVinh, NoiBat = true, NguoiDang = nguoiDang, NgayDang = DateTime.Now.AddDays(-6), LuotXem = 131,
                TieuDe = "Đền thờ Bác Hồ ở Long Đức – tấm lòng của nhân dân Trà Vinh",
                TomTat = "Ngôi đền tre lá được dựng giữa vùng chiến sự ngay sau khi Bác qua đời, được nhân dân bảo vệ suốt những năm kháng chiến.",
                NguonTrich = "Báo Nhân Dân – \"Đền thờ Bác Hồ ở tỉnh Trà Vinh\"",
                NoiDung = """
                <p>Đền thờ Chủ tịch Hồ Chí Minh tọa lạc tại ấp Vĩnh Hội, xã Long Đức, cách trung tâm Trà Vinh khoảng 5 km. Ngay sau khi Bác qua đời, trong lúc cuộc kháng chiến chống Mỹ đang diễn ra ác liệt, quân và dân Long Đức đã dựng ngôi đền bằng tre lá, diện tích khoảng 16 m², cách đồn địch chưa đầy 500 m.</p>
                <p>Trong những năm chiến tranh, đền nhiều lần bị càn quét, bắn phá; nhiều chiến sĩ và người dân đã hy sinh để bảo vệ đền. Sau ngày miền Nam hoàn toàn giải phóng, đền được trùng tu, phục chế theo nguyên trạng tre lá ban đầu tại đúng vị trí cũ.</p>
                <p>Năm 1989, đền được xếp hạng Di tích lịch sử – văn hóa cấp quốc gia. Ngày nay, khu di tích rộng hơn 4 ha là địa chỉ đỏ giáo dục truyền thống, nơi sinh viên Đại học Trà Vinh thường xuyên tổ chức các hoạt động về nguồn.</p>
                """
            },
            new()
            {
                ChuyenMuc = cmLamTheo, NguoiDang = nguoiDang, NgayDang = DateTime.Now.AddDays(-4), LuotXem = 45,
                TieuDe = "Chỉ thị 05-CT/TW và yêu cầu học tập, làm theo đối với sinh viên",
                TomTat = "Học tập và làm theo Bác phải thiết thực, gắn với nhiệm vụ học tập, rèn luyện của mỗi sinh viên.",
                NguonTrich = "Chỉ thị 05-CT/TW ngày 15/5/2016 của Bộ Chính trị",
                NoiDung = """
                <p>Ngày 15 tháng 5 năm 2016, Bộ Chính trị ban hành Chỉ thị số 05-CT/TW về đẩy mạnh học tập và làm theo tư tưởng, đạo đức, phong cách Hồ Chí Minh. Ngày 18 tháng 5 năm 2021, Bộ Chính trị ban hành Kết luận số 01-KL/TW về tiếp tục thực hiện Chỉ thị 05.</p>
                <p>Đối với sinh viên, việc học tập và làm theo Bác được cụ thể hóa bằng những việc làm thiết thực: chăm chỉ học tập, trung thực trong thi cử, rèn luyện kỹ năng, tham gia tình nguyện, sống có trách nhiệm với gia đình và xã hội.</p>
                <p>Trên website Không gian văn hóa Hồ Chí Minh, mỗi thành viên có thể đăng ký nội dung làm theo trong năm học, cập nhật kết quả thực hiện để đơn vị theo dõi, đánh giá.</p>
                """
            },
            new()
            {
                ChuyenMuc = cmTinTuc, NguoiDang = nguoiDang, NgayDang = DateTime.Now.AddDays(-1), LuotXem = 30,
                TieuDe = "Giới thiệu Không gian văn hóa Hồ Chí Minh trực tuyến",
                TomTat = "Không gian số giúp sinh viên, giảng viên tìm hiểu về Bác mọi lúc, mọi nơi.",
                NguonTrich = null,
                NoiDung = """
                <p>Không gian văn hóa Hồ Chí Minh trực tuyến là phiên bản số của không gian văn hóa Hồ Chí Minh tại Đại học Trà Vinh, gồm các chuyên mục bài viết, biên niên sự kiện, tủ sách điện tử, thư viện ảnh và video tư liệu.</p>
                <p>Thành viên đăng nhập có thể đọc tư liệu PDF trực tuyến, tham gia cuộc thi trắc nghiệm tìm hiểu về Bác, đăng ký nội dung học tập và làm theo, viết cảm tưởng và bình luận bài viết.</p>
                """
            }
        };
        db.BaiViets.AddRange(baiViets);

        // ===== 3. Biên niên sự kiện =====
        db.SuKiens.AddRange(
            new SuKien { Nam = 1890, ThuTu = 1, ThoiGian = "19/5/1890", TieuDe = "Ngày sinh", MoTa = "Sinh tại quê ngoại làng Hoàng Trù, xã Kim Liên, huyện Nam Đàn, tỉnh Nghệ An; tên lúc nhỏ là Nguyễn Sinh Cung." },
            new SuKien { Nam = 1911, ThuTu = 1, ThoiGian = "5/6/1911", TieuDe = "Ra đi tìm đường cứu nước", MoTa = "Từ bến cảng Nhà Rồng (Sài Gòn), Người lên tàu Amiral Latouche-Tréville ra đi tìm đường cứu nước." },
            new SuKien { Nam = 1919, ThuTu = 1, ThoiGian = "18/6/1919", TieuDe = "Yêu sách của nhân dân An Nam", MoTa = "Ký tên Nguyễn Ái Quốc, gửi bản Yêu sách của nhân dân An Nam tới Hội nghị Versailles." },
            new SuKien { Nam = 1920, ThuTu = 1, ThoiGian = "12/1920", TieuDe = "Tham gia sáng lập Đảng Cộng sản Pháp", MoTa = "Tại Đại hội Tours, Người bỏ phiếu tán thành Quốc tế III, trở thành một trong những người sáng lập Đảng Cộng sản Pháp." },
            new SuKien { Nam = 1925, ThuTu = 1, ThoiGian = "6/1925", TieuDe = "Thành lập Hội Việt Nam Cách mạng Thanh niên", MoTa = "Tại Quảng Châu (Trung Quốc), Người thành lập Hội Việt Nam Cách mạng Thanh niên, chuẩn bị cho sự ra đời của Đảng." },
            new SuKien { Nam = 1930, ThuTu = 1, ThoiGian = "3/2/1930", TieuDe = "Thành lập Đảng Cộng sản Việt Nam", MoTa = "Chủ trì hội nghị hợp nhất các tổ chức cộng sản, thành lập Đảng Cộng sản Việt Nam." },
            new SuKien { Nam = 1941, ThuTu = 1, ThoiGian = "28/1/1941", TieuDe = "Trở về Tổ quốc", MoTa = "Sau 30 năm hoạt động ở nước ngoài, Người về nước, đặt cơ quan lãnh đạo tại Pác Bó (Cao Bằng); tháng 5/1941 thành lập Mặt trận Việt Minh." },
            new SuKien { Nam = 1945, ThuTu = 1, ThoiGian = "2/9/1945", TieuDe = "Tuyên ngôn Độc lập", MoTa = "Tại Quảng trường Ba Đình, Người đọc Tuyên ngôn Độc lập khai sinh nước Việt Nam Dân chủ Cộng hòa." },
            new SuKien { Nam = 1946, ThuTu = 1, ThoiGian = "19/12/1946", TieuDe = "Lời kêu gọi toàn quốc kháng chiến", MoTa = "Người ra Lời kêu gọi toàn quốc kháng chiến chống thực dân Pháp." },
            new SuKien { Nam = 1951, ThuTu = 1, ThoiGian = "2/1951", TieuDe = "Chủ tịch Đảng", MoTa = "Tại Đại hội đại biểu toàn quốc lần thứ II của Đảng, Người được bầu làm Chủ tịch Đảng." },
            new SuKien { Nam = 1966, ThuTu = 1, ThoiGian = "17/7/1966", TieuDe = "Không có gì quý hơn độc lập, tự do", MoTa = "Người ra Lời kêu gọi đồng bào và chiến sĩ cả nước, khẳng định chân lý \"Không có gì quý hơn độc lập, tự do\"." },
            new SuKien { Nam = 1969, ThuTu = 1, ThoiGian = "2/9/1969", TieuDe = "Người đi xa", MoTa = "Chủ tịch Hồ Chí Minh từ trần tại Hà Nội, hưởng thọ 79 tuổi, để lại bản Di chúc thiêng liêng." },
            new SuKien { Nam = 1970, ThuTu = 1, ThoiGian = "1970", TieuDe = "Đền thờ Bác ở Long Đức (Trà Vinh)", MoTa = "Nhân dân Long Đức dựng đền thờ Bác bằng tre lá giữa vùng chiến sự và kiên cường bảo vệ đền đến ngày giải phóng." },
            new SuKien { Nam = 1987, ThuTu = 1, ThoiGian = "1987", TieuDe = "UNESCO tôn vinh", MoTa = "Đại hội đồng UNESCO ra nghị quyết tôn vinh Chủ tịch Hồ Chí Minh là Anh hùng giải phóng dân tộc, nhà văn hóa kiệt xuất của Việt Nam." },
            new SuKien { Nam = 2016, ThuTu = 1, ThoiGian = "15/5/2016", TieuDe = "Chỉ thị 05-CT/TW", MoTa = "Bộ Chính trị ban hành Chỉ thị 05-CT/TW về đẩy mạnh học tập và làm theo tư tưởng, đạo đức, phong cách Hồ Chí Minh." }
        );

        // ===== 4. Tủ sách điện tử =====
        var tuLieus = new List<TuLieu>
        {
            new() { TenTuLieu = "Hồ Chí Minh Toàn tập (15 tập)", TacGia = "Hồ Chí Minh", NhaXuatBan = "NXB Chính trị quốc gia Sự thật", NamXuatBan = 2011, Loai = LoaiTuLieu.Sach, MoTa = "Bộ sách tập hợp các bài viết, bài nói, thư từ, tác phẩm của Chủ tịch Hồ Chí Minh (xuất bản lần thứ ba)." },
            new() { TenTuLieu = "Đường Kách mệnh", TacGia = "Nguyễn Ái Quốc", NamXuatBan = 1927, Loai = LoaiTuLieu.Sach, MoTa = "Tập hợp các bài giảng tại lớp huấn luyện cán bộ ở Quảng Châu, trang bị lý luận cách mạng cho thanh niên Việt Nam." },
            new() { TenTuLieu = "Bản án chế độ thực dân Pháp", TacGia = "Nguyễn Ái Quốc", NamXuatBan = 1925, Loai = LoaiTuLieu.Sach, MoTa = "Tác phẩm tố cáo tội ác của chủ nghĩa thực dân, xuất bản lần đầu tại Paris." },
            new() { TenTuLieu = "Nhật ký trong tù", TacGia = "Hồ Chí Minh", Loai = LoaiTuLieu.Sach, MoTa = "Tập thơ chữ Hán Người viết trong thời gian bị giam giữ tại Quảng Tây, Trung Quốc (1942 – 1943)." },
            new() { TenTuLieu = "Những mẩu chuyện về đời hoạt động của Hồ Chủ tịch", TacGia = "Trần Dân Tiên", NamXuatBan = 1948, Loai = LoaiTuLieu.Sach, MoTa = "Những câu chuyện về cuộc đời hoạt động cách mạng của Chủ tịch Hồ Chí Minh." },
            new() { TenTuLieu = "Vừa đi đường vừa kể chuyện", TacGia = "T. Lan", NamXuatBan = 1963, Loai = LoaiTuLieu.Sach, MoTa = "Những câu chuyện kể trên đường đi công tác, giản dị mà sâu sắc." },
            new() { TenTuLieu = "Búp sen xanh", TacGia = "Sơn Tùng", NhaXuatBan = "NXB Kim Đồng", NamXuatBan = 1982, Loai = LoaiTuLieu.Sach, MoTa = "Tiểu thuyết về thời niên thiếu của Bác Hồ." },
            new() { TenTuLieu = "Di chúc của Chủ tịch Hồ Chí Minh", TacGia = "Hồ Chí Minh", NamXuatBan = 1969, Loai = LoaiTuLieu.VanKien, MoTa = "Văn kiện lịch sử Bác để lại cho toàn Đảng, toàn dân." },
            new() { TenTuLieu = "Chỉ thị 05-CT/TW về đẩy mạnh học tập và làm theo tư tưởng, đạo đức, phong cách Hồ Chí Minh", NhaXuatBan = "Bộ Chính trị", NamXuatBan = 2016, Loai = LoaiTuLieu.VanKien, MoTa = "Ban hành ngày 15/5/2016." },
            new() { TenTuLieu = "Kết luận 01-KL/TW về tiếp tục thực hiện Chỉ thị 05-CT/TW", NhaXuatBan = "Bộ Chính trị", NamXuatBan = 2021, Loai = LoaiTuLieu.VanKien, MoTa = "Ban hành ngày 18/5/2021." }
        };

        // Tài liệu hướng dẫn sử dụng có sẵn tệp PDF mẫu để thử chức năng đọc trực tuyến
        const string tepHuongDan = "huong-dan-su-dung.pdf";
        var nguonHuongDan = Path.Combine(env.ContentRootPath, "App_Data", "tulieu", tepHuongDan);
        tuLieus.Add(new TuLieu
        {
            TenTuLieu = "Hướng dẫn sử dụng Không gian văn hóa Hồ Chí Minh trực tuyến",
            TacGia = "Ban quản trị website", NhaXuatBan = HangSo.TenDonVi, NamXuatBan = DateTime.Now.Year,
            Loai = LoaiTuLieu.TaiLieu,
            MoTa = "Tài liệu hướng dẫn các chức năng dành cho thành viên và quản trị viên.",
            TepPdf = System.IO.File.Exists(nguonHuongDan) ? tepHuongDan : null
        });
        db.TuLieus.AddRange(tuLieus);

        // ===== 5. Cuộc thi trắc nghiệm =====
        var cuocThi = new CuocThi
        {
            TenCuocThi = "Tìm hiểu cuộc đời, sự nghiệp Chủ tịch Hồ Chí Minh",
            MoTa = "Mỗi lượt thi gồm 10 câu hỏi được chọn ngẫu nhiên từ ngân hàng câu hỏi, thời gian làm bài 15 phút. Mỗi thành viên được thi tối đa 3 lượt; điểm cao nhất được dùng để xếp hạng.",
            NgayBatDau = DateTime.Today.AddDays(-7),
            NgayKetThuc = DateTime.Today.AddMonths(3),
            ThoiGianLamBai = 15, SoCauHoi = 10, SoLanThiToiDa = 3, DangMo = true
        };
        var cauHois = new (string NoiDung, string A, string B, string C, string D, string DapAn)[]
        {
            ("Chủ tịch Hồ Chí Minh sinh ngày, tháng, năm nào?", "19/5/1890", "19/5/1891", "2/9/1890", "3/2/1890", "A"),
            ("Tên lúc nhỏ của Chủ tịch Hồ Chí Minh là gì?", "Nguyễn Tất Thành", "Nguyễn Sinh Cung", "Nguyễn Ái Quốc", "Văn Ba", "B"),
            ("Ngày 5/6/1911, Người ra đi tìm đường cứu nước từ đâu?", "Cảng Hải Phòng", "Cảng Đà Nẵng", "Bến cảng Nhà Rồng", "Bến Thủy", "C"),
            ("Năm 1919, Nguyễn Ái Quốc gửi bản Yêu sách của nhân dân An Nam tới hội nghị nào?", "Hội nghị Giơ-ne-vơ", "Hội nghị Pốt-xđam", "Hội nghị I-an-ta", "Hội nghị Véc-xây (Versailles)", "D"),
            ("Tại Đại hội nào năm 1920, Người tham gia sáng lập Đảng Cộng sản Pháp?", "Đại hội Tua (Tours)", "Đại hội Mác-xây", "Đại hội Li-ông", "Đại hội Pa-ri", "A"),
            ("Tổ chức nào do Nguyễn Ái Quốc thành lập năm 1925 tại Quảng Châu?", "Tâm tâm xã", "Hội Việt Nam Cách mạng Thanh niên", "Việt Nam Quốc dân Đảng", "Mặt trận Việt Minh", "B"),
            ("Đảng Cộng sản Việt Nam được thành lập ngày nào?", "19/5/1941", "2/9/1945", "3/2/1930", "19/12/1946", "C"),
            ("Ngày 28/1/1941, Người trở về Tổ quốc và đặt cơ quan lãnh đạo tại đâu?", "Tân Trào (Tuyên Quang)", "Pác Bó (Cao Bằng)", "Định Hóa (Thái Nguyên)", "Hà Nội", "B"),
            ("Tuyên ngôn Độc lập được Chủ tịch Hồ Chí Minh đọc tại đâu?", "Nhà hát Lớn Hà Nội", "Bắc Bộ Phủ", "Quảng trường Ba Đình", "Phủ Chủ tịch", "C"),
            ("Lời kêu gọi toàn quốc kháng chiến được Người ra vào ngày nào?", "19/12/1946", "2/9/1945", "6/1/1946", "7/5/1954", "A"),
            ("Câu nói \"Không có gì quý hơn độc lập, tự do\" được Người nêu trong lời kêu gọi năm nào?", "1945", "1954", "1966", "1969", "C"),
            ("Chủ tịch Hồ Chí Minh từ trần ngày nào?", "2/9/1969", "3/9/1969", "19/5/1969", "2/9/1968", "A"),
            ("Tổ chức quốc tế nào năm 1987 ra nghị quyết tôn vinh Người là \"Anh hùng giải phóng dân tộc, nhà văn hóa kiệt xuất\"?", "Liên hợp quốc (UN)", "UNICEF", "ASEAN", "UNESCO", "D"),
            ("Tác phẩm \"Đường Kách mệnh\" được xuất bản năm nào?", "1925", "1927", "1930", "1941", "B"),
            ("Tập thơ \"Nhật ký trong tù\" được Người viết bằng chữ gì?", "Chữ Quốc ngữ", "Chữ Nôm", "Chữ Hán", "Tiếng Pháp", "C"),
            ("Đền thờ Bác Hồ ở Trà Vinh tọa lạc tại xã nào?", "Long Đức", "Long Hữu", "Nguyệt Hóa", "Hòa Thuận", "A"),
            ("Đền thờ Bác Hồ ở Long Đức (Trà Vinh) được xếp hạng di tích quốc gia năm nào?", "1975", "1985", "1989", "1990", "C"),
            ("Chỉ thị 05-CT/TW về đẩy mạnh học tập và làm theo tư tưởng, đạo đức, phong cách Hồ Chí Minh được ban hành ngày nào?", "15/5/2016", "19/5/2016", "3/2/2016", "18/5/2021", "A"),
            ("Theo Chủ tịch Hồ Chí Minh, các đức tính \"cần, kiệm, liêm, chính\" gắn liền với phẩm chất nào?", "Chí công vô tư", "Tự do cá nhân", "Thành đạt cá nhân", "Cạnh tranh", "A"),
            ("Mặt trận Việt Minh được thành lập năm nào?", "1930", "1936", "1941", "1945", "C")
        };
        foreach (var c in cauHois)
        {
            cuocThi.CauHois.Add(new CauHoi { NoiDung = c.NoiDung, PhuongAnA = c.A, PhuongAnB = c.B, PhuongAnC = c.C, PhuongAnD = c.D, DapAnDung = c.DapAn });
        }
        db.CuocThis.Add(cuocThi);

        // ===== 6. Dữ liệu minh họa của tài khoản thành viên demo =====
        if (thanhVien != null)
        {
            db.DangKyLamTheos.Add(new DangKyLamTheo
            {
                UserId = thanhVien.Id,
                NamHoc = HangSo.NamHocHienTai(),
                NoiDungDangKy = "1. Đi học đầy đủ, đúng giờ; trung thực trong học tập và thi cử.\n2. Tham gia ít nhất 2 hoạt động tình nguyện trong năm học.\n3. Tiết kiệm điện, nước tại ký túc xá và giảng đường.",
                TrangThai = TrangThaiDangKy.DaDuyet,
                NhanXet = "Nội dung đăng ký cụ thể, phù hợp. Đề nghị cập nhật kết quả cuối học kỳ.",
                NgayDangKy = DateTime.Now.AddDays(-5)
            });
            db.SoCamTuongs.Add(new SoCamTuong
            {
                UserId = thanhVien.Id,
                NoiDung = "Qua các tư liệu trong không gian, tôi hiểu thêm về hành trình tìm đường cứu nước của Bác và tự nhắc mình phải học tập, rèn luyện tốt hơn.",
                HienThi = true,
                NgayViet = DateTime.Now.AddDays(-3)
            });
            db.BinhLuans.Add(new BinhLuan
            {
                UserId = thanhVien.Id,
                BaiViet = baiViets[4],
                NoiDung = "Bài viết rất ý nghĩa, giúp tôi hiểu hơn về lối sống giản dị của Bác.",
                DaDuyet = true,
                NgayGui = DateTime.Now.AddDays(-2)
            });
        }

        await db.SaveChangesAsync();
        logger.LogInformation("Đã khởi tạo dữ liệu mẫu cho Không gian văn hóa Hồ Chí Minh.");
    }

    private static async Task<ApplicationUser?> TaoTaiKhoanAsync(UserManager<ApplicationUser> userManager, ILogger logger,
        string email, string matKhau, string hoTen, string donVi, string loai, string vaiTro)
    {
        var user = await userManager.FindByEmailAsync(email);
        if (user != null) return user;

        user = new ApplicationUser
        {
            UserName = email,
            Email = email,
            EmailConfirmed = true,
            HoTen = hoTen,
            DonVi = donVi,
            LoaiThanhVien = loai
        };
        var ketQua = await userManager.CreateAsync(user, matKhau);
        if (!ketQua.Succeeded)
        {
            logger.LogError("Không tạo được tài khoản {Email}: {Loi}", email, string.Join("; ", ketQua.Errors.Select(e => e.Description)));
            return null;
        }
        await userManager.AddToRoleAsync(user, vaiTro);
        return user;
    }
}
