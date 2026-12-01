using System.Net;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace NT106.R14._1_Lab04_Nhom4.Bai07;

public static class ApiHelper
{
    private const string DiaChiMacDinh = "http://localhost:5080";
    private const int ThoiGianChoMacDinhGiay = 30;
    private const int SoTrangToiDa = 50;
    private const int SoDongMoiTrangKhiRandom = 100;

    private static readonly string DiaChiGoc = LayDiaChiGoc();
    private static readonly TimeSpan ThoiGianCho = LayThoiGianCho();
    private static readonly HttpClient Http = TaoHttpClient();

    private static readonly JsonSerializerOptions JsonOptions = new JsonSerializerOptions
    {
        PropertyNameCaseInsensitive = true,
        PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
        IncludeFields = true,
        NumberHandling = JsonNumberHandling.AllowReadingFromString
    };

    private sealed class PhanHoiApi
    {
        public HttpStatusCode Ma;
        public string NoiDung = string.Empty;
        public bool ThanhCong => (int)Ma >= 200 && (int)Ma < 300;
    }

    private static string LayDiaChiGoc()
    {
        var diaChi = Environment.GetEnvironmentVariable("NT106_API_BASE");
        return string.IsNullOrWhiteSpace(diaChi) ? DiaChiMacDinh : diaChi.TrimEnd('/');
    }

    private static TimeSpan LayThoiGianCho()
    {
        var giaTri = Environment.GetEnvironmentVariable("NT106_API_TIMEOUT");
        return int.TryParse(giaTri, out var giay) && giay > 0
            ? TimeSpan.FromSeconds(giay)
            : TimeSpan.FromSeconds(ThoiGianChoMacDinhGiay);
    }

    private static HttpClient TaoHttpClient()
    {
        var handler = new SocketsHttpHandler
        {
            ConnectTimeout = TimeSpan.FromSeconds(10),
            AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate,
            PooledConnectionLifetime = TimeSpan.FromMinutes(5)
        };

        var client = new HttpClient(handler)
        {
            Timeout = Timeout.InfiniteTimeSpan
        };
        client.DefaultRequestHeaders.UserAgent.ParseAdd(
            "Mozilla/5.0 (Windows NT 10.0; Win64; x64) NT106-Lab04");
        client.DefaultRequestHeaders.Accept.ParseAdd("application/json");
        return client;
    }

    private static HttpRequestMessage TaoYeuCau(HttpMethod phuongThuc, string duongDan)
    {
        var yeuCau = new HttpRequestMessage(phuongThuc, DiaChiGoc + duongDan);
        if (PhienDangNhap.DaDangNhap())
        {
            var kieuToken = string.IsNullOrWhiteSpace(PhienDangNhap.TokenType)
                ? "Bearer"
                : PhienDangNhap.TokenType;
            yeuCau.Headers.Authorization = new AuthenticationHeaderValue(
                kieuToken, PhienDangNhap.AccessToken);
        }

        return yeuCau;
    }

    private static StringContent NoiDungJson(object duLieu)
    {
        var json = JsonSerializer.Serialize(duLieu);
        return new StringContent(json, Encoding.UTF8, "application/json");
    }

    private static async Task<PhanHoiApi> GuiAsync(
        Func<HttpRequestMessage> taoYeuCau,
        int soLanThu = 1,
        CancellationToken token = default)
    {
        Exception? loiCuoi = null;
        var soLan = Math.Max(1, soLanThu);

        for (var lan = 1; lan <= soLan; lan++)
        {
            using var yeuCau = taoYeuCau();
            try
            {
                using var cts = CancellationTokenSource.CreateLinkedTokenSource(token);
                cts.CancelAfter(ThoiGianCho);
                using var phanHoi = await Http.SendAsync(yeuCau, cts.Token);
                var noiDung = await phanHoi.Content.ReadAsStringAsync(cts.Token);
                return new PhanHoiApi { Ma = phanHoi.StatusCode, NoiDung = noiDung };
            }
            catch (OperationCanceledException) when (!token.IsCancellationRequested)
            {
                throw new TimeoutException(
                    $"Server không phản hồi sau {ThoiGianCho.TotalSeconds:0} giây.");
            }
            catch (HttpRequestException ex)
            {
                loiCuoi = ex;
                if (lan < soLan)
                {
                    await Task.Delay(500, token);
                }
            }
        }

        throw loiCuoi ?? new HttpRequestException("Không kết nối được tới server.");
    }

