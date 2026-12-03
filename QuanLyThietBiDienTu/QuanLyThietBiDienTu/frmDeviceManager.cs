
using System;
using System.ComponentModel;
using System.Globalization;
using System.Linq;
using System.Windows.Forms;

namespace QuanLyThietBiDienTu
{
    public partial class frmDeviceManager : Form
    {
        private BindingList<Device> deviceList;
        private BindingSource bindingSource;

        private bool isAdding = false;

        private readonly CultureInfo culture =
            CultureInfo.GetCultureInfo("vi-VN");

        public frmDeviceManager()
        {
            InitializeComponent();

            InitializeData();
            InitializeComboBox();
            ConfigureDataGridView();
            InitializeBinding();

            ClearInput();
        }

        // Khởi tạo dữ liệu mẫu.
        private void InitializeData()
        {
            deviceList = new BindingList<Device>();

            deviceList.Add(new Device
            {
                DeviceId = "TB001",
                DeviceName = "iPhone 15",
                Category = "Điện thoại",
                Price = 18000000,
                Quantity = 10
            });

            deviceList.Add(new Device
            {
                DeviceId = "TB002",
                DeviceName = "MacBook Air M2",
                Category = "Laptop",
                Price = 23000000,
                Quantity = 5
            });

            deviceList.Add(new Device
            {
                DeviceId = "TB003",
                DeviceName = "iPad Air",
                Category = "Máy tính bảng",
                Price = 15000000,
                Quantity = 8
            });

            deviceList.Add(new Device
            {
                DeviceId = "TB004",
                DeviceName = "Tai nghe Bluetooth",
                Category = "Phụ kiện",
                Price = 1200000,
                Quantity = 20
            });
        }

        // Nạp danh mục thiết bị vào ComboBox.
        private void InitializeComboBox()
        {
            cboCategory.Items.AddRange(new object[]
            {
                "Điện thoại",
                "Laptop",
                "Máy tính bảng",
                "Phụ kiện"
            });

            cboCategory.SelectedIndex = -1;
        }

        // Tạo toàn bộ cột DataGridView bằng code.
        private void ConfigureDataGridView()
        {
            dgvDevices.AutoGenerateColumns = false;

            dgvDevices.Columns.Clear();

            dgvDevices.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvDevices.MultiSelect = false;
            dgvDevices.ReadOnly = true;
            dgvDevices.AllowUserToAddRows = false;

            dgvDevices.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvDevices.RowHeadersVisible = false;
            dgvDevices.AllowUserToDeleteRows = false;
            dgvDevices.AllowUserToResizeRows = false;

            dgvDevices.BackgroundColor = System.Drawing.Color.White;
            dgvDevices.BorderStyle = BorderStyle.FixedSingle;

            dgvDevices.ColumnHeadersHeight = 40;
            dgvDevices.RowTemplate.Height = 35;

            dgvDevices.EnableHeadersVisualStyles = false;

            dgvDevices.ColumnHeadersDefaultCellStyle.BackColor =
                System.Drawing.Color.LightSteelBlue;

            dgvDevices.ColumnHeadersDefaultCellStyle.Font =
                new System.Drawing.Font("Arial", 10,
                    System.Drawing.FontStyle.Bold);

            dgvDevices.DefaultCellStyle.Font =
                new System.Drawing.Font("Arial", 10);

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDeviceId",
                HeaderText = "Mã thiết bị",
                DataPropertyName = "DeviceId",
                FillWeight = 80
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colDeviceName",
                HeaderText = "Tên thiết bị",
                DataPropertyName = "DeviceName",
                FillWeight = 150
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colCategory",
                HeaderText = "Loại thiết bị",
                DataPropertyName = "Category",
                FillWeight = 110
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colPrice",
                HeaderText = "Đơn giá",
                DataPropertyName = "Price",
                FillWeight = 100,
                DefaultCellStyle = new DataGridViewCellStyle
                {
                    Format = "N0",
                    FormatProvider = culture,
                    Alignment = DataGridViewContentAlignment.MiddleRight
                }
            });

