namespace Bai1_HeThongQLSV_MDI
{
    partial class FormQuanLyKhoaHoc
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            lblMa = new Label();
            txtMaKhoaHoc = new TextBox();
            lblTen = new Label();
            txtTenKhoaHoc = new TextBox();
            lblTC = new Label();
            nudSoTinChi = new NumericUpDown();
            btnThemKhoaHoc = new Button();
            lblDS = new Label();
            lstKhoaHoc = new ListBox();
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).BeginInit();
            SuspendLayout();
            // 
            // lblMa
            // 
            lblMa.Location = new Point(20, 23);
            lblMa.Name = "lblMa";
            lblMa.Size = new Size(110, 25);
            lblMa.TabIndex = 0;
            lblMa.Text = "Mã khóa học:";
            // 
            // txtMaKhoaHoc
            // 
            txtMaKhoaHoc.Location = new Point(150, 20);
            txtMaKhoaHoc.Name = "txtMaKhoaHoc";
            txtMaKhoaHoc.Size = new Size(340, 27);
            txtMaKhoaHoc.TabIndex = 1;
            // 
            // lblTen
            // 
            lblTen.Location = new Point(20, 63);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(110, 25);
            lblTen.TabIndex = 2;
            lblTen.Text = "Tên khóa học:";
            // 
            // txtTenKhoaHoc
            // 
            txtTenKhoaHoc.Location = new Point(150, 60);
            txtTenKhoaHoc.Name = "txtTenKhoaHoc";
            txtTenKhoaHoc.Size = new Size(340, 27);
            txtTenKhoaHoc.TabIndex = 3;
            // 
            // lblTC
            // 
            lblTC.Location = new Point(20, 103);
            lblTC.Name = "lblTC";
            lblTC.Size = new Size(110, 25);
            lblTC.TabIndex = 4;
            lblTC.Text = "Số tín chỉ:";
            // 
            // nudSoTinChi
            // 
            nudSoTinChi.Location = new Point(150, 100);
            nudSoTinChi.Maximum = new decimal(new int[] { 10, 0, 0, 0 });
            nudSoTinChi.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
            nudSoTinChi.Name = "nudSoTinChi";
            nudSoTinChi.Size = new Size(105, 27);
            nudSoTinChi.TabIndex = 5;
            nudSoTinChi.Value = new decimal(new int[] { 3, 0, 0, 0 });
            // 
            // btnThemKhoaHoc
            // 
            btnThemKhoaHoc.Location = new Point(380, 100);
            btnThemKhoaHoc.Name = "btnThemKhoaHoc";
            btnThemKhoaHoc.Size = new Size(110, 35);
            btnThemKhoaHoc.TabIndex = 6;
            btnThemKhoaHoc.Text = "Thêm";
            // 
            // lblDS
            //
            lblDS.Location = new Point(20, 148);
            lblDS.Name = "lblDS";
            lblDS.Size = new Size(200, 25);
            lblDS.TabIndex = 7;
            lblDS.Text = "Danh sách khóa học";
            // 
            // lstKhoaHoc
            // 
            lstKhoaHoc.Location = new Point(20, 175);
            lstKhoaHoc.Name = "lstKhoaHoc";
            lstKhoaHoc.Size = new Size(470, 224);
            lstKhoaHoc.TabIndex = 8;
            // 
            // FormQuanLyKhoaHoc
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(520, 420);
            Controls.Add(lblMa);
            Controls.Add(txtMaKhoaHoc);
            Controls.Add(lblTen);
            Controls.Add(txtTenKhoaHoc);
            Controls.Add(lblTC);
            Controls.Add(nudSoTinChi);
            Controls.Add(btnThemKhoaHoc);
            Controls.Add(lblDS);
            Controls.Add(lstKhoaHoc);
            Name = "FormQuanLyKhoaHoc";
            Text = "Quản lý Khóa học";
            ((System.ComponentModel.ISupportInitialize)nudSoTinChi).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.TextBox txtMaKhoaHoc;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtTenKhoaHoc;
        private System.Windows.Forms.Label lblTC;
        private System.Windows.Forms.NumericUpDown nudSoTinChi;
        private System.Windows.Forms.Button btnThemKhoaHoc;
        private System.Windows.Forms.Label lblDS;
        private System.Windows.Forms.ListBox lstKhoaHoc;
    }
}
