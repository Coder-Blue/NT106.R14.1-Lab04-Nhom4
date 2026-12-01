using System.Security.Cryptography;
using System.Text.Json;

namespace NT106.R14._1_Lab04_Nhom4.Bai07.Api;

public class DataStore
{
    private const int SoVongBam = 100_000;

    private readonly object khoa = new object();
    private readonly string duongDan;
    private readonly JsonSerializerOptions jsonOptions = new JsonSerializerOptions
    {
        WriteIndented = true,
        IncludeFields = true,
        PropertyNameCaseInsensitive = true
    };

    private readonly DuLieu duLieu;

    public string DuongDan => duongDan;

    public DataStore()
    {
        duongDan = Environment.GetEnvironmentVariable("BAI07_DATA_PATH")
            ?? Path.Combine(AppContext.BaseDirectory, "App_Data", "bai07-data.json");
        duLieu = DocDuLieu();
    }

    private DuLieu DocDuLieu()
    {
        if (File.Exists(duongDan))
        {
            try
            {
                var json = File.ReadAllText(duongDan);
                var ketQua = JsonSerializer.Deserialize<DuLieu>(json, jsonOptions);
                if (ketQua != null)
                {
                    ketQua.Users ??= new List<UserRecord>();
                    ketQua.Dishes ??= new List<MonAnRecord>();
                    ketQua.NextUserId = Math.Max(ketQua.NextUserId,
                        ketQua.Users.Count == 0 ? 1 : ketQua.Users.Max(u => u.Id) + 1);
                    ketQua.NextDishId = Math.Max(ketQua.NextDishId,
                        ketQua.Dishes.Count == 0 ? 1 : ketQua.Dishes.Max(m => m.Id) + 1);
                    return ketQua;
                }
            }
            catch (Exception ex)
            {
                Console.WriteLine("[DataStore] Không đọc được dữ liệu cũ: " + ex.Message);
                var saoLuu = duongDan + ".loi-" + DateTime.Now.ToString("yyyyMMddHHmmss");
                try
                {
                    File.Move(duongDan, saoLuu, true);
                    Console.WriteLine("[DataStore] Đã sao lưu file lỗi vào " + saoLuu);
                }
                catch
                {
                    // Không sao lưu được thì thôi, tạo dữ liệu mới.
                }
            }
        }

        var moi = TaoDuLieuMau();
        Luu(moi);
        return moi;
    }

    private static DuLieu TaoDuLieuMau()
    {
        var duLieu = new DuLieu();

        var demo = TaoNguoiDung(duLieu, "demo", "demo@example.com", "123456",
            "Nguyễn", "Demo", "2000-01-01");
        var an = TaoNguoiDung(duLieu, "an", "an@example.com", "123456",
            "Trần", "An", "2004-09-15");

        ThemMonAnMau(duLieu, demo.Id, "Phở bò", 35000,
            "Phở bò nóng hổi, nước dùng đậm đà.", "Phở Hà Nội", "");
        ThemMonAnMau(duLieu, demo.Id, "Bún riêu", 30000,
            "Bún riêu cua, ăn kèm rau sống.", "Quán bà Tư", "");
        ThemMonAnMau(duLieu, an.Id, "Cơm tấm sườn", 40000,
            "Cơm tấm sườn nướng, mỡ hành.", "Cơm tấm Ba Ghiền", "");
        ThemMonAnMau(duLieu, an.Id, "Gỏi cuốn", 25000,
            "Gỏi cuốn tôm thịt, chấm nước mắm.", "Quán nhỏ Sài Gòn", "");

        return duLieu;
    }

    private static UserRecord TaoNguoiDung(
        DuLieu duLieu, string tenDangNhap, string email, string matKhau,
        string ho, string ten, string? ngaySinh)
    {
        var (hash, salt) = BamMatKhau(matKhau);
        var user = new UserRecord
        {
            Id = duLieu.NextUserId++,
            Username = tenDangNhap,
            Email = email,
            PasswordHash = hash,
            PasswordSalt = salt,
            FirstName = ten,
            LastName = ho,
            Birthday = ngaySinh
        };
        duLieu.Users.Add(user);
        return user;
    }

    private static void ThemMonAnMau(
        DuLieu duLieu, int userId, string ten, double gia, string moTa, string diaChi, string hinhAnh)
    {
        var user = duLieu.Users.First(u => u.Id == userId);
        duLieu.Dishes.Add(new MonAnRecord
        {
            Id = duLieu.NextDishId++,
            TenMonAn = ten,
            Gia = gia,
            MoTa = moTa,
            DiaChi = diaChi,
            HinhAnh = hinhAnh,
            NguoiDongGop = user.Username,
            UserId = user.Id
        });
    }

    public (bool Ok, string Loi, UserResponse? User) DangKy(SignupRequest yeuCau)
    {
        lock (khoa)
        {
            var tenDangNhap = (yeuCau.Username ?? string.Empty).Trim();
            var email = (yeuCau.Email ?? string.Empty).Trim();

            if (duLieu.Users.Any(u =>
                u.Username.Equals(tenDangNhap, StringComparison.OrdinalIgnoreCase)))
            {
                return (false, "Tên đăng nhập đã tồn tại.", null);
            }

            if (duLieu.Users.Any(u =>
                u.Email.Equals(email, StringComparison.OrdinalIgnoreCase)))
            {
                return (false, "Email đã được dùng.", null);
            }

            var (hash, salt) = BamMatKhau(yeuCau.Password ?? string.Empty);
            var user = new UserRecord
            {
                Id = duLieu.NextUserId++,
                Username = tenDangNhap,
                Email = email,
                PasswordHash = hash,
                PasswordSalt = salt,
                FirstName = (yeuCau.FirstName ?? string.Empty).Trim(),
                LastName = (yeuCau.LastName ?? string.Empty).Trim(),
                Birthday = string.IsNullOrWhiteSpace(yeuCau.Birthday)
                    ? null
                    : yeuCau.Birthday.Trim()
            };
            duLieu.Users.Add(user);
            Luu(duLieu);
            return (true, string.Empty, TaoUserResponse(user));
        }
    }