    private static bool LaHtml(string noiDung)
    {
        return noiDung.TrimStart().StartsWith("<", StringComparison.Ordinal);
    }

    private static string MoTaLoi(Exception ex)
    {
        if (ex is TimeoutException)
        {
            return ex.Message + " Kiểm tra API đã chạy chưa hoặc thử lại sau nhé.";
        }

        if (ex is HttpRequestException)
        {
            return "Không kết nối được tới " + DiaChiGoc +
                   ". Chạy Lab04_Bai07.Api trước rồi thử lại.";
        }

        if (ex is JsonException)
        {
            return "Server trả về dữ liệu không đúng định dạng JSON.";
        }

        return ex.Message;
    }

    private static string LayThongBaoLoi(string chuoi, string macDinh)
    {
        if (string.IsNullOrWhiteSpace(chuoi))
        {
            return macDinh;
        }

        try
        {
            using var taiLieu = JsonDocument.Parse(chuoi);
            if (taiLieu.RootElement.TryGetProperty("detail", out var chiTiet))
            {
                if (chiTiet.ValueKind == JsonValueKind.String)
                {
                    return chiTiet.GetString() ?? macDinh;
                }

                if (chiTiet.ValueKind == JsonValueKind.Array)
                {
                    var thongBao = new List<string>();
                    foreach (var muc in chiTiet.EnumerateArray())
                    {
                        if (muc.ValueKind == JsonValueKind.Object &&
                            muc.TryGetProperty("msg", out var msg))
                        {
                            thongBao.Add(msg.GetString() ?? msg.ToString());
                        }
                        else
                        {
                            thongBao.Add(muc.ToString());
                        }
                    }

                    return thongBao.Count > 0 ? string.Join("\n", thongBao) : macDinh;
                }

                return chiTiet.ToString();
            }
        }
        catch
        {
            // Body không phải JSON thì dùng thông báo mặc định.
        }

        return macDinh;
    }

    private static string LayThongBaoHttp(PhanHoiApi phanHoi, string macDinh)
    {
        if (phanHoi.Ma == HttpStatusCode.Unauthorized)
        {
            return "Phiên đăng nhập đã hết hạn. Hãy đăng nhập lại.";
        }

        if ((int)phanHoi.Ma >= 500)
        {
            return $"Server đang lỗi (HTTP {(int)phanHoi.Ma}). Thử lại sau.";
        }

        if (LaHtml(phanHoi.NoiDung))
        {
            return "Server trả về trang HTML thay vì JSON. Có thể API đang bảo trì.";
        }

        return LayThongBaoLoi(phanHoi.NoiDung, macDinh);
    }

    private static bool ThuLayTong(JsonElement phanTrang, out int tong)
    {
        tong = 0;
        if (phanTrang.ValueKind != JsonValueKind.Object ||
            !phanTrang.TryGetProperty("total", out var total))
        {
            return false;
        }

        if (total.ValueKind == JsonValueKind.Number)
        {
            return total.TryGetInt32(out tong);
        }

        return total.ValueKind == JsonValueKind.String &&
               int.TryParse(total.GetString(), out tong);
    }

    public static async Task<bool> KiemTraApiAsync(CancellationToken token = default)
    {
        try
        {
            using var cts = CancellationTokenSource.CreateLinkedTokenSource(token);
            cts.CancelAfter(TimeSpan.FromSeconds(2));
            using var phanHoi = await Http.GetAsync(DiaChiGoc + "/health", cts.Token);
            return phanHoi.IsSuccessStatusCode;
        }
        catch
        {
            return false;
        }
    }

