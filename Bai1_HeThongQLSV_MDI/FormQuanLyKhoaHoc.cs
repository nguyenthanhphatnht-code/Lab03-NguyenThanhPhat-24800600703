using System;
using System.Linq;
using System.Windows.Forms;
using System.Drawing;
using System.Windows.Forms;
namespace Bai1_HeThongQLSV_MDI
{
    public partial class FormQuanLyKhoaHoc : Form
    {
        public FormQuanLyKhoaHoc()
        {
            InitializeComponent();
            btnThemKhoaHoc.Click += btnThemKhoaHoc_Click;
        }

        private void btnThemKhoaHoc_Click(object? sender, EventArgs e)
        {
            string ma = txtMaKhoaHoc.Text.Trim();
            string ten = txtTenKhoaHoc.Text.Trim();

            if (ma == "" || ten == "")
            {
                MessageBox.Show("Vui lòng nhập đầy đủ mã và tên khóa học!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            bool trung = lstKhoaHoc.Items.Cast<string>()
                .Any(x => x.StartsWith(ma + " - ", StringComparison.OrdinalIgnoreCase));
            if (trung)
            {
                MessageBox.Show("Mã khóa học đã tồn tại!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            lstKhoaHoc.Items.Add($"{ma} - {ten} ({nudSoTinChi.Value} tín chỉ)");

            txtMaKhoaHoc.Clear();
            txtTenKhoaHoc.Clear();
            nudSoTinChi.Value = nudSoTinChi.Minimum;
            txtMaKhoaHoc.Focus();
        }
    }
}