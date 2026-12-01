namespace NT106.R14._1_Lab04_Nhom4.Bai04
{
    partial class FormChiTietPhim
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
            picPoster = new PictureBox();
            lblTenPhim = new Label();
            lblThongTin = new Label();
            lblNoiDung = new Label();
            txtMoTa = new TextBox();
            lblTrangThai = new Label();
            lnkTrailer = new LinkLabel();
            btnChonMua = new Button();
            btnMoWeb = new Button();
            btnDong = new Button();
            ((System.ComponentModel.ISupportInitialize)picPoster).BeginInit();
            SuspendLayout();
            //
            // picPoster
            //
            picPoster.BackColor = Color.FromArgb(240, 240, 240);
            picPoster.BorderStyle = BorderStyle.FixedSingle;
            picPoster.Location = new Point(24, 24);
            picPoster.Name = "picPoster";
            picPoster.Size = new Size(250, 370);
            picPoster.SizeMode = PictureBoxSizeMode.Zoom;
            picPoster.TabIndex = 0;
            picPoster.TabStop = false;
            //
            // lblTenPhim
            //
            lblTenPhim.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
            lblTenPhim.ForeColor = Color.FromArgb(35, 78, 120);
            lblTenPhim.Location = new Point(300, 24);
            lblTenPhim.Name = "lblTenPhim";
            lblTenPhim.Size = new Size(616, 56);
            lblTenPhim.TabIndex = 1;
            lblTenPhim.Text = "Tên phim";
            //
            // lblThongTin
            //
            lblThongTin.Font = new Font("Segoe UI", 10F);
            lblThongTin.ForeColor = Color.FromArgb(60, 60, 60);
            lblThongTin.Location = new Point(300, 86);
            lblThongTin.Name = "lblThongTin";
            lblThongTin.Size = new Size(616, 190);
            lblThongTin.TabIndex = 2;
            lblThongTin.Text = "Đang tải thông tin...";
            //
            // lblNoiDung
            //
            lblNoiDung.AutoSize = true;
            lblNoiDung.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            lblNoiDung.ForeColor = Color.FromArgb(35, 78, 120);
            lblNoiDung.Location = new Point(300, 282);
            lblNoiDung.Name = "lblNoiDung";
            lblNoiDung.Size = new Size(113, 20);
            lblNoiDung.TabIndex = 3;
            lblNoiDung.Text = "Nội dung phim";
            //
            // txtMoTa
            //
            txtMoTa.BackColor = Color.White;
            txtMoTa.BorderStyle = BorderStyle.FixedSingle;
            txtMoTa.Font = new Font("Segoe UI", 10F);
            txtMoTa.Location = new Point(300, 308);
            txtMoTa.Multiline = true;
            txtMoTa.Name = "txtMoTa";
            txtMoTa.ReadOnly = true;
            txtMoTa.ScrollBars = ScrollBars.Vertical;
            txtMoTa.Size = new Size(616, 150);
            txtMoTa.TabIndex = 4;
            txtMoTa.Text = "Đang tải...";
            //
            // lblTrangThai
            //
            lblTrangThai.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblTrangThai.ForeColor = Color.FromArgb(120, 120, 120);
            lblTrangThai.Location = new Point(24, 404);
            lblTrangThai.Name = "lblTrangThai";
            lblTrangThai.Size = new Size(250, 70);
            lblTrangThai.TabIndex = 5;
            lblTrangThai.Text = "Đang tải thông tin chi tiết...";
            lblTrangThai.TextAlign = ContentAlignment.TopCenter;
            //
            // lnkTrailer
            //
            lnkTrailer.AutoSize = true;
            lnkTrailer.Font = new Font("Segoe UI", 10F);
            lnkTrailer.Location = new Point(300, 470);
            lnkTrailer.Name = "lnkTrailer";
            lnkTrailer.Size = new Size(118, 19);
            lnkTrailer.TabIndex = 6;
            lnkTrailer.TabStop = true;
            lnkTrailer.Text = "Xem trailer trên web";
            lnkTrailer.Visible = false;
            lnkTrailer.LinkClicked += lnkTrailer_LinkClicked;
            //
            // btnChonMua
            //
            btnChonMua.BackColor = Color.FromArgb(51, 122, 183);
            btnChonMua.Cursor = Cursors.Hand;
            btnChonMua.DialogResult = DialogResult.OK;
            btnChonMua.FlatAppearance.BorderSize = 0;
            btnChonMua.FlatStyle = FlatStyle.Flat;
            btnChonMua.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnChonMua.ForeColor = Color.White;
            btnChonMua.Location = new Point(300, 520);
            btnChonMua.Name = "btnChonMua";
            btnChonMua.Size = new Size(230, 48);
            btnChonMua.TabIndex = 7;
            btnChonMua.Text = "CHỌN PHIM & ĐẶT VÉ";
            btnChonMua.UseVisualStyleBackColor = false;
            //
            // btnMoWeb
            //
            btnMoWeb.BackColor = Color.FromArgb(240, 240, 240);
            btnMoWeb.Cursor = Cursors.Hand;
            btnMoWeb.FlatAppearance.BorderSize = 1;
            btnMoWeb.FlatStyle = FlatStyle.Flat;
            btnMoWeb.Font = new Font("Segoe UI", 10F);
            btnMoWeb.Location = new Point(544, 520);
            btnMoWeb.Name = "btnMoWeb";
            btnMoWeb.Size = new Size(170, 48);
            btnMoWeb.TabIndex = 8;
            btnMoWeb.Text = "Mở trang phim";
            btnMoWeb.UseVisualStyleBackColor = false;
            btnMoWeb.Click += btnMoWeb_Click;
            //
            // btnDong
            //
            btnDong.BackColor = Color.FromArgb(140, 140, 140);
            btnDong.Cursor = Cursors.Hand;
            btnDong.DialogResult = DialogResult.Cancel;
            btnDong.FlatAppearance.BorderSize = 0;
            btnDong.FlatStyle = FlatStyle.Flat;
            btnDong.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnDong.ForeColor = Color.White;
            btnDong.Location = new Point(728, 520);
            btnDong.Name = "btnDong";
            btnDong.Size = new Size(188, 48);
            btnDong.TabIndex = 9;
            btnDong.Text = "Đóng";
            btnDong.UseVisualStyleBackColor = false;
            //
            // FormChiTietPhim
            //
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            CancelButton = btnDong;
            ClientSize = new Size(940, 592);
            Controls.Add(btnDong);
            Controls.Add(btnMoWeb);
            Controls.Add(btnChonMua);
            Controls.Add(lnkTrailer);
            Controls.Add(lblTrangThai);
            Controls.Add(txtMoTa);
            Controls.Add(lblNoiDung);
            Controls.Add(lblThongTin);
            Controls.Add(lblTenPhim);
            Controls.Add(picPoster);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "FormChiTietPhim";
            StartPosition = FormStartPosition.CenterParent;
            Text = "Chi tiết phim";
            Load += FormChiTietPhim_Load;
            ((System.ComponentModel.ISupportInitialize)picPoster).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private PictureBox picPoster;
        private Label lblTenPhim;
        private Label lblThongTin;
        private Label lblNoiDung;
        private TextBox txtMoTa;
        private Label lblTrangThai;
        private LinkLabel lnkTrailer;
        private Button btnChonMua;
        private Button btnMoWeb;
        private Button btnDong;
    }
}