    public static async Task<(bool ThanhCong, string ThongBao)> DangNhapAsync(
        string tenDangNhap, string matKhau)
    {
        try
        {
            var duLieu = new Dictionary<string, string>
            {
                { "username", tenDangNhap },
                { "password", matKhau },
                { "grant_type", "password" }
            };

            var phanHoi = await GuiAsync(() =>
            {
                var yeuCau = TaoYeuCau(HttpMethod.Post, "/auth/token");
                yeuCau.Content = new FormUrlEncodedContent(duLieu);
                return yeuCau;
            }, soLanThu: 2);

            if (!phanHoi.ThanhCong)
            {
                var thongBao = phanHoi.Ma == HttpStatusCode.Unauthorized
                    ? "Tên đăng nhập hoặc mật khẩu không đúng."
                    : LayThongBaoHttp(phanHoi, "Đăng nhập thất bại.");
                return (false, thongBao);
            }

            if (LaHtml(phanHoi.NoiDung))
            {
                return (false, "Server trả về trang HTML thay vì JSON. Có thể API đang bảo trì.");
            }

            using var taiLieu = JsonDocument.Parse(phanHoi.NoiDung);
            var goc = taiLieu.RootElement;
            if (!goc.TryGetProperty("access_token", out var token))
            {
                return (false, "Không đọc được access_token từ server.");
            }

            var giaTriToken = token.GetString();
            if (string.IsNullOrWhiteSpace(giaTriToken))
            {
                return (false, "Server trả về access_token rỗng.");
            }

            PhienDangNhap.AccessToken = giaTriToken;
            var kieuToken = goc.TryGetProperty("token_type", out var kieu)
                ? kieu.GetString()
                : null;
            PhienDangNhap.TokenType = string.IsNullOrWhiteSpace(kieuToken) ? "Bearer" : kieuToken;
            PhienDangNhap.TenDangNhap = tenDangNhap;

            return (true, "Đăng nhập thành công.");
        }
        catch (Exception ex)
        {
            return (false, "Lỗi kết nối: " + MoTaLoi(ex));
        }
    }

    public static async Task<(bool ThanhCong, string ThongBao)> DangKyAsync(
        string tenDangNhap, string email, string matKhau, string ho, string ten, string? ngaySinh = null)
    {
        try
        {
            var duLieu = new Dictionary<string, object>
            {
                { "username", tenDangNhap },
                { "email", email },
                { "password", matKhau },
                { "first_name", ten },
                { "last_name", ho }
            };

            if (!string.IsNullOrWhiteSpace(ngaySinh))
            {
                duLieu["birthday"] = ngaySinh.Trim();
            }

            var phanHoi = await GuiAsync(() =>
            {
                var yeuCau = TaoYeuCau(HttpMethod.Post, "/api/v1/user/signup");
                yeuCau.Content = NoiDungJson(duLieu);
                return yeuCau;
            });

            if (!phanHoi.ThanhCong)
            {
                return (false, LayThongBaoHttp(phanHoi, "Đăng ký thất bại."));
            }

            return (true, "Đăng ký thành công. Hãy đăng nhập lại.");
        }
        catch (Exception ex)
        {
            return (false, "Lỗi kết nối: " + MoTaLoi(ex));
        }
    }

    public static async Task<KetQuaDanhSach> LayDanhSachAsync(string duongDan, int trang, int soLuong)
    {
        var ketQua = new KetQuaDanhSach();
        try
        {
            var duLieu = new Dictionary<string, object>
            {
                { "current", trang },
                { "pageSize", soLuong }
            };

            var phanHoi = await GuiAsync(() =>
            {
                var yeuCau = TaoYeuCau(HttpMethod.Post, duongDan);
                yeuCau.Content = NoiDungJson(duLieu);
                return yeuCau;
            }, soLanThu: 2);

            if (!phanHoi.ThanhCong)
            {
                ketQua.ThongBao = LayThongBaoHttp(phanHoi, "Không lấy được danh sách món ăn.");
                return ketQua;
            }

            if (LaHtml(phanHoi.NoiDung))
            {
                ketQua.ThongBao = "Server trả về trang HTML thay vì JSON. Có thể API đang bảo trì.";
                return ketQua;
            }

            using var taiLieu = JsonDocument.Parse(phanHoi.NoiDung);
            var goc = taiLieu.RootElement;
            var phanDuLieu = goc;

            if (goc.ValueKind == JsonValueKind.Object)
            {
                if (goc.TryGetProperty("pagination", out var phanTrangGoc) &&
                    ThuLayTong(phanTrangGoc, out var tongGoc))
                {
                    ketQua.Tong = tongGoc;
                    ketQua.CoTong = true;
                }

                if (!goc.TryGetProperty("data", out phanDuLieu))
                {
                    ketQua.ThongBao = "Dữ liệu trả về không có trường data.";
                    return ketQua;
                }

                if (phanDuLieu.ValueKind == JsonValueKind.Object)
                {
                    if (phanDuLieu.TryGetProperty("pagination", out var phanTrangTrong) &&
                        ThuLayTong(phanTrangTrong, out var tongTrong))
                    {
                        ketQua.Tong = tongTrong;
                        ketQua.CoTong = true;
                    }

                    if (phanDuLieu.TryGetProperty("data", out var phanBenTrong))
                    {
                        phanDuLieu = phanBenTrong;
                    }
                }
            }

            if (phanDuLieu.ValueKind == JsonValueKind.Null ||
                phanDuLieu.ValueKind == JsonValueKind.Undefined)
            {
                ketQua.ThongBao = "Dữ liệu trả về không có danh sách món ăn.";
                return ketQua;
            }

            ketQua.DanhSach = JsonSerializer.Deserialize<List<MonAn>>(
                phanDuLieu.GetRawText(), JsonOptions) ?? new List<MonAn>();
            if (!ketQua.CoTong)
            {
                ketQua.Tong = ketQua.DanhSach.Count;
            }

            ketQua.ThanhCong = true;
            return ketQua;
        }
        catch (Exception ex)
        {
            ketQua.ThongBao = MoTaLoi(ex);
            return ketQua;
        }
    }

