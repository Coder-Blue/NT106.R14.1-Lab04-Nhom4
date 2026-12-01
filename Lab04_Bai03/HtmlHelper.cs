using System.Text.RegularExpressions;
using HtmlAgilityPack;

namespace NT106.R14._1_Lab04_Nhom4.Bai03;

public static class HtmlHelper
{
    private static readonly Regex CssUrlRegex = new(
        @"url\(\s*(['""]?)(?<url>[^'""()]*)\1\s*\)",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    private static readonly Regex CssImportRegex = new(
        @"@import\s+(['""])(?<url>[^'""]+)\1",
        RegexOptions.IgnoreCase | RegexOptions.Compiled);

    public static List<Uri> LayDanhSachAnh(string html, Uri pageUri)
    {
        var document = new HtmlAgilityPack.HtmlDocument();
        document.LoadHtml(html);
        var baseUri = LayBaseUri(document, pageUri);

        var ketQua = new List<Uri>();
        var daCo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        void ThemAnh(string src)
        {
            if (string.IsNullOrWhiteSpace(src) ||
                src.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                return;
            }

            src = HtmlEntity.DeEntitize(src.Trim());
            if (Uri.TryCreate(baseUri, src, out var uri) &&
                (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps) &&
                daCo.Add(uri.AbsoluteUri))
            {
                ketQua.Add(uri);
            }
        }

        foreach (var img in document.DocumentNode.Descendants("img"))
        {
            var src = img.GetAttributeValue("data-src", "");
            if (string.IsNullOrWhiteSpace(src))
            {
                src = img.GetAttributeValue("data-original", "");
            }
            if (string.IsNullOrWhiteSpace(src))
            {
                src = img.GetAttributeValue("data-lazy-src", "");
            }
            if (string.IsNullOrWhiteSpace(src))
            {
                src = img.GetAttributeValue("src", "");
            }

            ThemAnh(src);

            var srcset = img.GetAttributeValue("srcset", "");
            if (!string.IsNullOrWhiteSpace(srcset))
            {
                ThemAnh(srcset.Split(',')[0].Trim().Split(' ')[0]);
            }
        }

        foreach (var source in document.DocumentNode.Descendants("source"))
        {
            var srcset = source.GetAttributeValue("srcset", "");
            if (!string.IsNullOrWhiteSpace(srcset))
            {
                ThemAnh(srcset.Split(',')[0].Trim().Split(' ')[0]);
            }
        }

        return ketQua;
    }

    public static List<Uri> LayDanhSachCss(string html, Uri pageUri)
    {
        var document = new HtmlAgilityPack.HtmlDocument();
        document.LoadHtml(html);
        var baseUri = LayBaseUri(document, pageUri);
        var ketQua = new List<Uri>();
        var daCo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var link in document.DocumentNode.Descendants("link"))
        {
            if (!LaStylesheet(link))
            {
                continue;
            }

            Them(link.GetAttributeValue("href", ""));
        }

        return ketQua;

        void Them(string href)
        {
            if (TaoUri(baseUri, href) is { } uri && daCo.Add(uri.AbsoluteUri))
            {
                ketQua.Add(uri);
            }
        }
    }

    public static List<Uri> LayDanhSachJs(string html, Uri pageUri)
    {
        var document = new HtmlAgilityPack.HtmlDocument();
        document.LoadHtml(html);
        var baseUri = LayBaseUri(document, pageUri);
        var ketQua = new List<Uri>();
        var daCo = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

        foreach (var script in document.DocumentNode.Descendants("script"))
        {
            var src = script.GetAttributeValue("src", "");
            if (TaoUri(baseUri, src) is { } uri && daCo.Add(uri.AbsoluteUri))
            {
                ketQua.Add(uri);
            }
        }

        return ketQua;
    }

    /// <summary>
    /// Đổi đường dẫn tương đối trong file CSS thành đường dẫn tuyệt đối để file CSS tải về vẫn hiển thị đúng.
    /// </summary>
    public static string VietLaiCss(string css, Uri cssUri)
    {
        css = CssUrlRegex.Replace(css, m =>
            TaoUri(cssUri, m.Groups["url"].Value) is { } uri
                ? $"url(\"{uri.AbsoluteUri}\")"
                : m.Value);

        css = CssImportRegex.Replace(css, m =>
            TaoUri(cssUri, m.Groups["url"].Value) is { } uri
                ? $"@import \"{uri.AbsoluteUri}\""
                : m.Value);

        return css;
    }

