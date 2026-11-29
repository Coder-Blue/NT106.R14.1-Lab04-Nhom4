namespace NT106.R14._1_Lab04_Nhom4.Bai01;

partial class Bai01Form
{
    /// <summary>
    ///  Required designer variable.
    /// </summary>
    private System.ComponentModel.IContainer components = null;

    /// <summary>
    ///  Clean up any resources being used.
    /// </summary>
    /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    #region Windows Form Designer generated code

    /// <summary>
    ///  Required method for Designer support - do not modify
    ///  the contents of this method with the code editor.
    /// </summary>
    private void InitializeComponent()
    {
        lblTieuDe = new Label();
        lblMoTa = new Label();
        lblUrl = new Label();
        txtUrl = new TextBox();
        btnGet = new Button();
        grpNoiDung = new GroupBox();
        rtbHtml = new RichTextBox();
        lblTrangThai = new Label();
        grpNoiDung.SuspendLayout();
        SuspendLayout();
        //
        // lblTieuDe
        //
        lblTieuDe.Font = new Font("Segoe UI", 18F, FontStyle.Bold);
        lblTieuDe.ForeColor = Color.FromArgb(35, 78, 120);
        lblTieuDe.Location = new Point(24, 16);
        lblTieuDe.Name = "lblTieuDe";
        lblTieuDe.Size = new Size(700, 38);
        lblTieuDe.TabIndex = 0;
        lblTieuDe.Text = "BÀI 01 - HIỂN THỊ HTML CỦA TRANG WEB";
        //
        // lblMoTa
        //
        lblMoTa.Font = new Font("Segoe UI", 9.5F);
        lblMoTa.ForeColor = Color.FromArgb(100, 100, 100);
        lblMoTa.Location = new Point(24, 54);
        lblMoTa.Name = "lblMoTa";
        lblMoTa.Size = new Size(852, 24);
        lblMoTa.TabIndex = 1;
        lblMoTa.Text = "Tải nội dung HTML của một trang web bất kỳ bằng WebRequest/WebResponse rồi hiển thị lên form.";
        //
        // lblUrl
        //
        lblUrl.Font = new Font("Segoe UI", 10F);
        lblUrl.Location = new Point(24, 100);
        lblUrl.Name = "lblUrl";
        lblUrl.Size = new Size(90, 24);
        lblUrl.TabIndex = 2;
        lblUrl.Text = "Địa chỉ URL:";
        //
        // txtUrl
        //
        txtUrl.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        txtUrl.Font = new Font("Segoe UI", 10F);
        txtUrl.Location = new Point(120, 96);
        txtUrl.Name = "txtUrl";
        txtUrl.Size = new Size(600, 30);
        txtUrl.TabIndex = 3;
        txtUrl.Text = "https://uit.edu.vn";
        //
        // btnGet
        //
        btnGet.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnGet.BackColor = Color.FromArgb(51, 122, 183);
        btnGet.Cursor = Cursors.Hand;
        btnGet.FlatAppearance.BorderSize = 0;
        btnGet.FlatAppearance.MouseDownBackColor = Color.FromArgb(40, 96, 145);
        btnGet.FlatAppearance.MouseOverBackColor = Color.FromArgb(64, 138, 204);
        btnGet.FlatStyle = FlatStyle.Flat;
        btnGet.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
        btnGet.ForeColor = Color.White;
        btnGet.Location = new Point(730, 96);
        btnGet.Name = "btnGet";
        btnGet.Size = new Size(146, 70);
        btnGet.TabIndex = 4;
        btnGet.Text = "GET";
        btnGet.UseVisualStyleBackColor = false;
        btnGet.Click += btnGet_Click;
        //
        // grpNoiDung
        //
        grpNoiDung.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        grpNoiDung.Controls.Add(rtbHtml);
        grpNoiDung.Font = new Font("Segoe UI", 10F);
        grpNoiDung.Location = new Point(24, 186);
        grpNoiDung.Name = "grpNoiDung";
        grpNoiDung.Size = new Size(852, 354);
        grpNoiDung.TabIndex = 5;
        grpNoiDung.TabStop = false;
        grpNoiDung.Text = "Nội dung HTML";
        //
        // rtbHtml
        //
        rtbHtml.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        rtbHtml.BackColor = Color.White;
        rtbHtml.BorderStyle = BorderStyle.FixedSingle;
        rtbHtml.DetectUrls = false;
        rtbHtml.Font = new Font("Consolas", 9.5F);
        rtbHtml.Location = new Point(14, 26);
        rtbHtml.Name = "rtbHtml";
        rtbHtml.ReadOnly = true;
        rtbHtml.ScrollBars = RichTextBoxScrollBars.Both;
        rtbHtml.Size = new Size(824, 314);
        rtbHtml.TabIndex = 0;
        rtbHtml.Text = "";
        rtbHtml.WordWrap = false;
        //
        // lblTrangThai
        //
        lblTrangThai.Anchor = AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        lblTrangThai.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic);
        lblTrangThai.ForeColor = Color.FromArgb(100, 100, 100);
        lblTrangThai.Location = new Point(24, 552);
        lblTrangThai.Name = "lblTrangThai";
        lblTrangThai.Size = new Size(852, 24);
        lblTrangThai.TabIndex = 6;
        lblTrangThai.Text = "Sẵn sàng.";
        //
        // Bai01Form
        //
        AcceptButton = btnGet;
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        ClientSize = new Size(900, 600);
        Controls.Add(lblTrangThai);
        Controls.Add(grpNoiDung);
        Controls.Add(btnGet);
        Controls.Add(txtUrl);
        Controls.Add(lblUrl);
        Controls.Add(lblMoTa);
        Controls.Add(lblTieuDe);
        FormBorderStyle = FormBorderStyle.FixedSingle;
        MaximizeBox = false;
        Name = "Bai01Form";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Bài 01 - Hiển thị HTML của trang web";
        grpNoiDung.ResumeLayout(false);
        ResumeLayout(false);
        PerformLayout();
    }

    #endregion

    private Label lblTieuDe;
    private Label lblMoTa;
    private Label lblUrl;
    private TextBox txtUrl;
    private Button btnGet;
    private GroupBox grpNoiDung;
    private RichTextBox rtbHtml;
    private Label lblTrangThai;
}
