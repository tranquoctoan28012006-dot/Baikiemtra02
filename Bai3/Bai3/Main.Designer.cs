
namespace QuanLySieuThi
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.StatusStrip statusStrip1;

        private System.Windows.Forms.ToolStripMenuItem menuSystem;
        private System.Windows.Forms.ToolStripMenuItem menuLogout;
        private System.Windows.Forms.ToolStripMenuItem menuExit;

        private System.Windows.Forms.ToolStripMenuItem menuCategory;
        private System.Windows.Forms.ToolStripMenuItem menuProduct;
        private System.Windows.Forms.ToolStripMenuItem menuImportExport;

        private System.Windows.Forms.ToolStripMenuItem menuReport;
        private System.Windows.Forms.ToolStripMenuItem menuRevenue;

        private System.Windows.Forms.ToolStripMenuItem menuWindow;
        private System.Windows.Forms.ToolStripMenuItem menuCascade;
        private System.Windows.Forms.ToolStripMenuItem menuTileHorizontal;
        private System.Windows.Forms.ToolStripMenuItem menuTileVertical;

        private System.Windows.Forms.ToolStripStatusLabel lblUser;
        private System.Windows.Forms.ToolStripStatusLabel lblSystemStatus;
        private System.Windows.Forms.ToolStripProgressBar progressBar;

        protected override void Dispose(bool disposing)
        {
            if (disposing && components != null)
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            menuStrip1 = new System.Windows.Forms.MenuStrip();
            statusStrip1 = new System.Windows.Forms.StatusStrip();

            menuSystem = new System.Windows.Forms.ToolStripMenuItem();
            menuLogout = new System.Windows.Forms.ToolStripMenuItem();
            menuExit = new System.Windows.Forms.ToolStripMenuItem();

            menuCategory = new System.Windows.Forms.ToolStripMenuItem();
            menuProduct = new System.Windows.Forms.ToolStripMenuItem();
            menuImportExport = new System.Windows.Forms.ToolStripMenuItem();

            menuReport = new System.Windows.Forms.ToolStripMenuItem();
            menuRevenue = new System.Windows.Forms.ToolStripMenuItem();

            menuWindow = new System.Windows.Forms.ToolStripMenuItem();
            menuCascade = new System.Windows.Forms.ToolStripMenuItem();
            menuTileHorizontal = new System.Windows.Forms.ToolStripMenuItem();
            menuTileVertical = new System.Windows.Forms.ToolStripMenuItem();

            lblUser = new System.Windows.Forms.ToolStripStatusLabel();
            lblSystemStatus = new System.Windows.Forms.ToolStripStatusLabel();
            progressBar = new System.Windows.Forms.ToolStripProgressBar();

            menuStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();

            SuspendLayout();

            // Form cha MDI
            IsMdiContainer = true;

            WindowState = System.Windows.Forms.FormWindowState.Maximized;

            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            Text = "HỆ THỐNG QUẢN LÝ SIÊU THỊ";

            MinimumSize = new System.Drawing.Size(1000, 650);

            // Menu Hệ thống
            menuSystem.Text = "Hệ thống";

            menuLogout.Text = "Đăng xuất";

            menuExit.Text = "Thoát";

            menuSystem.DropDownItems.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    menuLogout,
                    new System.Windows.Forms.ToolStripSeparator(),
                    menuExit
                });

            // Menu Danh mục
            menuCategory.Text = "Danh mục";

            menuProduct.Text = "Quản lý sản phẩm";

            menuImportExport.Text = "Quản lý nhập xuất";

            menuCategory.DropDownItems.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    menuProduct,
                    menuImportExport
                });

            // Menu Báo cáo
            menuReport.Text = "Báo cáo";

            menuRevenue.Text = "Thống kê doanh thu";

            menuReport.DropDownItems.Add(menuRevenue);

            // Menu Cửa sổ
            menuWindow.Text = "Cửa sổ";

            menuCascade.Text = "Cascade";

            menuTileHorizontal.Text = "Tile Horizontal";

            menuTileVertical.Text = "Tile Vertical";

            menuWindow.DropDownItems.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    menuCascade,
                    menuTileHorizontal,
                    menuTileVertical
                });

            menuStrip1.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    menuSystem,
                    menuCategory,
                    menuReport,
                    menuWindow
                });

            menuStrip1.Dock = System.Windows.Forms.DockStyle.Top;

            // StatusStrip
            lblUser.Text = "Người dùng: Admin";

            lblSystemStatus.Text = "Trạng thái: Sẵn sàng";

            lblSystemStatus.Spring = true;

            lblSystemStatus.TextAlign =
                System.Drawing.ContentAlignment.MiddleLeft;

            progressBar.Visible = false;

            progressBar.Style =
                System.Windows.Forms.ProgressBarStyle.Marquee;

            progressBar.MarqueeAnimationSpeed = 30;

            progressBar.Width = 180;

            statusStrip1.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    lblUser,
                    lblSystemStatus,
                    progressBar
                });

            statusStrip1.Dock = System.Windows.Forms.DockStyle.Bottom;

            // Đưa Control vào Form
            Controls.Add(menuStrip1);
            Controls.Add(statusStrip1);

            MainMenuStrip = menuStrip1;

            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();

            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
