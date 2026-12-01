using System.Globalization;
using System.Text.Json;
using NT106.R14._1_Lab04_Nhom4.Bai07.Api;

var builder = WebApplication.CreateBuilder(args);

var apiUrl = Environment.GetEnvironmentVariable("BAI07_API_URL");
builder.WebHost.UseUrls(string.IsNullOrWhiteSpace(apiUrl) ? "http://localhost:5080" : apiUrl);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.PropertyNameCaseInsensitive = true;
    options.SerializerOptions.IncludeFields = true;
    options.SerializerOptions.PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower;
});

builder.Services.AddSingleton<DataStore>();
builder.Services.AddSingleton<TokenService>();

var app = builder.Build();
var khoDuLieu = app.Services.GetRequiredService<DataStore>();
Console.WriteLine("[Bai07 API] Data: " + khoDuLieu.DuongDan);

app.MapGet("/", () => Results.Ok(new
{
    service = "Bai07 Local API",
    status = "ok",
    endpoints = new[]
    {
        "POST /auth/token",
        "POST /api/v1/user/signup",
        "GET /api/v1/user/me",
        "POST /api/v1/monan/all",
        "POST /api/v1/monan/my-dishes",
        "POST /api/v1/monan/add",
        "DELETE /api/v1/monan/{id}"
    }
}));

app.MapGet("/health", () => Results.Ok(new { status = "ok", service = "Bai07 Local API" }));

app.MapPost("/auth/token", async (HttpRequest request, DataStore store, TokenService tokens) =>
{
    if (!request.HasFormContentType)
    {
        return Results.BadRequest(new ErrorResponse
        {
            Detail = "Body phải là application/x-www-form-urlencoded."
        });
    }

    var form = await request.ReadFormAsync();
    var tenDangNhap = form["username"].ToString().Trim();
    var matKhau = form["password"].ToString();

    if (tenDangNhap.Length == 0 || matKhau.Length == 0)
    {
        return Results.BadRequest(new ErrorResponse
        {
            Detail = "Thiếu tên đăng nhập hoặc mật khẩu."
        });
    }

    var user = store.KiemTraDangNhap(tenDangNhap, matKhau);
    if (user == null)
    {
        return Results.Json(new ErrorResponse
        {
            Detail = "Tên đăng nhập hoặc mật khẩu không đúng."
        }, statusCode: StatusCodes.Status401Unauthorized);
    }

    return Results.Ok(new AuthResponse
    {
        AccessToken = tokens.TaoToken(user),
        TokenType = "Bearer",
        ExpiresIn = tokens.ThoiHanGiay
    });
});

app.MapPost("/api/v1/user/signup", (SignupRequest? yeuCau, DataStore store) =>
{
    if (yeuCau == null)
    {
        return Results.BadRequest(new ErrorResponse { Detail = "Thiếu dữ liệu đăng ký." });
    }

    var loi = KiemTraDangKy(yeuCau);
    if (loi != null)
    {
        return Results.BadRequest(new ErrorResponse { Detail = loi });
    }

    var ketQua = store.DangKy(yeuCau);
    if (!ketQua.Ok)
    {
        return Results.Conflict(new ErrorResponse { Detail = ketQua.Loi });
    }

    return Results.Created("/api/v1/user/" + ketQua.User!.Id, ketQua.User);
});

app.MapGet("/api/v1/user/me", (HttpContext context, DataStore store, TokenService tokens) =>
{
    var userId = LayUserId(context, tokens);
    if (userId == null)
    {
        return Results.Unauthorized();
    }

    var user = store.LayNguoiDung(userId.Value);
    return user == null
        ? Results.NotFound(new ErrorResponse { Detail = "Không tìm thấy người dùng." })
        : Results.Ok(user);
});

app.MapPost("/api/v1/monan/all", (PageRequest? yeuCau, DataStore store) =>
{
    var trang = ChuanHoaTrang(yeuCau);
    return Results.Ok(store.LayDanhSachMonAn(null, trang.Current, trang.PageSize));
});

