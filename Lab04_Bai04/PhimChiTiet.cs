namespace NT106.R14._1_Lab04_Nhom4.Bai04;

/// <summary>
/// Toàn bộ thông tin đọc được từ trang chi tiết phim của betacinemas.vn.
/// </summary>
public class PhimChiTiet
{
    public string TenPhim = string.Empty;
    public string MoTa = string.Empty;
    public string DaoDien = string.Empty;
    public string DienVien = string.Empty;
    public string TheLoai = string.Empty;
    public string ThoiLuong = string.Empty;
    public string NgonNgu = string.Empty;
    public string NgayKhoiChieu = string.Empty;
    public string DoTuoi = string.Empty;
    public string HinhAnh = string.Empty;
    public string Trailer = string.Empty;

    /// <summary>Các dòng thông tin khác mà trang chi tiết có thêm (nếu có).</summary>
    public Dictionary<string, string> ThongTinKhac = new();

    public bool CoThongTin => !string.IsNullOrWhiteSpace(TenPhim) ||
                             !string.IsNullOrWhiteSpace(MoTa) ||
                             !string.IsNullOrWhiteSpace(DaoDien) ||
                             !string.IsNullOrWhiteSpace(DienVien);
}
