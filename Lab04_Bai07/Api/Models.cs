using System.Text.Json.Serialization;

namespace NT106.R14._1_Lab04_Nhom4.Bai07.Api;

public class DuLieu
{
    public List<UserRecord> Users = new List<UserRecord>();
    public List<MonAnRecord> Dishes = new List<MonAnRecord>();
    public int NextUserId = 1;
    public int NextDishId = 1;
}

public class UserRecord
{
    public int Id = 0;
    public string Username = string.Empty;
    public string Email = string.Empty;
    public string PasswordHash = string.Empty;
    public string PasswordSalt = string.Empty;
    public string FirstName = string.Empty;
    public string LastName = string.Empty;
    public string? Birthday;
    public DateTime CreatedAt = DateTime.UtcNow;
}

public class MonAnRecord
{
    public int Id = 0;
    public string TenMonAn = string.Empty;
    public double Gia = 0;
    public string MoTa = string.Empty;
    public string HinhAnh = string.Empty;
    public string DiaChi = string.Empty;
    public string NguoiDongGop = string.Empty;
    public int UserId = 0;
    public DateTime CreatedAt = DateTime.UtcNow;
}

public class UserResponse
{
    [JsonPropertyName("id")]
    public int Id = 0;

    [JsonPropertyName("username")]
    public string Username = string.Empty;

    [JsonPropertyName("email")]
    public string Email = string.Empty;

    [JsonPropertyName("first_name")]
    public string FirstName = string.Empty;

    [JsonPropertyName("last_name")]
    public string LastName = string.Empty;

    [JsonPropertyName("birthday")]
    public string? Birthday;
}

public class MonAnResponse
{
    [JsonPropertyName("id")]
    public int Id = 0;

    [JsonPropertyName("ten_mon_an")]
    public string TenMonAn = string.Empty;

    [JsonPropertyName("gia")]
    public double Gia = 0;

    [JsonPropertyName("mo_ta")]
    public string MoTa = string.Empty;

    [JsonPropertyName("hinh_anh")]
    public string HinhAnh = string.Empty;

    [JsonPropertyName("dia_chi")]
    public string DiaChi = string.Empty;

    [JsonPropertyName("nguoi_dong_gop")]
    public string NguoiDongGop = string.Empty;
}

public class SignupRequest
{
    [JsonPropertyName("username")]
    public string Username = string.Empty;

    [JsonPropertyName("email")]
    public string Email = string.Empty;

    [JsonPropertyName("password")]
    public string Password = string.Empty;

    [JsonPropertyName("first_name")]
    public string FirstName = string.Empty;

    [JsonPropertyName("last_name")]
    public string LastName = string.Empty;

    [JsonPropertyName("birthday")]
    public string? Birthday;
}

public class AddDishRequest
{
    [JsonPropertyName("ten_mon_an")]
    public string TenMonAn = string.Empty;

    [JsonPropertyName("gia")]
    public double Gia = 0;

    [JsonPropertyName("mo_ta")]
    public string MoTa = string.Empty;

    [JsonPropertyName("hinh_anh")]
    public string HinhAnh = string.Empty;

    [JsonPropertyName("dia_chi")]
    public string DiaChi = string.Empty;
}

public class PageRequest
{
    [JsonPropertyName("current")]
    public int Current = 1;

    [JsonPropertyName("pageSize")]
    public int PageSize = 10;
}

public class PaginationResponse
{
    [JsonPropertyName("current")]
    public int Current = 1;

    [JsonPropertyName("pageSize")]
    public int PageSize = 10;

    [JsonPropertyName("total")]
    public int Total = 0;
}

public class PagedResponse<T>
{
    [JsonPropertyName("data")]
    public List<T> Data = new List<T>();

    [JsonPropertyName("pagination")]
    public PaginationResponse Pagination = new PaginationResponse();
}

public class AuthResponse
{
    [JsonPropertyName("access_token")]
    public string AccessToken = string.Empty;

    [JsonPropertyName("token_type")]
    public string TokenType = "Bearer";

    [JsonPropertyName("expires_in")]
    public int ExpiresIn = 0;
}

public class ErrorResponse
{
    [JsonPropertyName("detail")]
    public string Detail = string.Empty;
}