app.MapPost("/api/v1/monan/my-dishes",
    (PageRequest? yeuCau, HttpContext context, DataStore store, TokenService tokens) =>
{
    var userId = LayUserId(context, tokens);
    if (userId == null)
    {
        return Results.Unauthorized();
    }

    var trang = ChuanHoaTrang(yeuCau);
    return Results.Ok(store.LayDanhSachMonAn(userId, trang.Current, trang.PageSize));
});

app.MapPost("/api/v1/monan/add",
    (AddDishRequest? yeuCau, HttpContext context, DataStore store, TokenService tokens) =>
{
    var userId = LayUserId(context, tokens);
    if (userId == null)
    {
        return Results.Unauthorized();
    }

    if (yeuCau == null)
    {
        return Results.BadRequest(new ErrorResponse { Detail = "Thiếu dữ liệu món ăn." });
    }

    if (string.IsNullOrWhiteSpace(yeuCau.TenMonAn))
    {
        return Results.BadRequest(new ErrorResponse { Detail = "Chưa nhập tên món ăn." });
    }

    if (yeuCau.Gia <= 0)
    {
        return Results.BadRequest(new ErrorResponse { Detail = "Giá phải lớn hơn 0." });
    }

    return Results.Ok(store.ThemMonAn(userId.Value, yeuCau));
});

app.MapDelete("/api/v1/monan/{id:int}",
    (int id, HttpContext context, DataStore store, TokenService tokens) =>
{
    var userId = LayUserId(context, tokens);
    if (userId == null)
    {
        return Results.Unauthorized();
    }

    var ketQua = store.XoaMonAn(userId.Value, id);
    if (ketQua.NotFound)
    {
        return Results.NotFound(new ErrorResponse { Detail = "Không tìm thấy món ăn." });
    }

    if (ketQua.Forbidden)
    {
        return Results.Json(new ErrorResponse
        {
            Detail = "Bạn không có quyền xóa món ăn này."
        }, statusCode: StatusCodes.Status403Forbidden);
    }

    return Results.NoContent();
});

app.Run();

static int? LayUserId(HttpContext context, TokenService tokens)
{
    var header = context.Request.Headers.Authorization.ToString();
    const string tienTo = "Bearer ";
    if (!header.StartsWith(tienTo, StringComparison.OrdinalIgnoreCase))
    {
        return null;
    }

    return tokens.DocToken(header[tienTo.Length..].Trim());
}

static PageRequest ChuanHoaTrang(PageRequest? yeuCau)
{
    var trang = yeuCau ?? new PageRequest();
    trang.Current = Math.Max(1, trang.Current);
    trang.PageSize = Math.Clamp(trang.PageSize, 1, 100);
    return trang;
}

static string? KiemTraDangKy(SignupRequest yeuCau)
{
    var tenDangNhap = (yeuCau.Username ?? string.Empty).Trim();
    if (tenDangNhap.Length < 3 || tenDangNhap.Length > 50)
    {
        return "Tên đăng nhập phải từ 3 đến 50 ký tự.";
    }

    if (tenDangNhap.Contains(' '))
    {
        return "Tên đăng nhập không được có khoảng trắng.";
    }

    var email = (yeuCau.Email ?? string.Empty).Trim();
    if (email.Length == 0 || !email.Contains('@') || email.Contains(' '))
    {
        return "Email không hợp lệ.";
    }

    var matKhau = yeuCau.Password ?? string.Empty;
    if (matKhau.Length < 6)
    {
        return "Mật khẩu phải có ít nhất 6 ký tự.";
    }

    if (!string.IsNullOrWhiteSpace(yeuCau.Birthday))
    {
        if (!DateOnly.TryParseExact(yeuCau.Birthday.Trim(), "yyyy-MM-dd",
                CultureInfo.InvariantCulture, DateTimeStyles.None, out var ngaySinh))
        {
            return "Ngày sinh phải có dạng yyyy-MM-dd.";
        }

        if (ngaySinh > DateOnly.FromDateTime(DateTime.Today))
        {
            return "Ngày sinh không được ở tương lai.";
        }
    }

    return null;
}
