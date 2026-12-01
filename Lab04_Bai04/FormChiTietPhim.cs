using System.Diagnostics;

namespace NT106.R14._1_Lab04_Nhom4.Bai04;

public partial class FormChiTietPhim : Form
{
    private readonly Phim phim;
    private string? trailer;

    public FormChiTietPhim(Phim phim)
    {
        InitializeComponent();
        this.phim = phim;
        Text = "Chi tiết phim - " + phim.TenPhim;
        HienThiTomTat();
    }

    private void HienThiTomTat()
    {
        lblTenPhim.Text = phim.TenPhim;
        var dong = new List<string>();
        ThemDong(dong, "Thể loại", phim.TheLoai);
        ThemDong(dong, "Thời lượng", phim.ThoiLuong);
        lblThongTin.Text = dong.Count > 0 ? string.Join(Environment.NewLine, dong) : "Đang tải thông tin...";
        TaiAnh(phim.HinhAnh);
    }

    private async void FormChiTietPhim_Load(object sender, EventArgs e)
    {
        if (phim.ChiTiet != null && phim.ChiTiet.CoThongTin)
        {
            HienThiChiTiet(phim.ChiTiet);
            lblTrangThai.Text = "Thông tin chi tiết đã được tải trước đó.";
            return;
        }

        lblTrangThai.Text = "Đang tải thông tin chi tiết từ betacinemas.vn...";
        try
        {
            var chiTiet = await PhimScraper.TaiChiTietAsync(phim.DuongDanChiTiet);
            if (IsDisposed)
            {
                return;
            }

            if (!chiTiet.CoThongTin)
            {
                lblTrangThai.Text = "Trang chi tiết không có dữ liệu. Bạn vẫn có thể chọn phim để đặt vé.";
                txtMoTa.Text = "Không đọc được thông tin chi tiết từ trang phim.";
                return;
            }

            phim.ChiTiet = chiTiet;
            HienThiChiTiet(chiTiet);
            lblTrangThai.Text = "Đã tải đầy đủ thông tin chi tiết.";
        }
        catch (Exception ex)
        {
            if (IsDisposed)
            {
                return;
            }

            lblTrangThai.Text = "Không tải được chi tiết. Bạn vẫn có thể chọn phim để đặt vé.";
            txtMoTa.Text = "Lỗi tải chi tiết: " + ex.Message;
        }
    }

    private void HienThiChiTiet(PhimChiTiet chiTiet)
    {
        if (!string.IsNullOrWhiteSpace(chiTiet.TenPhim))
        {
            lblTenPhim.Text = chiTiet.TenPhim;
            Text = "Chi tiết phim - " + chiTiet.TenPhim;
        }

        var dong = new List<string>();
        var doTuoi = string.IsNullOrWhiteSpace(chiTiet.DoTuoi) ? "" : $" ({chiTiet.DoTuoi})";
        ThemDong(dong, "Thể loại", chiTiet.TheLoai + doTuoi);
        ThemDong(dong, "Thời lượng", chiTiet.ThoiLuong);
        ThemDong(dong, "Ngày khởi chiếu", chiTiet.NgayKhoiChieu);
        ThemDong(dong, "Đạo diễn", chiTiet.DaoDien);
        ThemDong(dong, "Diễn viên", chiTiet.DienVien);
        ThemDong(dong, "Ngôn ngữ", chiTiet.NgonNgu);
        foreach (var muc in chiTiet.ThongTinKhac)
        {
            ThemDong(dong, muc.Key, muc.Value);
        }

        lblThongTin.Text = dong.Count > 0
            ? string.Join(Environment.NewLine, dong)
            : "Trang chi tiết không cung cấp thông tin thêm.";

        txtMoTa.Text = string.IsNullOrWhiteSpace(chiTiet.MoTa)
            ? "Trang chi tiết không có mô tả cho phim này."
            : chiTiet.MoTa;
        txtMoTa.SelectionLength = 0;
        txtMoTa.SelectionStart = 0;

        TaiAnh(chiTiet.HinhAnh);

        trailer = chiTiet.Trailer;
        lnkTrailer.Visible = !string.IsNullOrWhiteSpace(trailer);
    }

    private void TaiAnh(string duongDanAnh)
    {
        if (string.IsNullOrWhiteSpace(duongDanAnh))
        {
            return;
        }

        try
        {
            picPoster.LoadAsync(duongDanAnh);
        }
        catch
        {
            // Ảnh lỗi thì để khung xám, không chặn việc xem thông tin.
        }
    }

    private static void ThemDong(ICollection<string> dong, string nhan, string? giaTri)
    {
        if (!string.IsNullOrWhiteSpace(giaTri))
        {
            dong.Add($"{nhan}: {giaTri}");
        }
    }

    private void lnkTrailer_LinkClicked(object sender, LinkLabelLinkClickedEventArgs e)
    {
        MoBangTrinhDuyet(trailer);
    }

    private void btnMoWeb_Click(object sender, EventArgs e)
    {
        MoBangTrinhDuyet(phim.DuongDanChiTiet);
    }

    private static void MoBangTrinhDuyet(string? duongDan)
    {
        if (string.IsNullOrWhiteSpace(duongDan))
        {
            return;
        }

        try
        {
            Process.Start(new ProcessStartInfo(duongDan) { UseShellExecute = true });
        }
        catch (Exception ex)
        {
            MessageBox.Show("Không mở được trình duyệt.\n\n" + ex.Message, "Lỗi",
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
    }
}
