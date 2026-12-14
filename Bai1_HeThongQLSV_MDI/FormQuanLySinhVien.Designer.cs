namespace Bai1_HeThongQLSV_MDI
{
    partial class FormQuanLySinhVien
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();
            lblMa = new Label();
            txtMaSV = new TextBox();
            lblTen = new Label();
            txtHoTen = new TextBox();
            lblNgay = new Label();
            dtpNgaySinh = new DateTimePicker();
            lblGT = new Label();
            radNam = new RadioButton();
            radNu = new RadioButton();
            lblKhoa = new Label();
            cboKhoa = new ComboBox();
            lblDiem = new Label();
            txtDiemTB = new TextBox();
            btnThem = new Button();
            btnCapNhat = new Button();
            btnXoa = new Button();
            btnLamMoi = new Button();
            lblTim = new Label();
            txtTimKiem = new TextBox();
            dgvSinhVien = new DataGridView();
            contextMenuStrip1 = new ContextMenuStrip(components);
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).BeginInit();
            SuspendLayout();
            // 
            // lblMa
            // 
            lblMa.Location = new Point(20, 23);
            lblMa.Name = "lblMa";
            lblMa.Size = new Size(110, 25);
            lblMa.TabIndex = 0;
            lblMa.Text = "Mã SV:";
            // 
            // txtMaSV
            // 
            txtMaSV.Location = new Point(140, 20);
            txtMaSV.Name = "txtMaSV";
            txtMaSV.Size = new Size(220, 27);
            txtMaSV.TabIndex = 1;
            // 
            // lblTen
            // 
            lblTen.Location = new Point(420, 23);
            lblTen.Name = "lblTen";
            lblTen.Size = new Size(110, 25);
            lblTen.TabIndex = 2;
            lblTen.Text = "Họ và tên:";
            // 
            // txtHoTen
            // 
            txtHoTen.Location = new Point(540, 20);
            txtHoTen.Name = "txtHoTen";
            txtHoTen.Size = new Size(220, 27);
            txtHoTen.TabIndex = 3;
            // 
            // lblNgay
            // 
            lblNgay.Location = new Point(20, 63);
            lblNgay.Name = "lblNgay";
            lblNgay.Size = new Size(110, 25);
            lblNgay.TabIndex = 4;
            lblNgay.Text = "Ngày sinh:";
            // 
            // dtpNgaySinh
            // 
            dtpNgaySinh.Location = new Point(140, 60);
            dtpNgaySinh.Name = "dtpNgaySinh";
            dtpNgaySinh.Size = new Size(220, 27);
            dtpNgaySinh.TabIndex = 5;
            // 
            // lblGT
            // 
            lblGT.Location = new Point(420, 63);
            lblGT.Name = "lblGT";
            lblGT.Size = new Size(110, 25);
            lblGT.TabIndex = 6;
            lblGT.Text = "Giới tính:";
            // 
            // radNam
            // 
            radNam.Location = new Point(540, 60);
            radNam.Name = "radNam";
            radNam.Size = new Size(70, 27);
            radNam.TabIndex = 7;
            radNam.Text = "Nam";
            // 
            // radNu
            // 
            radNu.Location = new Point(620, 60);
            radNu.Name = "radNu";
            radNu.Size = new Size(70, 27);
            radNu.TabIndex = 8;
            radNu.Text = "Nữ";
            // 
            // lblKhoa
            // 
            lblKhoa.Location = new Point(20, 103);
            lblKhoa.Name = "lblKhoa";
            lblKhoa.Size = new Size(110, 25);
            lblKhoa.TabIndex = 9;
            lblKhoa.Text = "Khoa:";
            // 
            // cboKhoa
            // 
            cboKhoa.Location = new Point(140, 100);
            cboKhoa.Name = "cboKhoa";
            cboKhoa.Size = new Size(220, 28);
            cboKhoa.TabIndex = 10;
            // 
            // lblDiem
            // 
            lblDiem.Location = new Point(420, 103);
            lblDiem.Name = "lblDiem";
            lblDiem.Size = new Size(110, 25);
            lblDiem.TabIndex = 11;
            lblDiem.Text = "Điểm TB:";
            // 
            // txtDiemTB
            // 
            txtDiemTB.Location = new Point(540, 100);
            txtDiemTB.Name = "txtDiemTB";
            txtDiemTB.Size = new Size(220, 27);
            txtDiemTB.TabIndex = 12;
            // 
            // btnThem
            // 
            btnThem.Location = new Point(140, 145);
            btnThem.Name = "btnThem";
            btnThem.Size = new Size(110, 78);
            btnThem.TabIndex = 13;
            btnThem.Text = "Thêm";
            // 
            // btnCapNhat
            // 
            btnCapNhat.Location = new Point(260, 145);
            btnCapNhat.Name = "btnCapNhat";
            btnCapNhat.Size = new Size(110, 78);
            btnCapNhat.TabIndex = 14;
            btnCapNhat.Text = "Cập nhật";
            // 
            // btnXoa
            // 
            btnXoa.Location = new Point(380, 145);
            btnXoa.Name = "btnXoa";
            btnXoa.Size = new Size(110, 78);
            btnXoa.TabIndex = 15;
            btnXoa.Text = "Xóa";
            // 
            // btnLamMoi
            // 
            btnLamMoi.Location = new Point(500, 145);
            btnLamMoi.Name = "btnLamMoi";
            btnLamMoi.Size = new Size(110, 78);
            btnLamMoi.TabIndex = 16;
            btnLamMoi.Text = "Làm mới";
            // 
            // lblTim
            // 
            lblTim.Location = new Point(20, 232);
            lblTim.Name = "lblTim";
            lblTim.Size = new Size(110, 25);
            lblTim.TabIndex = 17;
            lblTim.Text = "Tìm kiếm";
            // 
            // txtTimKiem
            //
            txtTimKiem.Location = new Point(140, 229);
            txtTimKiem.Name = "txtTimKiem";
            txtTimKiem.Size = new Size(620, 27);
            txtTimKiem.TabIndex = 18;
            // 
            // dgvSinhVien
            // 
            dgvSinhVien.ColumnHeadersHeight = 29;
            dgvSinhVien.Location = new Point(20, 271);
            dgvSinhVien.Name = "dgvSinhVien";
            dgvSinhVien.RowHeadersWidth = 51;
            dgvSinhVien.Size = new Size(760, 245);
            dgvSinhVien.TabIndex = 19;
            dgvSinhVien.CellContentClick += dgvSinhVien_CellContentClick;
            // 
            // contextMenuStrip1
            // 
            contextMenuStrip1.ImageScalingSize = new Size(20, 20);
            contextMenuStrip1.Name = "contextMenuStrip1";
            contextMenuStrip1.Size = new Size(61, 4);
            // 
            // FormQuanLySinhVien
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 528);
            Controls.Add(lblMa);
            Controls.Add(txtMaSV);
            Controls.Add(lblTen);
            Controls.Add(txtHoTen);
            Controls.Add(lblNgay);
            Controls.Add(dtpNgaySinh);
            Controls.Add(lblGT);
            Controls.Add(radNam);
            Controls.Add(radNu);
            Controls.Add(lblKhoa);
            Controls.Add(cboKhoa);
            Controls.Add(lblDiem);
            Controls.Add(txtDiemTB);
            Controls.Add(btnThem);
            Controls.Add(btnCapNhat);
            Controls.Add(btnXoa);
            Controls.Add(btnLamMoi);
            Controls.Add(lblTim);
            Controls.Add(txtTimKiem);
            Controls.Add(dgvSinhVien);
            Name = "FormQuanLySinhVien";
            Text = "Quản lý Sinh viên";
            ((System.ComponentModel.ISupportInitialize)dgvSinhVien).EndInit();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.Label lblMa;
        private System.Windows.Forms.TextBox txtMaSV;
        private System.Windows.Forms.Label lblTen;
        private System.Windows.Forms.TextBox txtHoTen;
        private System.Windows.Forms.Label lblNgay;
        private System.Windows.Forms.DateTimePicker dtpNgaySinh;
        private System.Windows.Forms.Label lblGT;
        private System.Windows.Forms.RadioButton radNam;
        private System.Windows.Forms.RadioButton radNu;
        private System.Windows.Forms.Label lblKhoa;
        private System.Windows.Forms.ComboBox cboKhoa;
        private System.Windows.Forms.Label lblDiem;
        private System.Windows.Forms.TextBox txtDiemTB;
        private System.Windows.Forms.Button btnThem;
        private System.Windows.Forms.Button btnCapNhat;
        private System.Windows.Forms.Button btnXoa;
        private System.Windows.Forms.Button btnLamMoi;
        private System.Windows.Forms.Label lblTim;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.DataGridView dgvSinhVien;
        private ContextMenuStrip contextMenuStrip1;
    }
}