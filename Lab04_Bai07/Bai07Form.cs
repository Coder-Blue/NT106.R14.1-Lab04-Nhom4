namespace NT106.R14._1_Lab04_Nhom4.Bai07;

public partial class Bai07Form : Form
{
    private QuanLyMonAnForm? formQuanLy;

    public Bai07Form()
    {
        InitializeComponent();
        Load += Bai07Form_Load;
        FormClosed += (_, _) => ApiKhoiDongHelper.DungApi();
        CapNhatTrangThai();
    }

    private async void Bai07Form_Load(object? sender, EventArgs e)
    {
        btnDangNhap.Enabled = false;
        btnDangKy.Enabled = false;
        lblTrangThai.Text = "Đang khởi động API local...";

        var thanhCong = false;
        try
        {
            thanhCong = await ApiKhoiDongHelper.DamBaoApiAsync();
        }
        catch
        {
            thanhCong = false;
        }

        if (IsDisposed)
        {
            return;
        }

        btnDangNhap.Enabled = true;
        btnDangKy.Enabled = true;
        CapNhatTrangThai();

        if (!thanhCong)
        {
            lblTrangThai.Text = "Không khởi động được API local.";
            MessageBox.Show(this,
                "Không khởi động được API local.\n\n" +
                "Chạy tay lệnh sau trong thư mục repo:\n" +
                "dotnet run --project Lab04_Bai07/Api",
                "Bài 07", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (!PhienDangNhap.DaDangNhap())
        {
            lblTrangThai.Text = "API local đã sẵn sàng. Chưa đăng nhập";
        }
    }

    private void CapNhatTrangThai()
    {
        var daDangNhap = PhienDangNhap.DaDangNhap();
        btnQuanLy.Enabled = daDangNhap;
        btnDangXuat.Enabled = daDangNhap;
        lblTrangThai.Text = daDangNhap
            ? "Xin chào, " + PhienDangNhap.TenDangNhap
            : "Chưa đăng nhập";
    }

    private void btnDangNhap_Click(object sender, EventArgs e)
    {
        using var form = new DangNhapForm();
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            CapNhatTrangThai();
        }
    }

    private void btnDangKy_Click(object sender, EventArgs e)
    {
        using var form = new DangKyForm();
        if (form.ShowDialog(this) == DialogResult.OK)
        {
            lblTrangThai.Text = "Đăng ký thành công, hãy đăng nhập.";
        }
    }

    private void btnQuanLy_Click(object sender, EventArgs e)
    {
        if (!PhienDangNhap.DaDangNhap())
        {
            MessageBox.Show(this, "Hãy đăng nhập trước khi quản lý món ăn.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (formQuanLy == null || formQuanLy.IsDisposed)
        {
            formQuanLy = new QuanLyMonAnForm();
            formQuanLy.FormClosed += (_, _) => formQuanLy = null;
            formQuanLy.Show(this);
            return;
        }

        formQuanLy.Activate();
    }

    private void btnDangXuat_Click(object sender, EventArgs e)
    {
        PhienDangNhap.DangXuat();

        if (formQuanLy != null && !formQuanLy.IsDisposed)
        {
            formQuanLy.Close();
        }

        CapNhatTrangThai();
    }
}
