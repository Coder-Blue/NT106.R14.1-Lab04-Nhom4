namespace NT106.R14._1_Lab04_Nhom4.Bai07;

public partial class QuanLyMonAnForm : Form
{
    private const int SoDongMoiTrang = 10;

    private int trangCuaToi = 1;
    private int tongCuaToi = 0;
    private int trangTatCa = 1;
    private int tongTatCa = 0;
    private bool dangTaiCuaToi = false;
    private bool dangTaiTatCa = false;

    public QuanLyMonAnForm()
    {
        InitializeComponent();
        lblNguoiDung.Text = "Xin chào, " + PhienDangNhap.TenDangNhap;
    }

    private async void QuanLyMonAnForm_Load(object sender, EventArgs e)
    {
        ChuanBiBang(dgvCuaToi);
        ChuanBiBang(dgvTatCa);
        await TaiCuaToiAsync();
        await TaiTatCaAsync();
    }

    private void ChuanBiBang(DataGridView bang)
    {
        bang.AutoGenerateColumns = false;
        bang.Columns.Clear();
        bang.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Tên món ăn",
            FillWeight = 28
        });
        bang.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Giá",
            FillWeight = 14
        });
        bang.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Địa chỉ",
            FillWeight = 24
        });
        bang.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Người đóng góp",
            FillWeight = 17
        });
        bang.Columns.Add(new DataGridViewTextBoxColumn
        {
            HeaderText = "Mô tả",
            FillWeight = 27
        });
    }

    private void HienThiDanhSach(DataGridView bang, List<MonAn> danhSach)
    {
        bang.Rows.Clear();
        foreach (var mon in danhSach)
        {
            var chiSo = bang.Rows.Add(
                mon.TenMonAn,
                mon.Gia.ToString("N0") + " đ",
                mon.DiaChi,
                mon.NguoiDongGop,
                mon.MoTa);
            bang.Rows[chiSo].Tag = mon;
        }

        if (bang.Rows.Count > 0)
        {
            bang.Rows[0].Selected = true;
            bang.CurrentCell = bang.Rows[0].Cells[0];
        }

        if (bang == dgvCuaToi)
        {
            HienThiChiTiet(dgvCuaToi, picCuaToi, lblChiTietCuaToi);
        }
        else if (bang == dgvTatCa)
        {
            HienThiChiTiet(dgvTatCa, picTatCa, lblChiTietTatCa);
        }
    }

    private void dgvCuaToi_SelectionChanged(object sender, EventArgs e)
    {
        HienThiChiTiet(dgvCuaToi, picCuaToi, lblChiTietCuaToi);
    }

    private void dgvTatCa_SelectionChanged(object sender, EventArgs e)
    {
        HienThiChiTiet(dgvTatCa, picTatCa, lblChiTietTatCa);
    }

    private void HienThiChiTiet(DataGridView bang, PictureBox pic, Label lbl)
    {
        var mon = bang.CurrentRow?.Tag as MonAn;
        if (mon == null)
        {
            lbl.Text = string.Empty;
            pic.Tag = null;
            var hinhCu = pic.Image;
            pic.Image = null;
            hinhCu?.Dispose();
            return;
        }

        lbl.Text =
            $"{mon.TenMonAn}\r\n" +
            $"Giá: {mon.Gia:N0} đ\r\n" +
            $"Địa chỉ: {mon.DiaChi}\r\n" +
            $"Đóng góp: {mon.NguoiDongGop}\r\n\r\n" +
            mon.MoTa;

        HienThiHinh(pic, mon);
    }

    private void HienThiHinh(PictureBox pic, MonAn mon)
    {
        pic.Tag = mon;
        var hinhCu = pic.Image;
        pic.Image = AnhMonAnHelper.LayAnhCucBo(mon.TenMonAn);
        hinhCu?.Dispose();

        _ = TaiAnhTuXaVaoPictureBoxAsync(pic, mon);
    }

    private async Task TaiAnhTuXaVaoPictureBoxAsync(PictureBox pic, MonAn mon)
    {
        var anh = await AnhMonAnHelper.TaiAnhTuXaAsync(mon);
        if (anh == null)
        {
            return;
        }

        if (pic.IsDisposed || pic.Tag != mon)
        {
            anh.Dispose();
            return;
        }

        var hinhCu = pic.Image;
        pic.Image = anh;
        hinhCu?.Dispose();
    }

    private void CapNhatPhanTrangCuaToi()
    {
        var soTrang = Math.Max(1, (int)Math.Ceiling(tongCuaToi / (double)SoDongMoiTrang));
        lblTrangCuaToi.Text = $"Trang {trangCuaToi}/{soTrang}";
        btnTruocCuaToi.Enabled = trangCuaToi > 1;
        btnSauCuaToi.Enabled = trangCuaToi < soTrang;
    }

    private void CapNhatPhanTrangTatCa()
    {
        var soTrang = Math.Max(1, (int)Math.Ceiling(tongTatCa / (double)SoDongMoiTrang));
        lblTrangTatCa.Text = $"Trang {trangTatCa}/{soTrang}";
        btnTruocTatCa.Enabled = trangTatCa > 1;
        btnSauTatCa.Enabled = trangTatCa < soTrang;
    }

    private async Task TaiCuaToiAsync()
    {
        if (dangTaiCuaToi)
        {
            return;
        }

        dangTaiCuaToi = true;
        try
        {
            while (true)
            {
                lblThongBao.Text = "Đang tải món ăn của bạn...";
                var ketQua = await ApiHelper.LayDanhSachAsync(
                    "/api/v1/monan/my-dishes", trangCuaToi, SoDongMoiTrang);
                if (IsDisposed)
                {
                    return;
                }

                if (!ketQua.ThanhCong)
                {
                    lblThongBao.Text = ketQua.ThongBao;
                    return;
                }

                tongCuaToi = ketQua.Tong;
                if (ketQua.DanhSach.Count == 0 && trangCuaToi > 1)
                {
                    trangCuaToi--;
                    continue;
                }

                HienThiDanhSach(dgvCuaToi, ketQua.DanhSach);
                CapNhatPhanTrangCuaToi();
                lblThongBao.Text = $"Có {tongCuaToi} món ăn do bạn đóng góp.";
                return;
            }
        }
        finally
        {
            dangTaiCuaToi = false;
        }
    }

    private async Task TaiTatCaAsync()
    {
        if (dangTaiTatCa)
        {
            return;
        }

        dangTaiTatCa = true;
        try
        {
            while (true)
            {
                lblThongBao.Text = "Đang tải món ăn cộng đồng...";
                var ketQua = await ApiHelper.LayDanhSachAsync(
                    "/api/v1/monan/all", trangTatCa, SoDongMoiTrang);
                if (IsDisposed)
                {
                    return;
                }

                if (!ketQua.ThanhCong)
                {
                    lblThongBao.Text = ketQua.ThongBao;
                    return;
                }

                tongTatCa = ketQua.Tong;
                if (ketQua.DanhSach.Count == 0 && trangTatCa > 1)
                {
                    trangTatCa--;
                    continue;
                }

                HienThiDanhSach(dgvTatCa, ketQua.DanhSach);
                CapNhatPhanTrangTatCa();
                lblThongBao.Text = $"Cộng đồng có {tongTatCa} món ăn.";
                return;
            }
        }
        finally
        {
            dangTaiTatCa = false;
        }
    }

    private async void btnLamMoiCuaToi_Click(object sender, EventArgs e)
    {
        await TaiCuaToiAsync();
    }

    private async void btnLamMoiTatCa_Click(object sender, EventArgs e)
    {
        await TaiTatCaAsync();
    }

    private async void btnTruocCuaToi_Click(object sender, EventArgs e)
    {
        if (trangCuaToi > 1)
        {
            trangCuaToi--;
            await TaiCuaToiAsync();
        }
    }

    private async void btnSauCuaToi_Click(object sender, EventArgs e)
    {
        trangCuaToi++;
        await TaiCuaToiAsync();
    }

    private async void btnTruocTatCa_Click(object sender, EventArgs e)
    {
        if (trangTatCa > 1)
        {
            trangTatCa--;
            await TaiTatCaAsync();
        }
    }

    private async void btnSauTatCa_Click(object sender, EventArgs e)
    {
        trangTatCa++;
        await TaiTatCaAsync();
    }

    private async void btnXoa_Click(object sender, EventArgs e)
    {
        var monDangChon = dgvCuaToi.CurrentRow?.Tag as MonAn;
        if (monDangChon == null)
        {
            MessageBox.Show(this, "Hãy chọn món ăn cần xóa.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var id = monDangChon.Id;
        var tenMon = monDangChon.TenMonAn;
        if (MessageBox.Show(this, "Xóa món \"" + tenMon + "\"?", "Xác nhận",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
        {
            return;
        }

        btnXoa.Enabled = false;

        try
        {
            var ketQua = await ApiHelper.XoaMonAnAsync(id);
            MessageBox.Show(this, ketQua.ThongBao, "Thông báo",
                MessageBoxButtons.OK, ketQua.ThanhCong ? MessageBoxIcon.Information : MessageBoxIcon.Error);

            if (ketQua.ThanhCong)
            {
                await TaiCuaToiAsync();
                await TaiTatCaAsync();
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                btnXoa.Enabled = true;
            }
        }
    }

    private async void btnRandomCuaToi_Click(object sender, EventArgs e)
    {
        await HienThiMonNgauNhienAsync(true);
    }

    private async void btnRandomTatCa_Click(object sender, EventArgs e)
    {
        await HienThiMonNgauNhienAsync(false);
    }

    private async Task HienThiMonNgauNhienAsync(bool cuaToi)
    {
        btnRandomCuaToi.Enabled = false;
        btnRandomTatCa.Enabled = false;
        lblThongBao.Text = "Đang chọn món ngẫu nhiên...";

        try
        {
            var ketQua = await ApiHelper.LayMonAnNgauNhienAsync(cuaToi);
            if (IsDisposed)
            {
                return;
            }

            if (ketQua.Mon == null)
            {
                lblThongBao.Text = ketQua.ThongBao;
                MessageBox.Show(this, ketQua.ThongBao, "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            lblThongBao.Text = "Hôm nay ăn: " + ketQua.Mon.TenMonAn;
            using var form = new FormMonNgauNhien(ketQua.Mon);
            form.ShowDialog(this);
        }
        finally
        {
            if (!IsDisposed)
            {
                btnRandomCuaToi.Enabled = true;
                btnRandomTatCa.Enabled = true;
            }
        }
    }

    private async void btnThem_Click(object sender, EventArgs e)
    {
        var tenMonAn = txtTenMonAn.Text.Trim();
        if (tenMonAn.Length == 0)
        {
            MessageBox.Show(this, "Chưa nhập tên món ăn.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTenMonAn.Focus();
            return;
        }

        if (!decimal.TryParse(txtGia.Text.Trim(), out var gia) || gia <= 0)
        {
            MessageBox.Show(this, "Giá phải là số lớn hơn 0.", "Thông báo",
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtGia.Focus();
            return;
        }

        btnThem.Enabled = false;
        lblThongBao.Text = "Đang thêm món ăn...";

        try
        {
            var ketQua = await ApiHelper.ThemMonAnAsync(
                tenMonAn, txtMoTa.Text.Trim(), txtHinhAnh.Text.Trim(), gia, txtDiaChi.Text.Trim());
            if (IsDisposed)
            {
                return;
            }

            MessageBox.Show(this, ketQua.ThongBao, "Thông báo",
                MessageBoxButtons.OK, ketQua.ThanhCong ? MessageBoxIcon.Information : MessageBoxIcon.Error);
            if (!ketQua.ThanhCong)
            {
                lblThongBao.Text = ketQua.ThongBao;
                return;
            }

            txtTenMonAn.Clear();
            txtMoTa.Clear();
            txtHinhAnh.Clear();
            txtGia.Clear();
            txtDiaChi.Clear();

            trangCuaToi = 1;
            trangTatCa = 1;
            await TaiCuaToiAsync();
            await TaiTatCaAsync();
            tabControl.SelectedTab = tabCuaToi;
        }
        finally
        {
            if (!IsDisposed)
            {
                btnThem.Enabled = true;
            }
        }
    }
}
