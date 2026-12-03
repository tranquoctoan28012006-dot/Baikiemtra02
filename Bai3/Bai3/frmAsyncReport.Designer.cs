
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace QuanLySieuThi
{
    partial class frmAsyncReport
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpReport;
        private System.Windows.Forms.Button btnLoadReport;
        private System.Windows.Forms.Label lblTotalRevenue;
        private System.Windows.Forms.Label lblLoadTime;
        private System.Windows.Forms.DataGridView dgvReport;

        private System.Windows.Forms.GroupBox grpSync;
        private System.Windows.Forms.Button btnToggleSync;
        private System.Windows.Forms.Label lblExchangeRate;
        private System.Windows.Forms.Label lblLastUpdate;
        private System.Windows.Forms.DataGridView dgvSyncLog;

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

            grpReport = new System.Windows.Forms.GroupBox();
            btnLoadReport = new System.Windows.Forms.Button();
            lblTotalRevenue = new System.Windows.Forms.Label();
            lblLoadTime = new System.Windows.Forms.Label();
            dgvReport = new System.Windows.Forms.DataGridView();

            grpSync = new System.Windows.Forms.GroupBox();
            btnToggleSync = new System.Windows.Forms.Button();
            lblExchangeRate = new System.Windows.Forms.Label();
            lblLastUpdate = new System.Windows.Forms.Label();
            dgvSyncLog = new System.Windows.Forms.DataGridView();

            grpReport.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvReport).BeginInit();

            grpSync.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvSyncLog).BeginInit();

            SuspendLayout();

            // Form
            Text = "BÁO CÁO THỐNG KÊ VÀ ĐỒNG BỘ";

            ClientSize = new System.Drawing.Size(1050, 720);

            MinimumSize = new System.Drawing.Size(900, 650);

            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // Khu vực báo cáo
            grpReport.Text = "BÁO CÁO DOANH THU";

            grpReport.Location = new System.Drawing.Point(15, 15);

            grpReport.Size = new System.Drawing.Size(1020, 330);

            grpReport.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            btnLoadReport.Text = "Tải Báo Cáo Doanh Thu";

            btnLoadReport.Location = new System.Drawing.Point(20, 30);

            btnLoadReport.Size = new System.Drawing.Size(210, 38);

            lblTotalRevenue.Text = "Tổng doanh thu: 0 đ";

            lblTotalRevenue.Location = new System.Drawing.Point(250, 35);

            lblTotalRevenue.Size = new System.Drawing.Size(300, 25);

            lblLoadTime.Text = "Thời gian tải: Chưa thực hiện";

            lblLoadTime.Location = new System.Drawing.Point(570, 35);

            lblLoadTime.Size = new System.Drawing.Size(400, 25);

            dgvReport.Location = new System.Drawing.Point(20, 85);

            dgvReport.Size = new System.Drawing.Size(980, 225);

            dgvReport.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            dgvReport.ReadOnly = true;

            dgvReport.AllowUserToAddRows = false;

            dgvReport.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            dgvReport.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            dgvReport.AutoGenerateColumns = false;

            // Khu vực đồng bộ
            grpSync.Text = "ĐỒNG BỘ DỮ LIỆU CHẠY NGẦM";

            grpSync.Location = new System.Drawing.Point(15, 365);

            grpSync.Size = new System.Drawing.Size(1020, 330);

            grpSync.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            btnToggleSync.Text = "Bật đồng bộ";

            btnToggleSync.Location = new System.Drawing.Point(20, 30);

            btnToggleSync.Size = new System.Drawing.Size(160, 38);

            lblExchangeRate.Text = "Tỷ giá: Chưa cập nhật";

            lblExchangeRate.Location = new System.Drawing.Point(220, 35);

            lblExchangeRate.Size = new System.Drawing.Size(300, 25);

            lblLastUpdate.Text = "Cập nhật: Chưa có dữ liệu";

            lblLastUpdate.Location = new System.Drawing.Point(550, 35);

            lblLastUpdate.Size = new System.Drawing.Size(400, 25);

            dgvSyncLog.Location = new System.Drawing.Point(20, 85);

            dgvSyncLog.Size = new System.Drawing.Size(980, 225);

            dgvSyncLog.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            dgvSyncLog.ReadOnly = true;

            dgvSyncLog.AllowUserToAddRows = false;

            dgvSyncLog.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            dgvSyncLog.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            dgvSyncLog.AutoGenerateColumns = false;

            grpReport.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    btnLoadReport,
                    lblTotalRevenue,
                    lblLoadTime,
                    dgvReport
                });

            grpSync.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    btnToggleSync,
                    lblExchangeRate,
                    lblLastUpdate,
                    dgvSyncLog
                });

            Controls.Add(grpReport);
            Controls.Add(grpSync);

            grpReport.ResumeLayout(false);
            grpSync.ResumeLayout(false);

            ((System.ComponentModel.ISupportInitialize)dgvReport).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvSyncLog).EndInit();

            ResumeLayout(false);
        }
    }
}
