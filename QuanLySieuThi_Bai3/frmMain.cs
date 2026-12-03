using System;
using System.Drawing;
using System.Windows.Forms;

namespace QuanLySieuThi_Bai3
{
    public class frmMain : Form
    {
        private ToolStripStatusLabel lblUser;
        private ToolStripStatusLabel lblMainStatus;
        private ToolStripProgressBar progressBar;

        public frmMain()
        {
            InitializeForm();
        }

        private void InitializeForm()
        {
            Text = "Bài 3 - Hệ thống MDI quản lý siêu thị";
            IsMdiContainer = true;
            StartPosition = FormStartPosition.CenterScreen;
            WindowState = FormWindowState.Maximized;
            Font = new Font("Segoe UI", 9F);

            MenuStrip menu = new MenuStrip();
            ToolStripMenuItem systemMenu = new ToolStripMenuItem("Hệ thống");
            ToolStripMenuItem logout = new ToolStripMenuItem("Đăng xuất");
            ToolStripMenuItem exit = new ToolStripMenuItem("Thoát");
            logout.Click += logout_Click;
            exit.Click += delegate { Close(); };
            systemMenu.DropDownItems.AddRange(new ToolStripItem[] { logout, new ToolStripSeparator(), exit });

            ToolStripMenuItem catalogMenu = new ToolStripMenuItem("Danh mục");
            ToolStripMenuItem products = new ToolStripMenuItem("Quản lý Sản phẩm");
            ToolStripMenuItem movements = new ToolStripMenuItem("Quản lý Nhập xuất");
            products.Click += delegate { OpenChild<frmProductCatalog>(); };
            movements.Click += delegate { OpenChild<frmStockMovement>(); };
            catalogMenu.DropDownItems.AddRange(new ToolStripItem[] { products, movements });

            ToolStripMenuItem reportMenu = new ToolStripMenuItem("Báo cáo");
            ToolStripMenuItem revenue = new ToolStripMenuItem("Thống kê Doanh thu");
            revenue.Click += delegate { OpenChild<frmAsyncReport>(); };
            reportMenu.DropDownItems.Add(revenue);

            ToolStripMenuItem windowMenu = new ToolStripMenuItem("Cửa sổ");
            ToolStripMenuItem cascade = new ToolStripMenuItem("Cascade");
            ToolStripMenuItem tileH = new ToolStripMenuItem("Tile Horizontal");
            ToolStripMenuItem tileV = new ToolStripMenuItem("Tile Vertical");
            cascade.Click += delegate { LayoutMdi(MdiLayout.Cascade); };
            tileH.Click += delegate { LayoutMdi(MdiLayout.TileHorizontal); };
            tileV.Click += delegate { LayoutMdi(MdiLayout.TileVertical); };
            windowMenu.DropDownItems.AddRange(new ToolStripItem[] { cascade, tileH, tileV });

            menu.Items.AddRange(new ToolStripItem[] { systemMenu, catalogMenu, reportMenu, windowMenu });
            MainMenuStrip = menu;
            menu.Dock = DockStyle.Top;
            Controls.Add(menu);

            StatusStrip status = new StatusStrip();
            status.Dock = DockStyle.Bottom;
            lblUser = new ToolStripStatusLabel("Người dùng: Admin");
            lblMainStatus = new ToolStripStatusLabel("Sẵn sàng");
            progressBar = new ToolStripProgressBar();
            progressBar.Minimum = 0;
            progressBar.Maximum = 100;
            progressBar.Value = 0;
            progressBar.Visible = false;
            progressBar.Width = 180;
            status.Items.Add(lblUser);
            status.Items.Add(new ToolStripStatusLabel(" | "));
            status.Items.Add(lblMainStatus);
            status.Items.Add(new ToolStripStatusLabel(" "));
            status.Items.Add(progressBar);
            Controls.Add(status);
            Controls.SetChildIndex(menu, 0);
            Controls.SetChildIndex(status, 1);
        }

        private void OpenChild<T>() where T : Form, new()
        {
            int i;
            for (i = 0; i < MdiChildren.Length; i++)
            {
                if (MdiChildren[i] is T)
                {
                    MdiChildren[i].Activate();
                    return;
                }
            }

            T child = new T();
            child.MdiParent = this;
            child.Show();
        }

        public void BeginProgress(string message)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(BeginProgress), message);
                return;
            }
            progressBar.Value = 0;
            progressBar.Visible = true;
            lblMainStatus.Text = message;
        }

        public void UpdateProgress(int value)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<int>(UpdateProgress), value);
                return;
            }
            if (value < progressBar.Minimum)
                value = progressBar.Minimum;
            if (value > progressBar.Maximum)
                value = progressBar.Maximum;
            progressBar.Value = value;
            lblMainStatus.Text = "Đang xử lý: " + value + "%";
        }

        public void EndProgress(string message)
        {
            if (InvokeRequired)
            {
                BeginInvoke(new Action<string>(EndProgress), message);
                return;
            }
            progressBar.Value = 0;
            progressBar.Visible = false;
            lblMainStatus.Text = message;
        }

        private void logout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Bạn có muốn đăng xuất khỏi hệ thống?", "Đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question) == DialogResult.Yes)
            {
                int i;
                Form[] children = MdiChildren;
                for (i = 0; i < children.Length; i++)
                    children[i].Close();
                lblUser.Text = "Người dùng: Chưa đăng nhập";
                lblMainStatus.Text = "Đã đăng xuất";
                MessageBox.Show("Đã đăng xuất (mô phỏng).", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
}
