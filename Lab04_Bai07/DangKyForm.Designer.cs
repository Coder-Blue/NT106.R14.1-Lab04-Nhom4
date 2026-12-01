namespace NT106.R14._1_Lab04_Nhom4.Bai07
{
    partial class DangKyForm
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            lblTieuDe = new Label();
            lblTenDangNhap = new Label();
            txtTenDangNhap = new TextBox();
            lblEmail = new Label();
            txtEmail = new TextBox();
            lblMatKhau = new Label();
            txtMatKhau = new TextBox();
            lblNhapLaiMatKhau = new Label();
            txtNhapLaiMatKhau = new TextBox();
            lblHo = new Label();
            txtHo = new TextBox();
            lblTen = new Label();
            txtTen = new TextBox();
            lblNgaySinh = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblThongBao = new Label();
            btnDangKy = new Button();
            btnHuy = new Button();
            SuspendLayout();
            //
            // lblTieuDe
            //
            lblTieuDe.AutoSize = true;
            lblTieuDe.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTieuDe.ForeColor = Color.FromArgb(35, 78, 120);
            lblTieuDe.Location = new Point(20, 15);
            lblTieuDe.Name = "lblTieuDe";
            lblTieuDe.Size = new Size(186, 25);
            lblTieuDe.TabIndex = 0;
            lblTieuDe.Text = "TẠO TÀI KHOẢN MỚI";
            //
            // lblTenDangNhap
            //
            lblTenDangNhap.AutoSize = true;
            lblTenDangNhap.Font = new Font("Segoe UI", 9F);
            lblTenDangNhap.Location = new Point(20, 50);
            lblTenDangNhap.Name = "lblTenDangNhap";
            lblTenDangNhap.Size = new Size(89, 15);
            lblTenDangNhap.TabIndex = 1;
            lblTenDangNhap.Text = "Tên đăng nhập";
            //
            // txtTenDangNhap
            //
            txtTenDangNhap.Font = new Font("Segoe UI", 10F);
            txtTenDangNhap.Location = new Point(20, 68);
            txtTenDangNhap.Name = "txtTenDangNhap";
            txtTenDangNhap.Size = new Size(400, 25);
            txtTenDangNhap.TabIndex = 2;
            //
            // lblEmail
            //
            lblEmail.AutoSize = true;
            lblEmail.Font = new Font("Segoe UI", 9F);
            lblEmail.Location = new Point(20, 102);
            lblEmail.Name = "lblEmail";
            lblEmail.Size = new Size(36, 15);
            lblEmail.TabIndex = 3;
            lblEmail.Text = "Email";
            //
            // txtEmail
            //
            txtEmail.Font = new Font("Segoe UI", 10F);
            txtEmail.Location = new Point(20, 120);
            txtEmail.Name = "txtEmail";
            txtEmail.Size = new Size(400, 25);
            txtEmail.TabIndex = 4;
            //
            // lblMatKhau
            //
            lblMatKhau.AutoSize = true;
            lblMatKhau.Font = new Font("Segoe UI", 9F);
            lblMatKhau.Location = new Point(20, 154);
            lblMatKhau.Name = "lblMatKhau";
            lblMatKhau.Size = new Size(57, 15);
            lblMatKhau.TabIndex = 5;
            lblMatKhau.Text = "Mật khẩu";
            //
            // txtMatKhau
            //
            txtMatKhau.Font = new Font("Segoe UI", 10F);
            txtMatKhau.Location = new Point(20, 172);
            txtMatKhau.Name = "txtMatKhau";
            txtMatKhau.Size = new Size(400, 25);
            txtMatKhau.TabIndex = 6;
            txtMatKhau.UseSystemPasswordChar = true;
            //
            // lblNhapLaiMatKhau
            //
            lblNhapLaiMatKhau.AutoSize = true;
            lblNhapLaiMatKhau.Font = new Font("Segoe UI", 9F);
            lblNhapLaiMatKhau.Location = new Point(20, 206);
            lblNhapLaiMatKhau.Name = "lblNhapLaiMatKhau";
            lblNhapLaiMatKhau.Size = new Size(104, 15);
            lblNhapLaiMatKhau.TabIndex = 7;
            lblNhapLaiMatKhau.Text = "Nhập lại mật khẩu";
            //
            // txtNhapLaiMatKhau
            //
            txtNhapLaiMatKhau.Font = new Font("Segoe UI", 10F);
            txtNhapLaiMatKhau.Location = new Point(20, 224);
            txtNhapLaiMatKhau.Name = "txtNhapLaiMatKhau";
            txtNhapLaiMatKhau.Size = new Size(400, 25);
            txtNhapLaiMatKhau.TabIndex = 8;
            txtNhapLaiMatKhau.UseSystemPasswordChar = true;
            //
            // lblHo
            //
            lblHo.AutoSize = true;
            lblHo.Font = new Font("Segoe UI", 9F);
            lblHo.Location = new Point(20, 258);
            lblHo.Name = "lblHo";
            lblHo.Size = new Size(21, 15);
            lblHo.TabIndex = 9;
            lblHo.Text = "Họ";
            //
            // txtHo
            //
            txtHo.Font = new Font("Segoe UI", 10F);
            txtHo.Location = new Point(20, 276);
            txtHo.Name = "txtHo";
            txtHo.Size = new Size(190, 25);
            txtHo.TabIndex = 10;
            //
            // lblTen
            //
            lblTen.AutoSize = true;
            lblTen.Font = new Font("Segoe UI", 9F);
            lblTen.Location = new Point(230, 258);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(27, 15);
            lblTen.TabIndex = 11;
            lblTen.Text = "Tên";
            //
            // txtTen
            //
            txtTen.Font = new Font("Segoe UI", 10F);
            txtTen.Location = new Point(230, 276);
            txtTen.Name = "txtTen";
            txtTen.Size = new Size(190, 25);
            txtTen.TabIndex = 12;
            //
            // lblNgaySinh
            //
            lblNgaySinh.AutoSize = true;
            lblNgaySinh.Font = new Font("Segoe UI", 9F);
            lblNgaySinh.Location = new Point(20, 308);
            lblNgaySinh.Name = "lblNgaySinh";
            lblNgaySinh.Size = new Size(137, 15);
            lblNgaySinh.TabIndex = 13;
            lblNgaySinh.Text = "Ngày sinh (không bắt buộc)";
            //
            // dtpNgaySinh
            //
            dtpNgaySinh.Checked = false;
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";
            dtpNgaySinh.Font = new Font("Segoe UI", 10F);
            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.Location = new Point(20, 326);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.ShowCheckBox = true;
            dtpNgaySinh.Size = new Size(190, 25);
            dtpNgaySinh.TabIndex = 14;
            dtpNgaySinh.Value = new DateTime(2000, 1, 1, 0, 0, 0, 0);
            //
            // lblThongBao
            //
            lblThongBao.Font = new Font("Segoe UI", 9F);
            lblThongBao.ForeColor = Color.FromArgb(190, 60, 60);
            lblThongBao.Location = new Point(20, 366);
            lblThongBao.Name = "lblThongBao";
            lblThongBao.Size = new Size(400, 36);
            lblThongBao.TabIndex = 15;
            //
            // btnDangKy
            //
            btnDangKy.BackColor = Color.FromArgb(51, 122, 183);
            btnDangKy.Cursor = Cursors.Hand;
            btnDangKy.FlatAppearance.BorderSize = 0;
            btnDangKy.FlatStyle = FlatStyle.Flat;
            btnDangKy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDangKy.ForeColor = Color.White;
            btnDangKy.Location = new Point(20, 410);
            btnDangKy.Name = "btnDangKy";
            btnDangKy.Size = new Size(190, 38);
            btnDangKy.TabIndex = 16;
            btnDangKy.Text = "Đăng ký";
            btnDangKy.UseVisualStyleBackColor = false;
            btnDangKy.Click += btnDangKy_Click;
            //
            // btnHuy
            //
            btnHuy.BackColor = Color.FromArgb(140, 140, 140);
            btnHuy.Cursor = Cursors.Hand;
            btnHuy.DialogResult = DialogResult.Cancel;
            btnHuy.FlatAppearance.BorderSize = 0;
            btnHuy.FlatStyle = FlatStyle.Flat;
            btnHuy.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnHuy.ForeColor = Color.White;
            btnHuy.Location = new Point(230, 410);
            btnHuy.Name = "btnHuy";
            btnHuy.Size = new Size(190, 38);
            btnHuy.TabIndex = 17;
            btnHuy.Text = "Hủy";
            btnHuy.UseVisualStyleBackColor = false;
            //
            // DangKyForm
            //
            AcceptButton = btnDangKy;
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnHuy;
            ClientSize = new Size(444, 470);
            Controls.Add(btnHuy);
            Controls.Add(btnDangKy);
            Controls.Add(lblThongBao);
            Controls.Add(dtpNgaySinh);
            Controls.Add(lblNgaySinh);
            Controls.Add(txtTen);
            Controls.Add(lblTen);
            Controls.Add(txtHo);
            Controls.Add(lblHo);
            Controls.Add(txtNhapLaiMatKhau);
            Controls.Add(lblNhapLaiMatKhau);
            Controls.Add(txtMatKhau);
            Controls.Add(lblMatKhau);
            Controls.Add(txtEmail);
            Controls.Add(lblEmail);
            Controls.Add(txtTenDangNhap);
            Controls.Add(lblTenDangNhap);
            Controls.Add(lblTieuDe);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "DangKyForm";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Đăng ký";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblTieuDe;
        private Label lblTenDangNhap;
        private TextBox txtTenDangNhap;
        private Label lblEmail;
        private TextBox txtEmail;
        private Label lblMatKhau;
        private TextBox txtMatKhau;
        private Label lblNhapLaiMatKhau;
        private TextBox txtNhapLaiMatKhau;
        private Label lblHo;
        private TextBox txtHo;
        private Label lblTen;
        private TextBox txtTen;
        private Label lblNgaySinh;
        private DateTimePicker dtpNgaySinh;
        private Label lblThongBao;
        private Button btnDangKy;
        private Button btnHuy;
    }
}