    /// <summary>
    /// Trỏ các thẻ link/script (và CSS nội tuyến) sang file đã tải về máy.
    /// </summary>
    public static string ThayTaiNguyenTrongHtml(
        string html,
        Uri pageUri,
        IReadOnlyDictionary<string, string> duongDanMoi)
    {
        if (duongDanMoi.Count == 0)
        {
            return html;
        }

        var document = new HtmlAgilityPack.HtmlDocument();
        document.LoadHtml(html);
        var baseUri = LayBaseUri(document, pageUri);

        void Thay(HtmlNode node, string thuocTinh)
        {
            var giaTri = node.GetAttributeValue(thuocTinh, "");
            if (TaoUri(baseUri, giaTri) is not { } uri ||
                !duongDanMoi.TryGetValue(uri.AbsoluteUri, out var moi))
            {
                return;
            }

            node.SetAttributeValue(thuocTinh, moi.Replace('\\', '/'));
            // file tải về không còn khớp hash/bản quyền của file gốc
            node.Attributes.Remove("integrity");
            node.Attributes.Remove("crossorigin");
        }

        foreach (var link in document.DocumentNode.Descendants("link"))
        {
            if (LaStylesheet(link))
            {
                Thay(link, "href");
            }
        }

        foreach (var script in document.DocumentNode.Descendants("script"))
        {
            Thay(script, "src");
        }

        foreach (var style in document.DocumentNode.Descendants("style"))
        {
            style.InnerHtml = VietLaiCss(style.InnerHtml, baseUri);
        }

        foreach (var node in document.DocumentNode.Descendants())
        {
            if (node.Attributes["style"] is { } style)
            {
                style.Value = VietLaiCss(style.Value, baseUri);
            }
        }

        return document.DocumentNode.OuterHtml;
    }

    public static string LayTenFile(Uri uri, HashSet<string> daDung, string duoiMacDinh = ".jpg")
    {
        var ten = LamTenAnToan(Path.GetFileName(Uri.UnescapeDataString(uri.AbsolutePath)));
        if (string.IsNullOrWhiteSpace(ten))
        {
            ten = "tai-nguyen";
        }
        if (!Path.HasExtension(ten))
        {
            ten += duoiMacDinh;
        }

        var goc = Path.GetFileNameWithoutExtension(ten);
        var duoi = Path.GetExtension(ten);
        var i = 1;
        while (!daDung.Add(ten))
        {
            ten = $"{goc}_{i++}{duoi}";
        }

        return ten;
    }

    public static string LamTenAnToan(string ten)
    {
        foreach (var c in Path.GetInvalidFileNameChars())
        {
            ten = ten.Replace(c, '_');
        }

        return ten.Trim().TrimEnd('.');
    }

    private static bool LaStylesheet(HtmlNode link)
    {
        var rel = link.GetAttributeValue("rel", "");
        return rel.Split(' ', StringSplitOptions.RemoveEmptyEntries)
            .Any(r => r.Equals("stylesheet", StringComparison.OrdinalIgnoreCase));
    }

    private static Uri LayBaseUri(HtmlAgilityPack.HtmlDocument document, Uri pageUri)
    {
        var baseNode = document.DocumentNode.SelectSingleNode("//base[@href]");
        if (baseNode != null &&
            Uri.TryCreate(pageUri, HtmlEntity.DeEntitize(baseNode.GetAttributeValue("href", "")), out var b))
        {
            return b;
        }

        return pageUri;
    }

    private static Uri? TaoUri(Uri baseUri, string giaTri)
    {
        if (string.IsNullOrWhiteSpace(giaTri))
        {
            return null;
        }

        var src = HtmlEntity.DeEntitize(giaTri.Trim());
        if (src.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
        {
            return null;
        }

        return Uri.TryCreate(baseUri, src, out var uri) &&
               (uri.Scheme == Uri.UriSchemeHttp || uri.Scheme == Uri.UriSchemeHttps)
            ? uri
            : null;
    }
}
