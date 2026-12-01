namespace NT106.R14._1_Lab04_Nhom4.Bai04;

public class Phim
{
    public string TenPhim = string.Empty;
    public string TheLoai = string.Empty;
    public string ThoiLuong = string.Empty;
    public string HinhAnh = string.Empty;
    public string DuongDanChiTiet = string.Empty;

    /// <summary>
    /// Thông tin chi tiết lấy từ trang chi-tiet-phim.htm. Null nghĩa là chưa tải.
    /// </summary>
    public PhimChiTiet? ChiTiet;
}