    public static async Task<(bool ThanhCong, string ThongBao)> ThemMonAnAsync(
        string tenMonAn, string moTa, string hinhAnh, decimal gia, string diaChi)
    {
        try
        {
            var duLieu = new Dictionary<string, object>
            {
                { "ten_mon_an", tenMonAn },
                { "mo_ta", moTa },
                { "hinh_anh", hinhAnh },
                { "gia", gia },
                { "dia_chi", diaChi }
            };

            var phanHoi = await GuiAsync(() =>
            {
                var yeuCau = TaoYeuCau(HttpMethod.Post, "/api/v1/monan/add");
                yeuCau.Content = NoiDungJson(duLieu);
                return yeuCau;
            });

            if (!phanHoi.ThanhCong)
            {
                return (false, LayThongBaoHttp(phanHoi, "Thêm món ăn thất bại."));
            }

            return (true, "Thêm món ăn thành công.");
        }
        catch (Exception ex)
        {
            return (false, "Lỗi kết nối: " + MoTaLoi(ex));
        }
    }

    public static async Task<(bool ThanhCong, string ThongBao)> XoaMonAnAsync(int id)
    {
        try
        {
            var phanHoi = await GuiAsync(() =>
                TaoYeuCau(HttpMethod.Delete, "/api/v1/monan/" + id));

            if (!phanHoi.ThanhCong)
            {
                if (phanHoi.Ma == HttpStatusCode.Forbidden)
                {
                    return (false, "Bạn không có quyền xóa món ăn này.");
                }

                return (false, LayThongBaoHttp(phanHoi, "Xóa món ăn thất bại."));
            }

            return (true, "Xóa món ăn thành công.");
        }
        catch (Exception ex)
        {
            return (false, "Lỗi kết nối: " + MoTaLoi(ex));
        }
    }

    public static async Task<KetQuaDanhSach> LayTatCaMonAnAsync(string duongDan)
    {
        var ketQua = new KetQuaDanhSach();
        var danhSach = new List<MonAn>();
        var trang = 1;
        var tong = 0;

        while (trang <= SoTrangToiDa)
        {
            var motTrang = await LayDanhSachAsync(duongDan, trang, SoDongMoiTrangKhiRandom);
            if (!motTrang.ThanhCong)
            {
                ketQua.ThongBao = motTrang.ThongBao;
                return ketQua;
            }

            danhSach.AddRange(motTrang.DanhSach);
            if (motTrang.CoTong)
            {
                tong = Math.Max(tong, motTrang.Tong);
            }

            if (motTrang.DanhSach.Count == 0)
            {
                break;
            }

            if (motTrang.CoTong && tong > 0 && danhSach.Count >= tong)
            {
                break;
            }

            trang++;
        }

        ketQua.DanhSach = danhSach;
        ketQua.Tong = tong > 0 ? tong : danhSach.Count;
        ketQua.CoTong = tong > 0;
        ketQua.ThanhCong = true;
        return ketQua;
    }

    public static async Task<(MonAn? Mon, string ThongBao)> LayMonAnNgauNhienAsync(bool cuaToi)
    {
        var duongDan = cuaToi ? "/api/v1/monan/my-dishes" : "/api/v1/monan/all";
        var ketQua = await LayTatCaMonAnAsync(duongDan);
        if (!ketQua.ThanhCong)
        {
            return (null, ketQua.ThongBao);
        }

        if (ketQua.DanhSach.Count == 0)
        {
            return (null, "Chưa có món ăn nào trong danh sách.");
        }

        return (ketQua.DanhSach[Random.Shared.Next(ketQua.DanhSach.Count)], string.Empty);
    }
}
