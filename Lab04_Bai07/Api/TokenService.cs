using System.Security.Cryptography;
using System.Text;
using System.Text.Json;

namespace NT106.R14._1_Lab04_Nhom4.Bai07.Api;

public class TokenService
{
    private readonly byte[] khoa;
    private readonly int thoiHanGiay;

    public TokenService()
    {
        var biMat = Environment.GetEnvironmentVariable("BAI07_JWT_SECRET");
        if (string.IsNullOrWhiteSpace(biMat))
        {
            biMat = "NT106-Lab04-Bai07-Local-Api-Secret-2026";
        }

        khoa = Encoding.UTF8.GetBytes(biMat);
        thoiHanGiay = 8 * 60 * 60;
    }

    public int ThoiHanGiay => thoiHanGiay;

    public string TaoToken(UserRecord user)
    {
        var header = MaHoaBase64Url(JsonSerializer.SerializeToUtf8Bytes(new
        {
            alg = "HS256",
            typ = "JWT"
        }));

        var bayGio = DateTimeOffset.UtcNow.ToUnixTimeSeconds();
        var payload = MaHoaBase64Url(JsonSerializer.SerializeToUtf8Bytes(new
        {
            sub = user.Id.ToString(),
            unique_name = user.Username,
            iat = bayGio,
            exp = bayGio + thoiHanGiay
        }));

        var duLieu = header + "." + payload;
        var chuKy = MaHoaBase64Url(HMACSHA256.HashData(khoa, Encoding.ASCII.GetBytes(duLieu)));
        return duLieu + "." + chuKy;
    }

    public int? DocToken(string token)
    {
        var phan = token.Split('.');
        if (phan.Length != 3)
        {
            return null;
        }

        var duLieu = phan[0] + "." + phan[1];
        var chuKyDung = MaHoaBase64Url(HMACSHA256.HashData(khoa, Encoding.ASCII.GetBytes(duLieu)));
        if (!CryptographicOperations.FixedTimeEquals(
                Encoding.ASCII.GetBytes(chuKyDung),
                Encoding.ASCII.GetBytes(phan[2])))
        {
            return null;
        }

        try
        {
            var payload = JsonSerializer.Deserialize<JsonElement>(GiaiMaBase64Url(phan[1]));
            var hetHan = payload.GetProperty("exp").GetInt64();
            if (DateTimeOffset.UtcNow.ToUnixTimeSeconds() >= hetHan)
            {
                return null;
            }

            var sub = payload.GetProperty("sub").GetString();
            return int.TryParse(sub, out var id) ? id : null;
        }
        catch
        {
            return null;
        }
    }

    private static string MaHoaBase64Url(byte[] duLieu)
    {
        return Convert.ToBase64String(duLieu)
            .TrimEnd('=')
            .Replace('+', '-')
            .Replace('/', '_');
    }

    private static byte[] GiaiMaBase64Url(string chuoi)
    {
        var duLieu = chuoi.Replace('-', '+').Replace('_', '/');
        duLieu = (duLieu.Length % 4) switch
        {
            2 => duLieu + "==",
            3 => duLieu + "=",
            _ => duLieu
        };
        return Convert.FromBase64String(duLieu);
    }
}
