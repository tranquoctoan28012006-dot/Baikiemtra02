
namespace QuanLyThietBiDienTu
{
    partial class frmDeviceManager
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpInput;
        private System.Windows.Forms.Label lblDeviceId;
        private System.Windows.Forms.Label lblDeviceName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblQuantity;

        private System.Windows.Forms.TextBox txtDeviceId;
        private System.Windows.Forms.TextBox txtDeviceName;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.NumericUpDown numQuantity;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;

        private System.Windows.Forms.DataGridView dgvDevices;
        private System.Windows.Forms.ErrorProvider errorProvider1;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }

            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            components = new System.ComponentModel.Container();

            grpInput = new System.Windows.Forms.GroupBox();

            lblDeviceId = new System.Windows.Forms.Label();
            lblDeviceName = new System.Windows.Forms.Label();
            lblCategory = new System.Windows.Forms.Label();
            lblPrice = new System.Windows.Forms.Label();
            lblQuantity = new System.Windows.Forms.Label();

            txtDeviceId = new System.Windows.Forms.TextBox();
            txtDeviceName = new System.Windows.Forms.TextBox();
            cboCategory = new System.Windows.Forms.ComboBox();
            txtPrice = new System.Windows.Forms.TextBox();
            numQuantity = new System.Windows.Forms.NumericUpDown();

            btnAdd = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();

            dgvDevices = new System.Windows.Forms.DataGridView();
            errorProvider1 = new System.Windows.Forms.ErrorProvider(components);

            grpInput.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvDevices).BeginInit();

            SuspendLayout();

            // Form
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1050, 700);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "QUẢN LÝ DANH MỤC THIẾT BỊ ĐIỆN TỬ";
            MinimumSize = new System.Drawing.Size(900, 650);

            // GroupBox nhập liệu
            grpInput.Text = "THÔNG TIN THIẾT BỊ";
            grpInput.Location = new System.Drawing.Point(20, 20);
            grpInput.Size = new System.Drawing.Size(1010, 220);
            grpInput.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            // Label và TextBox mã thiết bị
            lblDeviceId.Text = "Mã thiết bị:";
            lblDeviceId.Location = new System.Drawing.Point(25, 40);
            lblDeviceId.Size = new System.Drawing.Size(120, 25);

            txtDeviceId.Location = new System.Drawing.Point(150, 38);
            txtDeviceId.Size = new System.Drawing.Size(300, 27);
            txtDeviceId.ReadOnly = true;

            // Tên thiết bị
            lblDeviceName.Text = "Tên thiết bị:";
            lblDeviceName.Location = new System.Drawing.Point(25, 85);
            lblDeviceName.Size = new System.Drawing.Size(120, 25);

            txtDeviceName.Location = new System.Drawing.Point(150, 83);
            txtDeviceName.Size = new System.Drawing.Size(300, 27);

            // Loại thiết bị
            lblCategory.Text = "Loại thiết bị:";
            lblCategory.Location = new System.Drawing.Point(25, 130);
            lblCategory.Size = new System.Drawing.Size(120, 25);

            cboCategory.Location = new System.Drawing.Point(150, 128);
            cboCategory.Size = new System.Drawing.Size(300, 28);
            cboCategory.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Đơn giá
            lblPrice.Text = "Đơn giá:";
            lblPrice.Location = new System.Drawing.Point(530, 40);
            lblPrice.Size = new System.Drawing.Size(120, 25);

            txtPrice.Location = new System.Drawing.Point(650, 38);
            txtPrice.Size = new System.Drawing.Size(300, 27);

            // Số lượng
            lblQuantity.Text = "Số lượng:";
            lblQuantity.Location = new System.Drawing.Point(530, 85);
            lblQuantity.Size = new System.Drawing.Size(120, 25);

            numQuantity.Location = new System.Drawing.Point(650, 83);
            numQuantity.Size = new System.Drawing.Size(300, 27);
            numQuantity.Minimum = 0;
            numQuantity.Maximum = 10000;
            numQuantity.Value = 1;

            // Buttons
            btnAdd.Text = "Thêm mới";
            btnAdd.Location = new System.Drawing.Point(150, 175);
            btnAdd.Size = new System.Drawing.Size(130, 32);

            btnUpdate.Text = "Cập nhật";
            btnUpdate.Location = new System.Drawing.Point(300, 175);
            btnUpdate.Size = new System.Drawing.Size(130, 32);

            btnDelete.Text = "Xóa";
            btnDelete.Location = new System.Drawing.Point(450, 175);
            btnDelete.Size = new System.Drawing.Size(130, 32);

            btnClear.Text = "Làm mới";
            btnClear.Location = new System.Drawing.Point(600, 175);
            btnClear.Size = new System.Drawing.Size(130, 32);

            grpInput.Controls.AddRange(new System.Windows.Forms.Control[]
            {
                lblDeviceId,
                txtDeviceId,
                lblDeviceName,
                txtDeviceName,
                lblCategory,
                cboCategory,
                lblPrice,
                txtPrice,
                lblQuantity,
                numQuantity,
                btnAdd,
                btnUpdate,
                btnDelete,
                btnClear
            });

            // DataGridView
            dgvDevices.Location = new System.Drawing.Point(20, 260);
            dgvDevices.Size = new System.Drawing.Size(1010, 420);
            dgvDevices.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            // ErrorProvider
            errorProvider1.ContainerControl = this;
            errorProvider1.BlinkStyle =
                System.Windows.Forms.ErrorBlinkStyle.NeverBlink;

            // Thêm Control vào Form
            Controls.Add(grpInput);
            Controls.Add(dgvDevices);

            // Đăng ký sự kiện
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += btnClear_Click;

            dgvDevices.SelectionChanged += dgvDevices_SelectionChanged;

            grpInput.ResumeLayout(false);
            grpInput.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvDevices).EndInit();

            ResumeLayout(false);
        }
    }
}
