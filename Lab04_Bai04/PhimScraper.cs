using System.Net;
using System.Text;
using System.Text.RegularExpressions;
using HtmlAgilityPack;

namespace NT106.R14._1_Lab04_Nhom4.Bai04;

/// <summary>
/// Tải và bóc tách dữ liệu phim từ betacinemas.vn.
/// - Trang danh sách (phim.htm) cho thông tin tóm tắt.
/// - Trang chi tiết (chi-tiet-phim.htm?gf=...) cho mô tả, đạo diễn, diễn viên,
///   thể loại, thời lượng, ngôn ngữ, ngày khởi chiếu, độ tuổi, trailer...
/// </summary>
public static class PhimScraper
{
    private static readonly HttpClient Http = TaoHttpClient();

    private static HttpClient TaoHttpClient()
    {
        var client = new HttpClient { Timeout = TimeSpan.FromSeconds(60) };
        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) AppleWebKit/537.36 (KHTML, like Gecko) Chrome/120.0 Safari/537.36");
        client.DefaultRequestHeaders.Accept.ParseAdd("text/html,application/xhtml+xml");
        return client;
    }

    public static async Task<List<Phim>> TaiDanhSachAsync(Uri diaChi, CancellationToken token = default)
    {
        var html = await Http.GetStringAsync(diaChi, token);
        return TrichXuatDanhSach(html, diaChi);
    }

    public static async Task<PhimChiTiet> TaiChiTietAsync(string duongDan, CancellationToken token = default)
    {
        if (!Uri.TryCreate(duongDan, UriKind.Absolute, out var diaChi))
        {
            throw new ArgumentException("Đường dẫn chi tiết phim không hợp lệ.", nameof(duongDan));
        }

        var html = await Http.GetStringAsync(diaChi, token);
        return TrichXuatChiTiet(html, diaChi);
    }

    /// <summary>Bóc tách danh sách phim từ HTML trang phim.htm.</summary>
    public static List<Phim> TrichXuatDanhSach(string html, Uri diaChiTrang)
    {
        var ketQua = new List<Phim>();
        var daCo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        var document = new HtmlAgilityPack.HtmlDocument();
        document.LoadHtml(html);

        var cacKhoiPhim = document.DocumentNode.SelectNodes(
            "//div[contains(concat(' ', normalize-space(@class), ' '), ' film-info ')]");
        if (cacKhoiPhim == null)
        {
            return ketQua;
        }

        foreach (var khoi in cacKhoiPhim)
        {
            var tieuDe = khoi.SelectSingleNode(".//h3");
            var lienKet = tieuDe?.SelectSingleNode(".//a[@href]");
            if (tieuDe == null || lienKet == null)
            {
                continue;
            }

            var href = lienKet.GetAttributeValue("href", string.Empty).Trim();
            if (!Uri.TryCreate(diaChiTrang, href, out var duongDanChiTiet) ||
                !daCo.Add(duongDanChiTiet.AbsoluteUri))
            {
                continue;
            }

            var tenPhim = HtmlEntity.DeEntitize(tieuDe.GetAttributeValue("title", string.Empty)).Trim();
            if (tenPhim.Length == 0)
            {
                tenPhim = HtmlEntity.DeEntitize(lienKet.InnerText).Trim();
            }

            var theLoai = string.Empty;
            var thoiLuong = string.Empty;
            var cacDong = khoi.SelectNodes(".//li");
            if (cacDong != null && cacDong.Count > 0)
            {
                theLoai = LayGiaTriDong(cacDong[0]);
                if (cacDong.Count > 1)
                {
                    thoiLuong = LayGiaTriDong(cacDong[1]);
                }
            }

            var hang = khoi.Ancestors("div")
                .FirstOrDefault(d => d.GetAttributeValue("class", string.Empty)
                    .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                    .Contains("row"));
            var anh = hang?.SelectSingleNode(".//div[contains(@class,'product-item')]//img");
            var hinhAnh = anh?.GetAttributeValue("src", string.Empty).Trim() ?? string.Empty;
            if (hinhAnh.Length > 0 && Uri.TryCreate(diaChiTrang, hinhAnh, out var diaChiAnh))
            {
                hinhAnh = diaChiAnh.AbsoluteUri;
            }

            ketQua.Add(new Phim
            {
                TenPhim = tenPhim,
                TheLoai = theLoai,
                ThoiLuong = thoiLuong,
                HinhAnh = hinhAnh,
                DuongDanChiTiet = duongDanChiTiet.AbsoluteUri
            });
        }

        return ketQua;
    }

    /// <summary>Bóc tách toàn bộ thông tin từ HTML trang chi-tiet-phim.htm.</summary>
    public static PhimChiTiet TrichXuatChiTiet(string html, Uri diaChiTrang)
    {
        var ketQua = new PhimChiTiet();

        var document = new HtmlAgilityPack.HtmlDocument();
        document.LoadHtml(html);

        ketQua.TenPhim = LayMeta(document, "og:title");
        if (ketQua.TenPhim.StartsWith("Beta Cinemas - ", StringComparison.OrdinalIgnoreCase))
        {
            ketQua.TenPhim = ketQua.TenPhim["Beta Cinemas - ".Length..].Trim();
        }

        // Tiêu đề hiển thị trong trang chi tiết (h2 đầu tiên).
        var tieuDe = document.DocumentNode.SelectSingleNode(
            "//h2[contains(concat(' ', normalize-space(@class), ' '), ' bold ')][1]");
        var tieuDeTrang = ChuanHoa(tieuDe?.InnerText);
        if (tieuDeTrang.Length > 0)
        {
            ketQua.TenPhim = tieuDeTrang;
        }

        var moTa = document.DocumentNode.SelectSingleNode(
            "//p[contains(concat(' ', normalize-space(@class), ' '), ' text-justify ')]");
        ketQua.MoTa = ChuanHoa(moTa?.InnerText);
        if (ketQua.MoTa.Length == 0)
        {
            ketQua.MoTa = LayMeta(document, "og:description");
        }

        // Các dòng "Đạo diễn: ...", "Diễn viên: ...", "Thể loại: ..."...
        // Chỉ lấy trong khối thông tin của phim để tránh nhặt nhầm các khối khác.
        var khoiThongTin = moTa?.Ancestors("div").FirstOrDefault(d =>
            d.GetAttributeValue("class", string.Empty)
                .Split(' ', StringSplitOptions.RemoveEmptyEntries)
                .Contains("col-lg-12"));
        var cacHang = (khoiThongTin ?? document.DocumentNode).SelectNodes(
            ".//div[contains(concat(' ', normalize-space(@class), ' '), ' row ')]");
        if (cacHang != null)
        {
            foreach (var hang in cacHang)
            {
                var nhan = hang.SelectSingleNode("./div[1]//span[contains(@class,'bold')]");
                if (nhan == null)
                {
                    continue;
                }

                var tenNhan = ChuanHoa(nhan.InnerText).TrimEnd(':').Trim();
                if (tenNhan.Length == 0)
                {
                    continue;
                }

                var cotGiaTri = hang.SelectSingleNode("./div[2]");
                var giaTri = ChuanHoa(cotGiaTri?.InnerText);
                if (giaTri.Length == 0)
                {
                    var caHang = ChuanHoa(hang.InnerText);
                    giaTri = caHang.StartsWith(tenNhan, StringComparison.OrdinalIgnoreCase)
                        ? caHang[tenNhan.Length..].TrimStart(':', ' ')
                        : caHang;
                }

                if (giaTri.Length == 0)
                {
                    continue;
                }

                switch (tenNhan.ToLowerInvariant())
                {
                    case "đạo diễn":
                        ketQua.DaoDien = giaTri;
                        break;
                    case "diễn viên":
                        ketQua.DienVien = giaTri;
                        break;
                    case "thể loại":
                        ketQua.TheLoai = giaTri;
                        break;
                    case "thời lượng":
                        ketQua.ThoiLuong = giaTri;
                        break;
                    case "ngôn ngữ":
                        ketQua.NgonNgu = giaTri;
                        break;
                    case "ngày khởi chiếu":
                        ketQua.NgayKhoiChieu = giaTri;
                        break;
                    case "độ tuổi":
                    case "phân loại":
                        ketQua.DoTuoi = giaTri;
                        break;
                    default:
                        ketQua.ThongTinKhac[tenNhan] = giaTri;
                        break;
                }
            }
        }

        var hinhAnh = LayMeta(document, "og:image");
        if (hinhAnh.Length == 0)
        {
            hinhAnh = document.DocumentNode
                .SelectSingleNode("//div[contains(@class,'pi-img-wrapper')]//img[1]")
                ?.GetAttributeValue("src", string.Empty)
                .Trim() ?? string.Empty;
        }

        if (hinhAnh.Length > 0 && Uri.TryCreate(diaChiTrang, hinhAnh, out var diaChiAnh))
        {
            hinhAnh = diaChiAnh.AbsoluteUri;
        }

        ketQua.HinhAnh = hinhAnh;

        var cacNhanDoTuoi = document.DocumentNode.SelectNodes(
            "//div[contains(@class,'pi-img-wrapper')]//img[@alt]");
        if (cacNhanDoTuoi != null)
        {
            foreach (var nhan in cacNhanDoTuoi)
            {
                var doTuoi = nhan.GetAttributeValue("alt", string.Empty).Trim();
                if (Regex.IsMatch(doTuoi, @"^(T\d+|P|K|C\d+)$", RegexOptions.IgnoreCase))
                {
                    ketQua.DoTuoi = doTuoi.ToUpperInvariant();
                    break;
                }
            }
        }

        var trailer = document.DocumentNode
            .SelectSingleNode("//iframe[contains(@src,'youtube.com/embed')]/@src")
            ?.GetAttributeValue("src", string.Empty)
            .Trim() ?? string.Empty;
        if (trailer.Length > 0)
        {
            if (trailer.StartsWith("//", StringComparison.Ordinal))
            {
                trailer = "https:" + trailer;
            }

            if (Uri.TryCreate(diaChiTrang, trailer, out var diaChiTrailer))
            {
                trailer = diaChiTrailer.AbsoluteUri;
            }
        }

        ketQua.Trailer = trailer;

        return ketQua;
    }

    private static string LayMeta(HtmlAgilityPack.HtmlDocument document, string ten)
    {
        var node = document.DocumentNode.SelectSingleNode(
            $"//meta[translate(@property,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')='{ten}'] | " +
            $"//meta[translate(@name,'ABCDEFGHIJKLMNOPQRSTUVWXYZ','abcdefghijklmnopqrstuvwxyz')='{ten}']");
        return ChuanHoa(node?.GetAttributeValue("content", string.Empty));
    }

    private static string LayGiaTriDong(HtmlNode dong)
    {
        var nhan = dong.SelectSingleNode(".//span");
        var noiDung = dong.InnerText;
        if (nhan != null)
        {
            noiDung = noiDung.Replace(nhan.InnerText, string.Empty);
        }

        return ChuanHoa(noiDung);
    }

    private static string ChuanHoa(string? chuoi)
    {
        if (string.IsNullOrWhiteSpace(chuoi))
        {
            return string.Empty;
        }

        var daGiaiMa = HtmlEntity.DeEntitize(chuoi);
        return Regex.Replace(daGiaiMa, @"\s+", " ").Trim();
    }
}
