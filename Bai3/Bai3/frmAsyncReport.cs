
using System;
using System.ComponentModel;
using System.Globalization;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QuanLySieuThi
{
    public partial class frmAsyncReport : Form
    {
        private BindingList<RevenueReport> revenueList;

        private BindingList<SyncLog> syncList;

        private BindingSource revenueSource;

        private BindingSource syncSource;

        private CancellationTokenSource cancellationTokenSource;

        private Task syncTask;

        private int orderNumber = 1;

        private bool isSyncRunning = false;

        private readonly Random random = new Random();

        private frmMain MainForm
        {
            get { return MdiParent as frmMain; }
        }

        public frmAsyncReport()
        {
            InitializeComponent();

            InitializeData();

            ConfigureGrid();

            RegisterEvents();
        }

        // Khởi tạo danh sách dữ liệu.
        private void InitializeData()
        {
            revenueList = new BindingList<RevenueReport>();

            syncList = new BindingList<SyncLog>();

            revenueSource = new BindingSource();

            syncSource = new BindingSource();

            revenueSource.DataSource = revenueList;

            syncSource.DataSource = syncList;

            dgvReport.DataSource = revenueSource;

            dgvSyncLog.DataSource = syncSource;
        }

        // Tạo các cột DataGridView bằng code.
        private void ConfigureGrid()
        {
            dgvReport.Columns.Clear();

            AddColumn(
                dgvReport,
                "colDate",
                "Ngày",
                "ReportDate");

            AddColumn(
                dgvReport,
                "colOrders",
                "Số đơn hàng",
                "OrderCount");

            AddColumn(
                dgvReport,
                "colRevenue",
                "Doanh thu",
                "Revenue");

            dgvReport.Columns["colRevenue"].DefaultCellStyle.Format = "N0";

            dgvSyncLog.Columns.Clear();

            AddColumn(
                dgvSyncLog,
                "colOrderId",
                "Mã đơn hàng",
                "OrderId");

            AddColumn(
                dgvSyncLog,
                "colOrderValue",
                "Giá trị đơn hàng",
                "OrderValue");

            AddColumn(
                dgvSyncLog,
                "colSyncTime",
                "Thời gian đồng bộ",
                "SyncTime");

            dgvSyncLog.Columns["colOrderValue"].DefaultCellStyle.Format =
                "N0";
        }

        private void AddColumn(
            DataGridView grid,
            string name,
            string header,
            string property)
        {
            grid.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = name,
                    HeaderText = header,
                    DataPropertyName = property,
                    SortMode = DataGridViewColumnSortMode.Automatic
                });
        }

        // Đăng ký sự kiện.
        private void RegisterEvents()
        {
            btnLoadReport.Click += btnLoadReport_Click;

            btnToggleSync.Click += btnToggleSync_Click;

            FormClosing += frmAsyncReport_FormClosing;
        }

        // SCENARIO B: Tải báo cáo doanh thu bất đồng bộ.
        private async void btnLoadReport_Click(
            object sender,
            EventArgs e)
        {
            if (btnLoadReport.Enabled == false)
                return;

            btnLoadReport.Enabled = false;

            MainForm?.SetBusyState(
                true,
                "Đang tải báo cáo doanh thu...");

            DateTime startTime = DateTime.Now;

            try
            {
                // Task.Run đưa công việc sang luồng nền.
                // Giao diện vẫn hoạt động trong 4 giây chờ xử lý.
                var result = await Task.Run(async () =>
                {
                    await Task.Delay(4000);

                    BindingList<RevenueReport> reports =
                        new BindingList<RevenueReport>();

                    Random rand = new Random();

                    decimal totalRevenue = 0;

                    for (int i = 1; i <= 10; i++)
                    {
                        int orders = rand.Next(10, 100);

                        decimal revenue =
                            orders * rand.Next(100000, 2000000);

                        RevenueReport report = new RevenueReport
                        {
                            ReportDate = DateTime.Today.AddDays(-10 + i)
                                .ToString("dd/MM/yyyy"),

                            OrderCount = orders,

                            Revenue = revenue
                        };

                        reports.Add(report);

                        totalRevenue += revenue;
                    }

                    return new
                    {
                        Reports = reports,
                        Total = totalRevenue
                    };
                });

                // Đưa kết quả về giao diện.
                revenueList.Clear();

                foreach (RevenueReport report in result.Reports)
                {
                    revenueList.Add(report);
                }

                lblTotalRevenue.Text =
                    "Tổng doanh thu: " +
                    result.Total.ToString("N0",
                        CultureInfo.GetCultureInfo("vi-VN")) +
                    " đ";

                TimeSpan elapsed = DateTime.Now - startTime;

                lblLoadTime.Text =
                    "Thời gian tải: " +
                    elapsed.TotalSeconds.ToString("0.00") +
                    " giây";

                MainForm?.SetBusyState(
                    false,
                    "Tải báo cáo thành công");

                MessageBox.Show(
                    "Tải báo cáo doanh thu thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Lỗi tải báo cáo: " + ex.Message,
                    "Lỗi",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
            }
            finally
            {
                // Luôn mở lại nút và tắt ProgressBar.
                btnLoadReport.Enabled = true;

                MainForm?.SetBusyState(
                    false,
                    "Hệ thống sẵn sàng");
            }
        }

        // Bật hoặc tắt đồng bộ chạy ngầm.
        private void btnToggleSync_Click(
            object sender,
            EventArgs e)
        {
            if (!isSyncRunning)
            {
                StartBackgroundSync();
            }
            else
            {
                StopBackgroundSync();
            }
        }

        // SCENARIO C: Khởi chạy luồng đồng bộ dữ liệu.
        private void StartBackgroundSync()
        {
            cancellationTokenSource =
                new CancellationTokenSource();

            CancellationToken token =
                cancellationTokenSource.Token;

            isSyncRunning = true;

            btnToggleSync.Text = "Tắt đồng bộ";

            lblLastUpdate.Text = "Đang chờ dữ liệu mới...";

            // Task.Run chạy vòng lặp trên luồng nền.
            syncTask = Task.Run(async () =>
            {
                while (!token.IsCancellationRequested)
                {
                    try
                    {
                        await Task.Delay(2000, token);

                        if (token.IsCancellationRequested)
                            break;

                        // Sinh dữ liệu giả lập trên luồng nền.
                        decimal exchangeRate = 25000 +
                            (decimal)random.NextDouble() * 1000;

                        decimal orderValue = random.Next(
                            100000,
                            10000000);

                        string orderId =
                            "DH" + Interlocked.Increment(
                                ref orderNumber).ToString("D3");

                        string updateTime =
                            DateTime.Now.ToString(
                                "dd/MM/yyyy HH:mm:ss");

                        // Chuyển dữ liệu sang luồng giao diện.
                        UpdateSyncUI(
                            orderId,
                            orderValue,
                            exchangeRate,
                            updateTime);
                    }
                    catch (OperationCanceledException)
                    {
                        break;
                    }
                }
            }, token);
        }

        // Cập nhật giao diện an toàn từ luồng phụ.
        private void UpdateSyncUI(
            string orderId,
            decimal orderValue,
            decimal exchangeRate,
            string updateTime)
        {
            // Không thao tác với Control đã bị hủy.
            if (IsDisposed || Disposing || !IsHandleCreated)
                return;

            if (InvokeRequired)
            {
                try
                {
                    // Invoke đưa thao tác về UI Thread.
                    Invoke(new Action(() =>
                    {
                        UpdateSyncUI(
                            orderId,
                            orderValue,
                            exchangeRate,
                            updateTime);
                    }));
                }
                catch (ObjectDisposedException)
                {
                }
                catch (InvalidOperationException)
                {
                }

                return;
            }

            // Từ đây đang chạy trên UI Thread.
            lblExchangeRate.Text =
                "Tỷ giá: " +
                exchangeRate.ToString("N0") +
                " VND/USD";

            lblLastUpdate.Text =
                "Cập nhật: " + updateTime;

            SyncLog log = new SyncLog
            {
                OrderId = orderId,
                OrderValue = orderValue,
                SyncTime = updateTime
            };

            syncList.Insert(0, log);

            // Giới hạn log để tránh dữ liệu tăng vô hạn.
            if (syncList.Count > 100)
            {
                syncList.RemoveAt(syncList.Count - 1);
            }

            syncSource.ResetBindings(false);
        }

        // Dừng tiến trình đồng bộ.
        private void StopBackgroundSync()
        {
            isSyncRunning = false;

            btnToggleSync.Text = "Bật đồng bộ";

            if (cancellationTokenSource != null)
            {
                cancellationTokenSource.Cancel();
            }

            lblLastUpdate.Text = "Đồng bộ đã dừng";
        }

        // Hủy tiến trình khi đóng Form.
        private void frmAsyncReport_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            StopBackgroundSync();
        }

        // Giải phóng CancellationTokenSource.
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (cancellationTokenSource != null)
            {
                cancellationTokenSource.Dispose();

                cancellationTokenSource = null;
            }

            base.OnFormClosed(e);
        }
    }

    // Lớp lưu dữ liệu báo cáo doanh thu.
    public class RevenueReport
    {
        public string ReportDate { get; set; }

        public int OrderCount { get; set; }

        public decimal Revenue { get; set; }
    }

    // Lớp lưu nhật ký đồng bộ đơn hàng.
    public class SyncLog
    {
        public string OrderId { get; set; }

        public decimal OrderValue { get; set; }

        public string SyncTime { get; set; }
    }
}
