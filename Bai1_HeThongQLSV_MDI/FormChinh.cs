using System;
using System.Linq;
using System.Windows.Forms;

namespace Bai1_HeThongQLSV_MDI
{
    public partial class    FormChinh : Form
    {
        private const string TieuDe = "Hệ Thống Quản Lý — HUTECH";

        public FormChinh()
        {
            InitializeComponent();

            // Gắn sự kiện bằng code, KHÔNG cần double-click trong Designer
            mnuMoSinhVien.Click += (s, e) => MoFormKhongTrung<FormQuanLySinhVien>();
            mnuMoKhoaHoc.Click += (s, e) => MoFormKhongTrung<FormQuanLyKhoaHoc>();
            mnuThoat.Click += (s, e) => Close();

            mnuSapXepTang.Click += (s, e) => SapXep(MdiLayout.Cascade);
            mnuSapXepNgang.Click += (s, e) => SapXep(MdiLayout.TileHorizontal);
            mnuSapXepDoc.Click += (s, e) => SapXep(MdiLayout.TileVertical);
            mnuDongTatCa.Click += (s, e) => DongTatCa();

            MdiChildActivate += (s, e) => CapNhatTieuDe();
            FormClosing += FormChinh_FormClosing;
        }

        // Mở form con; nếu đã mở thì chỉ kích hoạt lại
        private void MoFormKhongTrung<T>() where T : Form, new()
        {
            foreach (Form formCon in MdiChildren)
            {
                if (formCon is T)
                {
                    if (formCon.WindowState == FormWindowState.Minimized)
                        formCon.WindowState = FormWindowState.Normal;
                    formCon.Activate();
                    return;
                }
            }

            T formMoi = new T();
            formMoi.MdiParent = this;   // phải gán trước Show()
            formMoi.Show();
        }

        private void SapXep(MdiLayout kieu)
        {
            if (MdiChildren.Length == 0)
            {
                MessageBox.Show("Chưa có cửa sổ nào để sắp xếp!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            LayoutMdi(kieu);
        }

        private void DongTatCa()
        {
            if (MdiChildren.Length == 0)
            {
                MessageBox.Show("Không có cửa sổ nào đang mở!", "Thông báo",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            var ketQua = MessageBox.Show(
                $"Bạn có chắc muốn đóng tất cả {MdiChildren.Length} cửa sổ đang mở?",
                "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (ketQua == DialogResult.Yes)
            {
                // ToList() tạo bản sao vì đóng form sẽ làm MdiChildren thay đổi
                foreach (Form formCon in MdiChildren.ToList())
                    formCon.Close();
            }
        }

        private void CapNhatTieuDe()
        {
            Text = ActiveMdiChild != null
                ? $"{TieuDe} | Đang xem: {ActiveMdiChild.Text}"
                : TieuDe;
        }

        private void FormChinh_FormClosing(object? sender, FormClosingEventArgs e)
        {
            if (MdiChildren.Length > 0)
            {
                var ketQua = MessageBox.Show(
                    "Vẫn còn cửa sổ con đang mở. Bạn có chắc muốn thoát ứng dụng?",
                    "Xác nhận thoát", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                e.Cancel = ketQua == DialogResult.No;
            }
        }

        private void FormChinh_Load(object sender, EventArgs e)
        {

        }
    }
}