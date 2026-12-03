
using System;
using System.ComponentModel;
using System.Globalization;
using System.Windows.Forms;

namespace QuanLySieuThi
{
    public partial class frmProductCatalog : Form
    {
        private BindingList<Product> products;
        private BindingSource bindingSource;

        private Product selectedProduct;

        private int nextId = 1;

        public frmProductCatalog()
        {
            InitializeComponent();

            InitializeData();
            InitializeComboBox();
            ConfigureGrid();
            RegisterEvents();
        }

        // Khởi tạo dữ liệu mẫu.
        private void InitializeData()
        {
            products = new BindingList<Product>();

            products.Add(new Product
            {
                ProductId = "SP001",
                ProductName = "Laptop Dell",
                Category = "Laptop",
                Price = 18000000,
                Quantity = 10
            });

            products.Add(new Product
            {
                ProductId = "SP002",
                ProductName = "iPhone 15",
                Category = "Điện thoại",
                Price = 20000000,
                Quantity = 15
            });

            products.Add(new Product
            {
                ProductId = "SP003",
                ProductName = "Tai nghe Bluetooth",
                Category = "Phụ kiện",
                Price = 1500000,
                Quantity = 20
            });

            nextId = 4;

            bindingSource = new BindingSource();

            bindingSource.DataSource = products;

            dgvProducts.DataSource = bindingSource;
        }

        // Nạp danh mục sản phẩm.
        private void InitializeComboBox()
        {
            cboCategory.Items.AddRange(new object[]
            {
                "Laptop",
                "Điện thoại",
                "Máy tính bảng",
                "Phụ kiện"
            });
        }

        // Tạo cột DataGridView bằng code.
        private void ConfigureGrid()
        {
            dgvProducts.Columns.Clear();

            AddColumn("colId", "Mã sản phẩm", "ProductId");
            AddColumn("colName", "Tên sản phẩm", "ProductName");
            AddColumn("colCategory", "Danh mục", "Category");
            AddColumn("colPrice", "Đơn giá", "Price");
            AddColumn("colQuantity", "Số lượng", "Quantity");

            dgvProducts.Columns["colPrice"].DefaultCellStyle.Format = "N0";
        }

        private void AddColumn(
            string name,
            string header,
            string property)
        {
            dgvProducts.Columns.Add(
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
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += (s, e) => ClearInput();

            dgvProducts.SelectionChanged +=
                dgvProducts_SelectionChanged;
        }

        // Kiểm tra dữ liệu nhập.
        private bool ValidateInput()
        {
            errorProvider1.Clear();

            bool valid = true;

            if (string.IsNullOrWhiteSpace(txtName.Text))
            {
                errorProvider1.SetError(
                    txtName,
                    "Vui lòng nhập tên sản phẩm!");

                valid = false;
            }

            if (cboCategory.SelectedIndex < 0)
            {
                errorProvider1.SetError(
                    cboCategory,
                    "Vui lòng chọn danh mục!");

                valid = false;
            }

            if (!decimal.TryParse(
                txtPrice.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal price) || price < 0)
            {
                errorProvider1.SetError(
                    txtPrice,
                    "Đơn giá không hợp lệ!");

                valid = false;
            }

            return valid;
        }

        // Sinh mã sản phẩm.
        private string GenerateId()
        {
            return "SP" + nextId++.ToString("D3");
        }

        // Làm mới dữ liệu nhập.
        private void ClearInput()
        {
            errorProvider1.Clear();

            selectedProduct = null;

            txtId.Text = GeneratePreviewId();

            txtName.Clear();

            cboCategory.SelectedIndex = -1;

            txtPrice.Clear();

            numQuantity.Value = 0;

            dgvProducts.ClearSelection();

            txtName.Focus();
        }

        private string GeneratePreviewId()
        {
            return "SP" + nextId.ToString("D3");
        }

        // Hiển thị thông tin dòng đang chọn.
        private void dgvProducts_SelectionChanged(
            object sender,
            EventArgs e)
        {
            if (bindingSource.Current is Product product)
            {
                selectedProduct = product;

                txtId.Text = product.ProductId;

                txtName.Text = product.ProductName;

                cboCategory.SelectedItem = product.Category;

                txtPrice.Text = product.Price.ToString(
                    CultureInfo.CurrentCulture);

                numQuantity.Value = Math.Min(
                    Math.Max(product.Quantity, 0),
                    (int)numQuantity.Maximum);

                errorProvider1.Clear();
            }
        }

        // Thêm sản phẩm.
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            decimal.TryParse(
                txtPrice.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal price);

            Product product = new Product
            {
                ProductId = GenerateId(),
                ProductName = txtName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value
            };

            products.Add(product);

            bindingSource.Position = bindingSource.IndexOf(product);

            MessageBox.Show(
                "Thêm sản phẩm thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Cập nhật sản phẩm.
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!");
                return;
            }

            if (!ValidateInput())
                return;

            decimal.TryParse(
                txtPrice.Text.Trim(),
                NumberStyles.Number,
                CultureInfo.CurrentCulture,
                out decimal price);

            selectedProduct.ProductName = txtName.Text.Trim();

            selectedProduct.Category = cboCategory.SelectedItem.ToString();

            selectedProduct.Price = price;

            selectedProduct.Quantity = (int)numQuantity.Value;

            bindingSource.ResetCurrentItem();

            MessageBox.Show("Cập nhật thành công!");
        }

        // Xóa sản phẩm.
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProduct == null)
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!");
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sản phẩm?",
                "Xác nhận",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                products.Remove(selectedProduct);

                ClearInput();
            }
        }
    }
}
