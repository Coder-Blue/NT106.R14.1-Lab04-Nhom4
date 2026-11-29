using System.Net;
using System.Text;

namespace NT106.R14._1_Lab04_Nhom4.Bai01;

public partial class Bai01Form : Form
{
    private const string UserAgent = "Mozilla/5.0 (Windows NT 10.0; Win64; x64) NT106-Lab04";

    static Bai01Form()
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
    }

    public Bai01Form()
    {
        InitializeComponent();
    }

    private async void btnGet_Click(object sender, EventArgs e)
    {
        var url = txtUrl.Text.Trim();

        if (!Uri.TryCreate(url, UriKind.Absolute, out var uri) ||
            (uri.Scheme != Uri.UriSchemeHttp && uri.Scheme != Uri.UriSchemeHttps))
        {
            MessageBox.Show(this, "URL phải bắt đầu bằng http:// hoặc https://.", "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtUrl.Focus();
            return;
        }

        btnGet.Enabled = false;
        lblTrangThai.Text = "Đang tải trang web...";

        try
        {
            var ketQua = await TaiHtmlAsync(uri);
            if (IsDisposed)
            {
                return;
            }

            rtbHtml.Text = ketQua.NoiDung;
            lblTrangThai.Text =
                $"Đã tải {ketQua.SoByte:N0} byte từ {uri.Host} " +
                $"(HTTP {(int)ketQua.MaTrangThai} {ketQua.MaTrangThai}).";
        }
        catch (WebException ex)
        {
            if (IsDisposed)
            {
                return;
            }

            var message = ex.Response is HttpWebResponse response
                ? $"Server trả về lỗi HTTP {(int)response.StatusCode} {response.StatusDescription}"
                : ex.Message;
            lblTrangThai.Text = "Tải thất bại.";
            MessageBox.Show(this, message, "Không tải được", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        catch (Exception ex)
        {
            if (IsDisposed)
            {
                return;
            }

            lblTrangThai.Text = "Tải thất bại.";
            MessageBox.Show(this, ex.Message, "Không tải được", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            if (!IsDisposed)
            {
                btnGet.Enabled = true;
            }
        }
    }

    private static async Task<(string NoiDung, int SoByte, HttpStatusCode MaTrangThai)> TaiHtmlAsync(Uri uri)
    {
#pragma warning disable SYSLIB0014
        var request = (HttpWebRequest)WebRequest.Create(uri);
#pragma warning restore SYSLIB0014
        request.UserAgent = UserAgent;
        request.Timeout = 20000;
        request.ReadWriteTimeout = 20000;

        using var response = (HttpWebResponse)await request.GetResponseAsync();
        var stream = response.GetResponseStream();
        if (stream == null)
        {
            throw new InvalidOperationException("Server không trả về nội dung.");
        }

        using (stream)
        using (var boNho = new MemoryStream())
        {
            await stream.CopyToAsync(boNho);
            var duLieu = boNho.ToArray();
            var encoding = LayEncoding(response, duLieu);
            return (encoding.GetString(duLieu), duLieu.Length, response.StatusCode);
        }
    }

    private static Encoding LayEncoding(WebResponse response, byte[] duLieu)
    {
        var charset = LayCharset(response.ContentType);

        if (charset == null)
        {
            var doanDau = Encoding.ASCII.GetString(duLieu, 0, Math.Min(duLieu.Length, 2048));
            charset = LayCharset(doanDau);
        }

        if (charset != null)
        {
            try
            {
                return Encoding.GetEncoding(charset);
            }
            catch (ArgumentException)
            {
                // Charset không hợp lệ thì dùng UTF-8 bên dưới.
            }
        }

        return Encoding.UTF8;
    }

    private static string? LayCharset(string? noiDung)
    {
        if (string.IsNullOrEmpty(noiDung))
        {
            return null;
        }

        var viTri = noiDung.IndexOf("charset=", StringComparison.OrdinalIgnoreCase);
        if (viTri < 0)
        {
            return null;
        }

        var giaTri = noiDung.Substring(viTri + "charset=".Length).TrimStart();
        if (giaTri.Length == 0)
        {
            return null;
        }

        var kyTuBao = giaTri[0];
        if (kyTuBao == '"' || kyTuBao == '\'')
        {
            var viTriDong = giaTri.IndexOf(kyTuBao, 1);
            return viTriDong > 0 ? giaTri.Substring(1, viTriDong - 1) : null;
        }

        var ketThuc = giaTri.IndexOfAny([';', '>', ' ', '\r', '\n', '"', '\'']);
        return ketThuc >= 0 ? giaTri.Substring(0, ketThuc) : giaTri;
    }
}