    public UserRecord? KiemTraDangNhap(string tenDangNhap, string matKhau)
    {
        lock (khoa)
        {
            var user = duLieu.Users.FirstOrDefault(u =>
                u.Username.Equals(tenDangNhap, StringComparison.OrdinalIgnoreCase));
            if (user == null || !KiemTraMatKhau(matKhau, user.PasswordHash, user.PasswordSalt))
            {
                return null;
            }

            return user;
        }
    }

    public UserResponse? LayNguoiDung(int id)
    {
        lock (khoa)
        {
            var user = duLieu.Users.FirstOrDefault(u => u.Id == id);
            return user == null ? null : TaoUserResponse(user);
        }
    }

    public PagedResponse<MonAnResponse> LayDanhSachMonAn(int? userId, int current, int pageSize)
    {
        lock (khoa)
        {
            var truyVan = duLieu.Dishes.AsEnumerable();
            if (userId != null)
            {
                truyVan = truyVan.Where(m => m.UserId == userId.Value);
            }

            var tong = truyVan.Count();
            var danhSach = truyVan
                .OrderByDescending(m => m.Id)
                .Skip((current - 1) * pageSize)
                .Take(pageSize)
                .Select(TaoMonAnResponse)
                .ToList();

            return new PagedResponse<MonAnResponse>
            {
                Data = danhSach,
                Pagination = new PaginationResponse
                {
                    Current = current,
                    PageSize = pageSize,
                    Total = tong
                }
            };
        }
    }

    public MonAnResponse ThemMonAn(int userId, AddDishRequest yeuCau)
    {
        lock (khoa)
        {
            var user = duLieu.Users.First(u => u.Id == userId);
            var mon = new MonAnRecord
            {
                Id = duLieu.NextDishId++,
                TenMonAn = (yeuCau.TenMonAn ?? string.Empty).Trim(),
                Gia = yeuCau.Gia,
                MoTa = (yeuCau.MoTa ?? string.Empty).Trim(),
                HinhAnh = (yeuCau.HinhAnh ?? string.Empty).Trim(),
                DiaChi = (yeuCau.DiaChi ?? string.Empty).Trim(),
                NguoiDongGop = user.Username,
                UserId = user.Id
            };
            duLieu.Dishes.Add(mon);
            Luu(duLieu);
            return TaoMonAnResponse(mon);
        }
    }

    public (bool NotFound, bool Forbidden) XoaMonAn(int userId, int id)
    {
        lock (khoa)
        {
            var mon = duLieu.Dishes.FirstOrDefault(m => m.Id == id);
            if (mon == null)
            {
                return (true, false);
            }

            if (mon.UserId != userId)
            {
                return (false, true);
            }

            duLieu.Dishes.Remove(mon);
            Luu(duLieu);
            return (false, false);
        }
    }

    private void Luu(DuLieu duLieu)
    {
        var thuMuc = Path.GetDirectoryName(duongDan);
        if (!string.IsNullOrWhiteSpace(thuMuc))
        {
            Directory.CreateDirectory(thuMuc);
        }

        var tam = duongDan + ".tmp";
        File.WriteAllText(tam, JsonSerializer.Serialize(duLieu, jsonOptions));
        File.Move(tam, duongDan, true);
    }

    private static UserResponse TaoUserResponse(UserRecord user)
    {
        return new UserResponse
        {
            Id = user.Id,
            Username = user.Username,
            Email = user.Email,
            FirstName = user.FirstName,
            LastName = user.LastName,
            Birthday = user.Birthday
        };
    }

    private static MonAnResponse TaoMonAnResponse(MonAnRecord mon)
    {
        return new MonAnResponse
        {
            Id = mon.Id,
            TenMonAn = mon.TenMonAn,
            Gia = mon.Gia,
            MoTa = mon.MoTa,
            HinhAnh = mon.HinhAnh,
            DiaChi = mon.DiaChi,
            NguoiDongGop = mon.NguoiDongGop
        };
    }

    private static (string Hash, string Salt) BamMatKhau(string matKhau)
    {
        var salt = RandomNumberGenerator.GetBytes(16);
        var hash = Rfc2898DeriveBytes.Pbkdf2(
            matKhau, salt, SoVongBam, HashAlgorithmName.SHA256, 32);
        return (Convert.ToBase64String(hash), Convert.ToBase64String(salt));
    }

    private static bool KiemTraMatKhau(string matKhau, string hash, string salt)
    {
        try
        {
            var saltBytes = Convert.FromBase64String(salt);
            var hashBytes = Convert.FromBase64String(hash);
            var tinh = Rfc2898DeriveBytes.Pbkdf2(
                matKhau, saltBytes, SoVongBam, HashAlgorithmName.SHA256, hashBytes.Length);
            return CryptographicOperations.FixedTimeEquals(tinh, hashBytes);
        }
        catch
        {
            return false;
        }
    }
}