            dgvDevices.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "colQuantity",
                HeaderText = "Số lượng",
                DataPropertyName = "Quantity",
                FillWeight = 80
            });
        }

        // Thiết lập BindingSource và Data Binding.
        private void InitializeBinding()
        {
            bindingSource = new BindingSource();

            bindingSource.DataSource = deviceList;

            dgvDevices.DataSource = bindingSource;
        }

        // Sinh mã thiết bị tiếp theo.
        private string GenerateDeviceId()
        {
            int maxId = 0;

            foreach (Device device in deviceList)
            {
                if (device.DeviceId.StartsWith("TB") &&
                    int.TryParse(device.DeviceId.Substring(2), out int id))
                {
                    if (id > maxId)
                        maxId = id;
                }
            }

            return "TB" + (maxId + 1).ToString("D3");
        }

        // Kiểm tra dữ liệu nhập bằng ErrorProvider.
        private bool ValidateInput()
        {
            errorProvider1.Clear();

            bool isValid = true;

            if (string.IsNullOrWhiteSpace(txtDeviceName.Text))
            {
                errorProvider1.SetError(
                    txtDeviceName,
                    "Vui lòng nhập tên thiết bị!");

                isValid = false;
            }

            if (cboCategory.SelectedIndex < 0)
            {
                errorProvider1.SetError(
                    cboCategory,
                    "Vui lòng chọn loại thiết bị!");

                isValid = false;
            }

            if (!decimal.TryParse(
                txtPrice.Text.Trim(),
                NumberStyles.Number,
                culture,
                out decimal price) || price < 0)
            {
                errorProvider1.SetError(
                    txtPrice,
                    "Đơn giá phải là số hợp lệ và không được âm!");

                isValid = false;
            }

            return isValid;
        }

        // Xóa trắng các ô nhập liệu.
        private void ClearInput()
        {
            errorProvider1.Clear();

            txtDeviceId.Text = GenerateDeviceId();

            txtDeviceName.Clear();

            cboCategory.SelectedIndex = -1;

            txtPrice.Clear();

            numQuantity.Value = 1;

            isAdding = true;

            dgvDevices.ClearSelection();

            txtDeviceName.Focus();
        }

        // Đổ dữ liệu từ dòng được chọn lên các Control.
        private void DisplaySelectedDevice()
        {
            if (isAdding)
                return;

            if (bindingSource.Current is Device device)
            {
                txtDeviceId.Text = device.DeviceId;
                txtDeviceName.Text = device.DeviceName;
                cboCategory.SelectedItem = device.Category;
                txtPrice.Text = device.Price.ToString("N0", culture);
                numQuantity.Value = Math.Min(
                    Math.Max(device.Quantity, (int)numQuantity.Minimum),
                    (int)numQuantity.Maximum);
            }
        }

        // Sự kiện chọn dòng trên DataGridView.
        private void dgvDevices_SelectionChanged(object sender, EventArgs e)
        {
            if (isAdding)
                return;

            DisplaySelectedDevice();
        }

        // Thêm thiết bị mới.
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!isAdding)
            {
                ClearInput();
                return;
            }

            if (!ValidateInput())
                return;

            decimal.TryParse(
                txtPrice.Text.Trim(),
                NumberStyles.Number,
                culture,
                out decimal price);

            Device newDevice = new Device
            {
                DeviceId = GenerateDeviceId(),
                DeviceName = txtDeviceName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value
            };

            deviceList.Add(newDevice);

            bindingSource.Position = bindingSource.IndexOf(newDevice);

            isAdding = false;

            DisplaySelectedDevice();

            MessageBox.Show(
                "Thêm thiết bị thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Cập nhật thiết bị đang chọn.
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (isAdding || bindingSource.Current == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn thiết bị cần cập nhật!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!ValidateInput())
                return;

            Device device = bindingSource.Current as Device;

            decimal.TryParse(
                txtPrice.Text.Trim(),
                NumberStyles.Number,
                culture,
                out decimal price);

            device.DeviceName = txtDeviceName.Text.Trim();
            device.Category = cboCategory.SelectedItem.ToString();
            device.Price = price;
            device.Quantity = (int)numQuantity.Value;

            bindingSource.ResetCurrentItem();

            MessageBox.Show(
                "Cập nhật thiết bị thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Xóa thiết bị đang chọn.
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (isAdding || bindingSource.Current == null)
            {
                MessageBox.Show(
                    "Vui lòng chọn thiết bị cần xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa thiết bị này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                Device device = bindingSource.Current as Device;

                deviceList.Remove(device);

                ClearInput();

                MessageBox.Show(
                    "Xóa thiết bị thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // Làm mới và chuyển sang chế độ thêm mới.
        private void btnClear_Click(object sender, EventArgs e)
        {
            ClearInput();
        }
    }
}
