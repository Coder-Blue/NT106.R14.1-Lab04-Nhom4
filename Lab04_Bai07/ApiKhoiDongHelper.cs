using System.Diagnostics;

namespace NT106.R14._1_Lab04_Nhom4.Bai07;

public static class ApiKhoiDongHelper
{
    private static readonly object khoa = new object();
    private static readonly SemaphoreSlim cua = new SemaphoreSlim(1, 1);

    private static Process? tienTrinhApi;

    static ApiKhoiDongHelper()
    {
        Application.ApplicationExit += (_, _) => DungApi();
    }

    public static async Task<bool> DamBaoApiAsync()
    {
        if (await ApiHelper.KiemTraApiAsync())
        {
            return true;
        }

        await cua.WaitAsync();
        try
        {
            if (await ApiHelper.KiemTraApiAsync())
            {
                return true;
            }

            if (tienTrinhApi == null || tienTrinhApi.HasExited)
            {
                var duongDanProject = TimDuongDanProject();
                if (duongDanProject == null)
                {
                    return false;
                }

                tienTrinhApi?.Dispose();
                tienTrinhApi = BatDauApi(duongDanProject);
                if (tienTrinhApi == null)
                {
                    return false;
                }
            }

            for (var lan = 0; lan < 60; lan++)
            {
                if (await ApiHelper.KiemTraApiAsync())
                {
                    return true;
                }

                if (tienTrinhApi.HasExited)
                {
                    return false;
                }

                await Task.Delay(500);
            }

            return false;
        }
        finally
        {
            cua.Release();
        }
    }

    public static void DungApi()
    {
        lock (khoa)
        {
            if (tienTrinhApi == null)
            {
                return;
            }

            try
            {
                if (!tienTrinhApi.HasExited)
                {
                    tienTrinhApi.Kill(true);
                }
            }
            catch
            {
                // Không dừng được thì bỏ qua, lần sau health check sẽ xử lý.
            }

            tienTrinhApi.Dispose();
            tienTrinhApi = null;
        }
    }

    private static string? TimDuongDanProject()
    {
        var tuBien = Environment.GetEnvironmentVariable("BAI07_API_PROJECT");
        if (!string.IsNullOrWhiteSpace(tuBien) && File.Exists(tuBien))
        {
            return Path.GetFullPath(tuBien);
        }

        var thuMuc = new DirectoryInfo(AppContext.BaseDirectory);
        for (var lan = 0; lan < 8 && thuMuc != null; lan++, thuMuc = thuMuc.Parent)
        {
            var ungVien = Path.Combine(
                thuMuc.FullName, "Lab04_Bai07", "Api", "Lab04_Bai07.Api.csproj");
            if (File.Exists(ungVien))
            {
                return ungVien;
            }
        }

        return null;
    }

    private static Process? BatDauApi(string duongDanProject)
    {
        try
        {
            var thuMucApi = Path.GetDirectoryName(duongDanProject)!;
            var thuMucGoc = Path.GetFullPath(Path.Combine(thuMucApi, "..", ".."));
            var thongTin = new ProcessStartInfo
            {
                FileName = "dotnet",
                Arguments = $"run --project \"{duongDanProject}\" --no-launch-profile",
                WorkingDirectory = thuMucGoc,
                UseShellExecute = false,
                CreateNoWindow = true,
                RedirectStandardOutput = true,
                RedirectStandardError = true
            };

            var tienTrinh = new Process { StartInfo = thongTin };
            if (!tienTrinh.Start())
            {
                return null;
            }

            // Đọc hết output để process không bị chặn vì đầy buffer.
            _ = tienTrinh.StandardOutput.ReadToEndAsync();
            _ = tienTrinh.StandardError.ReadToEndAsync();
            return tienTrinh;
        }
        catch
        {
            return null;
        }
    }
}
