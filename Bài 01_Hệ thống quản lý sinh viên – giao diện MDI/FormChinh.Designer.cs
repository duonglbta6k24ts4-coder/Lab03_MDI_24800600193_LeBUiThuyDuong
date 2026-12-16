using System;
using System.Linq;
using System.Windows.Forms;
namespace Bài_01_Hệ_thống_quản_lý_sinh_viên___giao_diện_MDI
{
    partial class FormChinh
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
            menuStrip1 = new MenuStrip();
            mnuHethong = new ToolStripMenuItem();
            quảnLýSinhViênToolStripMenuItem = new ToolStripMenuItem();
            qUảnLýKhóaHọcToolStripMenuItem = new ToolStripMenuItem();
            mnuThoat = new ToolStripMenuItem();
            mnuCuaso = new ToolStripMenuItem();
            mnuSapxeptang = new ToolStripMenuItem();
            mnuSapxepngang = new ToolStripMenuItem();
            mnuSapxepdoc = new ToolStripMenuItem();
            mnuDongtatca = new ToolStripMenuItem();
            menuStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { mnuHethong, mnuCuaso });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.MdiWindowListItem = mnuCuaso;
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(800, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // mnuHethong
            // 
            mnuHethong.DropDownItems.AddRange(new ToolStripItem[] { quảnLýSinhViênToolStripMenuItem, qUảnLýKhóaHọcToolStripMenuItem, mnuThoat });
            mnuHethong.Name = "mnuHethong";
            mnuHethong.Size = new Size(69, 20);
            mnuHethong.Text = "Hệ thống";
            // 
            // quảnLýSinhViênToolStripMenuItem
            // 
            quảnLýSinhViênToolStripMenuItem.Name = "quảnLýSinhViênToolStripMenuItem";
            quảnLýSinhViênToolStripMenuItem.Size = new Size(180, 22);
            quảnLýSinhViênToolStripMenuItem.Text = "Quản Lý Sinh Viên";
            // 
            // qUảnLýKhóaHọcToolStripMenuItem
            // 
            qUảnLýKhóaHọcToolStripMenuItem.Name = "qUảnLýKhóaHọcToolStripMenuItem";
            qUảnLýKhóaHọcToolStripMenuItem.Size = new Size(180, 22);
            qUảnLýKhóaHọcToolStripMenuItem.Text = "QUản Lý Khóa Học";
            // 
            // mnuThoat
            // 
            mnuThoat.Name = "mnuThoat";
            mnuThoat.Size = new Size(180, 22);
            mnuThoat.Text = "Thoát";
            mnuThoat.Click += mnuThoat_Click;
            // 
            // mnuCuaso
            // 
            mnuCuaso.DropDownItems.AddRange(new ToolStripItem[] { mnuSapxeptang, mnuSapxepngang, mnuSapxepdoc, mnuDongtatca });
            mnuCuaso.Name = "mnuCuaso";
            mnuCuaso.Size = new Size(55, 20);
            mnuCuaso.Text = "Cửa sổ";
            // 
            // mnuSapxeptang
            // 
            mnuSapxeptang.Name = "mnuSapxeptang";
            mnuSapxeptang.Size = new Size(151, 22);
            mnuSapxeptang.Text = "Sắp xếp tầng";
            // 
            // mnuSapxepngang
            // 
            mnuSapxepngang.Name = "mnuSapxepngang";
            mnuSapxepngang.Size = new Size(151, 22);
            mnuSapxepngang.Text = "Sắp xếp ngang";
            // 
            // mnuSapxepdoc
            // 
            mnuSapxepdoc.Name = "mnuSapxepdoc";
            mnuSapxepdoc.Size = new Size(151, 22);
            mnuSapxepdoc.Text = "Sắp xếp dọc";
            // 
            // mnuDongtatca
            // 
            mnuDongtatca.Name = "mnuDongtatca";
            mnuDongtatca.Size = new Size(151, 22);
            mnuDongtatca.Text = "Đóng tất cả";
            // 
            // FormChinh
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(menuStrip1);
            IsMdiContainer = true;
            MainMenuStrip = menuStrip1;
            Name = "FormChinh";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ Thống Quản Lý — HUTECH ";
            WindowState = FormWindowState.Maximized;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion


        private MenuStrip menuStrip1;

        private ToolStripMenuItem mnuHethong;
        private ToolStripMenuItem mnuCuaso;

        private ToolStripMenuItem quảnLýSinhViênToolStripMenuItem;
        private ToolStripMenuItem qUảnLýKhóaHọcToolStripMenuItem;
        private ToolStripMenuItem mnuThoat;

        private ToolStripMenuItem mnuSapxeptang;
        private ToolStripMenuItem mnuSapxepngang;
        private ToolStripMenuItem mnuSapxepdoc;
        private ToolStripMenuItem mnuDongtatca;

    }
}
