using System;
using System.Collections.Generic;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace Bai1_HeThongQLSV_MDI
{
    public partial class FormQuanLySinhVien : Form
    {
        private class SinhVien
        {
            public string Ma = "";
            public string HoTen = "";
            public DateTime NgaySinh;
            public bool LaNam;
            public string Khoa = "";
            public double DiemTB;
        }

        // static: đóng form rồi mở lại vẫn còn dữ liệu (đến khi thoát chương trình)
        private static readonly List<SinhVien> ds = new List<SinhVien>();

        public FormQuanLySinhVien()
        {
            InitializeComponent();

            cboKhoa.Items.Clear();
            cboKhoa.Items.AddRange(new object[]
                { "Công nghệ thông tin", "Quản trị kinh doanh", "Kỹ thuật công trình" });
            cboKhoa.DropDownStyle = ComboBoxStyle.DropDownList;

            dtpNgaySinh.Format = DateTimePickerFormat.Custom;
            dtpNgaySinh.CustomFormat = "dd/MM/yyyy";

            dgvSinhVien.Columns.Clear();
            dgvSinhVien.Columns.Add("Ma", "Mã SV");
            dgvSinhVien.Columns.Add("HoTen", "Họ và tên");
            dgvSinhVien.Columns.Add("NgaySinh", "Ngày sinh");
            dgvSinhVien.Columns.Add("GioiTinh", "Giới tính");
            dgvSinhVien.Columns.Add("Khoa", "Khoa");
            dgvSinhVien.Columns.Add("DiemTB", "Điểm TB");
            dgvSinhVien.ReadOnly = true;
            dgvSinhVien.AllowUserToAddRows = false;
            dgvSinhVien.MultiSelect = false;
            dgvSinhVien.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvSinhVien.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            btnThem.Click += btnThem_Click;
            btnCapNhat.Click += btnCapNhat_Click;
            btnXoa.Click += btnXoa_Click;
            btnLamMoi.Click += (s, e) => LamMoi();
            txtTimKiem.TextChanged += (s, e) => HienThi();
            dgvSinhVien.CellClick += dgvSinhVien_CellClick;

            LamMoi();
        }

        private void HienThi()
        {
            string tuKhoa = txtTimKiem.Text.Trim();
            dgvSinhVien.Rows.Clear();

            foreach (var sv in ds.Where(x =>
                x.Ma.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase) ||
                x.HoTen.Contains(tuKhoa, StringComparison.CurrentCultureIgnoreCase)))
            {
                dgvSinhVien.Rows.Add(sv.Ma, sv.HoTen, sv.NgaySinh.ToString("dd/MM/yyyy"),
                    sv.LaNam ? "Nam" : "Nữ", sv.Khoa, sv.DiemTB.ToString("0.0#"));
            }
        }

        // Đọc và kiểm tra dữ liệu nhập; trả về null nếu không hợp lệ
        private SinhVien? DocDuLieu()
        {
            if (txtMaSV.Text.Trim() == "" || txtHoTen.Text.Trim() == "" || cboKhoa.SelectedIndex < 0)
            {
                BaoLoi("Vui lòng nhập Mã SV, Họ tên và chọn Khoa!");
                return null;
            }

            string diemNhap = txtDiemTB.Text.Trim().Replace(',', '.');
            if (!double.TryParse(diemNhap, NumberStyles.AllowDecimalPoint,
                    CultureInfo.InvariantCulture, out double diem) || diem > 10)
            {
                BaoLoi("Điểm TB phải là số từ 0 đến 10!");
                return null;
            }

            return new SinhVien
            {
                Ma = txtMaSV.Text.Trim(),
                HoTen = txtHoTen.Text.Trim(),
                NgaySinh = dtpNgaySinh.Value.Date,
                LaNam = radNam.Checked,
                Khoa = cboKhoa.Text,
                DiemTB = diem
            };
        }

        private int TimViTri(string ma) =>
            ds.FindIndex(x => x.Ma.Equals(ma, StringComparison.OrdinalIgnoreCase));

        private void btnThem_Click(object? sender, EventArgs e)
        {
            var sv = DocDuLieu();
            if (sv == null) return;
            if (TimViTri(sv.Ma) >= 0) { BaoLoi("Mã SV đã tồn tại!"); return; }

            ds.Add(sv);
            LamMoi();
        }

        private void btnCapNhat_Click(object? sender, EventArgs e)
        {
            var sv = DocDuLieu();
            if (sv == null) return;
            int i = TimViTri(sv.Ma);
            if (i < 0) { BaoLoi("Không tìm thấy Mã SV để cập nhật!"); return; }

            ds[i] = sv;
            LamMoi();
        }

        private void btnXoa_Click(object? sender, EventArgs e)
        {
            int i = TimViTri(txtMaSV.Text.Trim());
            if (i < 0) { BaoLoi("Hãy chọn sinh viên cần xóa!"); return; }

            if (MessageBox.Show($"Xóa sinh viên {ds[i].HoTen}?", "Xác nhận",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                ds.RemoveAt(i);
                LamMoi();
            }
        }

        private void dgvSinhVien_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string ma = dgvSinhVien.Rows[e.RowIndex].Cells["Ma"].Value?.ToString() ?? "";
            int i = TimViTri(ma);
            if (i < 0) return;

            var sv = ds[i];
            txtMaSV.Text = sv.Ma;
            txtHoTen.Text = sv.HoTen;
            dtpNgaySinh.Value = sv.NgaySinh;
            radNam.Checked = sv.LaNam;
            radNu.Checked = !sv.LaNam;
            cboKhoa.SelectedItem = sv.Khoa;
            txtDiemTB.Text = sv.DiemTB.ToString("0.0#");
        }

        private void LamMoi()
        {
            txtMaSV.Clear();
            txtHoTen.Clear();
            txtDiemTB.Clear();
            txtTimKiem.Clear();
            dtpNgaySinh.Value = DateTime.Today;
            radNam.Checked = true;
            cboKhoa.SelectedIndex = -1;
            HienThi();
            txtMaSV.Focus();
        }
        private void BaoLoi(string noiDung) =>
                    MessageBox.Show(noiDung, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);

        private void dgvSinhVien_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}