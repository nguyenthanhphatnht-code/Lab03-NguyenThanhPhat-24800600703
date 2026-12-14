namespace Bai1_HeThongQLSV_MDI
{
    partial class FormChinh
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            menuStripChinh = new MenuStrip();
            mnuHeThong = new ToolStripMenuItem();
            mnuMoSinhVien = new ToolStripMenuItem();
            mnuMoKhoaHoc = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuCuaSo = new ToolStripMenuItem();
            mnuSapXepTang = new ToolStripMenuItem();
            mnuSapXepNgang = new ToolStripMenuItem();
            mnuSapXepDoc = new ToolStripMenuItem();
            toolStripSeparator1 = new ToolStripSeparator();
            mnuDongTatCa = new ToolStripMenuItem();
            menuStripChinh.SuspendLayout();
            SuspendLayout();
            // 
            // menuStripChinh
            // 
            menuStripChinh.ImageScalingSize = new Size(20, 20);
            menuStripChinh.Items.AddRange(new ToolStripItem[] { mnuHeThong, mnuCuaSo });
            menuStripChinh.Location = new Point(0, 0);
            menuStripChinh.MdiWindowListItem = mnuCuaSo;
            menuStripChinh.Name = "menuStripChinh";
            menuStripChinh.Padding = new Padding(5, 2, 0, 2);
            menuStripChinh.Size = new Size(962, 24);
            menuStripChinh.TabIndex = 0;
            // 
            // mnuHeThong
            // 
            mnuHeThong.DropDownItems.AddRange(new ToolStripItem[] { mnuMoSinhVien, mnuMoKhoaHoc, mnuThoat });
            mnuHeThong.Name = "mnuHeThong";
            mnuHeThong.Size = new Size(69, 20);
            mnuHeThong.Text = "Hệ thống";
            // 
            // mnuMoSinhVien
            // 
            mnuMoSinhVien.Name = "mnuMoSinhVien";
            mnuMoSinhVien.Size = new Size(180, 22);
            mnuMoSinhVien.Text = "Quản lý Sinh viên";
            // 
            // mnuMoKhoaHoc
            // 
            mnuMoKhoaHoc.Name = "mnuMoKhoaHoc";
            mnuMoKhoaHoc.Size = new Size(180, 22);
            mnuMoKhoaHoc.Text = "Quản lý Khóa học";
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(180, 22);
            mnuThoat.Text = "Thoát";
            // 
            // mnuCuaSo
            // 
            mnuCuaSo.DropDownItems.AddRange(new ToolStripItem[] { mnuSapXepTang, mnuSapXepNgang, mnuSapXepDoc, toolStripSeparator1, mnuDongTatCa });
            mnuCuaSo.Name = "mnuCuaSo";
            mnuCuaSo.Size = new Size(55, 20);
            mnuCuaSo.Text = "Cửa sổ";
            // 
            // mnuSapXepTang
            // 
            mnuSapXepTang.Name = "mnuSapXepTang";
            mnuSapXepTang.Size = new Size(180, 22);
            mnuSapXepTang.Text = "Sắp xếp tầng";
            // 
            // mnuSapXepNgang
            // 
            mnuSapXepNgang.Name = "mnuSapXepNgang";
            mnuSapXepNgang.Size = new Size(180, 22);
            mnuSapXepNgang.Text = "Sắp xếp ngang";
            // 
            // mnuSapXepDoc
            // 
            mnuSapXepDoc.Name = "mnuSapXepDoc";
            mnuSapXepDoc.Size = new Size(180, 22);
            mnuSapXepDoc.Text = "Sắp xếp dọc";
            // 
            // toolStripSeparator1
            // 
            toolStripSeparator1.Name = "toolStripSeparator1";
            toolStripSeparator1.Size = new Size(177, 6);
            // 
            // mnuDongTatCa
            // 
            mnuDongTatCa.Name = "mnuDongTatCa";
            mnuDongTatCa.Size = new Size(180, 22);
            mnuDongTatCa.Text = "Đóng tất cả";
            // 
            // FormChinh
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(962, 525);
            Controls.Add(menuStripChinh);
            IsMdiContainer = true;
            MainMenuStrip = menuStripChinh;
            Margin = new Padding(3, 2, 3, 2);
            Name = "FormChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ Thống Quản Lý - HUTECH";
            WindowState = FormWindowState.Maximized;
            Load += FormChinh_Load;
            menuStripChinh.ResumeLayout(false);
            menuStripChinh.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        private System.Windows.Forms.MenuStrip menuStripChinh;
        private System.Windows.Forms.ToolStripMenuItem mnuHeThong;
        private System.Windows.Forms.ToolStripMenuItem mnuMoSinhVien;
        private System.Windows.Forms.ToolStripMenuItem mnuMoKhoaHoc;
        private System.Windows.Forms.ToolStripMenuItem mnuThoat;
        private System.Windows.Forms.ToolStripMenuItem mnuCuaSo;
        private System.Windows.Forms.ToolStripMenuItem mnuSapXepTang;
        private System.Windows.Forms.ToolStripMenuItem mnuSapXepNgang;
        private System.Windows.Forms.ToolStripMenuItem mnuSapXepDoc;
        private System.Windows.Forms.ToolStripSeparator toolStripSeparator1;
        private System.Windows.Forms.ToolStripMenuItem mnuDongTatCa;
    }
}