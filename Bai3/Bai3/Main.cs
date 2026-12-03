
using Bai3;
using System;
using System.Linq;
using System.Windows.Forms;

namespace QuanLySieuThi
{
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();

            RegisterEvents();
        }

        // Đăng ký sự kiện MenuStrip.
        private void RegisterEvents()
        {
            menuProduct.Click += (s, e) =>
                OpenChildForm<frmProductCatalog>();

            menuRevenue.Click += (s, e) =>
                OpenChildForm<frmAsyncReport>();

            menuImportExport.Click += menuImportExport_Click;

            menuCascade.Click += (s, e) =>
                LayoutMdi(MdiLayout.Cascade);

            menuTileHorizontal.Click += (s, e) =>
                LayoutMdi(MdiLayout.TileHorizontal);

            menuTileVertical.Click += (s, e) =>
                LayoutMdi(MdiLayout.TileVertical);

            menuLogout.Click += menuLogout_Click;

            menuExit.Click += (s, e) => Close();
        }

        // Mở Form con, nếu đã tồn tại thì kích hoạt lại.
        public void OpenChildForm<T>() where T : Form, new()
        {
            T child = MdiChildren.OfType<T>().FirstOrDefault();

            if (child != null)
            {
                // Khôi phục Form nếu đang thu nhỏ.
                if (child.WindowState == FormWindowState.Minimized)
                {
                    child.WindowState = FormWindowState.Normal;
                }

                child.Activate();
            }
            else
            {
                child = new T();

                child.MdiParent = this;

                child.StartPosition = FormStartPosition.CenterScreen;

                child.Show();
            }
        }

        // Cập nhật trạng thái và ProgressBar an toàn giữa các luồng.
        public void SetBusyState(bool isBusy, string message)
        {
            if (IsDisposed || Disposing || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                try
                {
                    Invoke(new Action(() =>
                        SetBusyState(isBusy, message)));
                }
                catch (ObjectDisposedException)
                {
                }
                catch (InvalidOperationException)
                {
                }

                return;
            }

            lblSystemStatus.Text = "Trạng thái: " + message;

            progressBar.Visible = isBusy;

            if (isBusy)
            {
                progressBar.Style = ProgressBarStyle.Marquee;
                progressBar.MarqueeAnimationSpeed = 30;
            }
            else
            {
                progressBar.MarqueeAnimationSpeed = 0;
            }
        }

        // Đăng xuất giả lập.
        private void menuLogout_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có muốn đăng xuất khỏi hệ thống không?",
                "Đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                lblUser.Text = "Người dùng: Guest";

                SetBusyState(false, "Đã đăng xuất");

                MessageBox.Show(
                    "Bạn đã đăng xuất thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // Form mẫu quản lý nhập xuất.
        private void menuImportExport_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Chức năng quản lý nhập xuất đang được xây dựng.",
                "Quản lý nhập xuất",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Xác nhận trước khi thoát.
        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát hệ thống không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }

            base.OnFormClosing(e);
        }
    }
}
