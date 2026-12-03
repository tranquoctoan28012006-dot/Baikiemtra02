using System;

using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Text;
using System.Windows.Forms;

namespace QuanLyKho
{
    public partial class frmInventoryManager : Form
    {
        private BindingList<Product> productList;
        private BindingSource bindingSource;

        private Product selectedProduct;

        private string currentImagePath = "";

        private Timer clockTimer;

        private readonly CultureInfo culture =
            CultureInfo.GetCultureInfo("vi-VN");

        public frmInventoryManager()
        {
            InitializeComponent();

            InitializeData();
            InitializeComboBox();
            ConfigureDataGridView();
            InitializeBinding();
            InitializeTimer();
            RegisterEvents();

            ClearInput();
            UpdateStatusStrip();
        }

        // Khởi tạo danh sách sản phẩm mẫu.
        private void InitializeData()
        {
            productList = new BindingList<Product>();

            productList.Add(new Product
            {
                ProductId = "SP001",
                ProductName = "Laptop Dell Inspiron",
                Category = "Laptop",
                Price = 18000000,
                Quantity = 10,
                ImagePath = ""
            });

            productList.Add(new Product
            {
                ProductId = "SP002",
                ProductName = "iPhone 15",
                Category = "Điện thoại",
                Price = 20000000,
                Quantity = 15,
                ImagePath = ""
            });

            productList.Add(new Product
            {
                ProductId = "SP003",
                ProductName = "Samsung Galaxy Tab",
                Category = "Máy tính bảng",
                Price = 12000000,
                Quantity = 8,
                ImagePath = ""
            });

            productList.Add(new Product
            {
                ProductId = "SP004",
                ProductName = "Tai nghe Bluetooth",
                Category = "Phụ kiện",
                Price = 1500000,
                Quantity = 25,
                ImagePath = ""
            });
        }

        // Nạp danh mục vào ComboBox.
        private void InitializeComboBox()
        {
            cboCategory.Items.AddRange(new object[]
            {
                "Laptop",
                "Điện thoại",
                "Máy tính bảng",
                "Phụ kiện"
            });

            cboCategory.SelectedIndex = -1;
        }

        // Cấu hình DataGridView hoàn toàn bằng code.
        private void ConfigureDataGridView()
        {
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.Columns.Clear();

            dgvProducts.SelectionMode =
                DataGridViewSelectionMode.FullRowSelect;

            dgvProducts.MultiSelect = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.RowHeadersVisible = false;

            dgvProducts.AutoSizeColumnsMode =
                DataGridViewAutoSizeColumnsMode.Fill;

            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.ColumnHeadersHeight = 38;
            dgvProducts.RowTemplate.Height = 32;
            dgvProducts.EnableHeadersVisualStyles = false;

            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor =
                Color.LightSteelBlue;

            dgvProducts.ColumnHeadersDefaultCellStyle.Font =
                new Font("Arial", 9, FontStyle.Bold);

            AddColumn("colProductId", "Mã SP", "ProductId", 70);
            AddColumn("colProductName", "Tên sản phẩm", "ProductName", 150);
            AddColumn("colCategory", "Danh mục", "Category", 100);
            AddColumn("colPrice", "Đơn giá", "Price", 100);
            AddColumn("colQuantity", "Số lượng", "Quantity", 70);
            AddColumn("colImage", "Tên file ảnh", "ImageFileName", 100);

            dgvProducts.Columns["colPrice"].DefaultCellStyle.Format = "N0";

            dgvProducts.Columns["colPrice"].DefaultCellStyle.FormatProvider =
                culture;

            dgvProducts.Columns["colPrice"].DefaultCellStyle.Alignment =
                DataGridViewContentAlignment.MiddleRight;
        }

        // Hàm tạo cột dùng chung.
        private void AddColumn(
            string name,
            string header,
            string property,
            float fillWeight)
        {
            dgvProducts.Columns.Add(
                new DataGridViewTextBoxColumn
                {
                    Name = name,
                    HeaderText = header,
                    DataPropertyName = property,
                    FillWeight = fillWeight,
                    SortMode = DataGridViewColumnSortMode.Automatic
                });
        }

        // Kết nối BindingList với BindingSource và DataGridView.
        private void InitializeBinding()
        {
            bindingSource = new BindingSource();

            bindingSource.DataSource = productList;

            dgvProducts.DataSource = bindingSource;

            // Tự động tính lại thống kê khi danh sách thay đổi.
            productList.ListChanged += ProductList_ListChanged;
        }

        // Khởi tạo đồng hồ thời gian thực.
        private void InitializeTimer()
        {
            clockTimer = new Timer();

            clockTimer.Interval = 1000;

            clockTimer.Tick += (sender, e) =>
            {
                lblTime.Text = "Thời gian: " +
                    DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss");
            };

            clockTimer.Start();
        }

        // Đăng ký các sự kiện cho Control.
        private void RegisterEvents()
        {
            btnAdd.Click += btnAdd_Click;
            btnUpdate.Click += btnUpdate_Click;
            btnDelete.Click += btnDelete_Click;
            btnClear.Click += (s, e) => ClearInput();
            btnChooseImage.Click += btnChooseImage_Click;

            dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;

            menuOpen.Click += (s, e) => ImportCsv();
            menuImport.Click += (s, e) => ImportCsv();

            tsbOpen.Click += (s, e) => ImportCsv();
            tsbImport.Click += (s, e) => ImportCsv();

            menuSaveReport.Click += (s, e) => SaveReport();
            tsbSave.Click += (s, e) => SaveReport();

            menuExport.Click += (s, e) => ExportCsv();
            tsbExport.Click += (s, e) => ExportCsv();

            menuExit.Click += (s, e) => Close();
            tsbExit.Click += (s, e) => Close();

            tsbAdd.Click += (s, e) => ClearInput();
            tsbDelete.Click += btnDelete_Click;

            FormClosing += frmInventoryManager_FormClosing;
        }

        // Tự động sinh mã sản phẩm.
        private string GenerateProductId()
        {
            int maxId = 0;

            foreach (Product product in productList)
            {
                if (product.ProductId.StartsWith("SP") &&
                    int.TryParse(product.ProductId.Substring(2), out int id))
                {
                    if (id > maxId)
                        maxId = id;
                }
            }

            return "SP" + (maxId + 1).ToString("D3");
        }

        // Kiểm tra dữ liệu đầu vào.
        private bool ValidateInput()
        {
            errorProvider1.Clear();

            bool valid = true;

            if (string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                errorProvider1.SetError(
                    txtProductName,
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
                culture,
                out decimal price) || price < 0)
            {
                errorProvider1.SetError(
                    txtPrice,
                    "Đơn giá không hợp lệ!");

                valid = false;
            }

            return valid;
        }

        // Đọc ảnh qua MemoryStream để không khóa file gốc.
        private void LoadProductImage(string path)
        {
            if (!string.IsNullOrWhiteSpace(path) && File.Exists(path))
            {
                try
                {
                    byte[] imageBytes = File.ReadAllBytes(path);

                    using (MemoryStream stream = new MemoryStream(imageBytes))
                    using (Image sourceImage = Image.FromStream(stream))
                    {
                        Image newImage = new Bitmap(sourceImage);

                        if (picProductImage.Image != null)
                        {
                            Image oldImage = picProductImage.Image;

                            picProductImage.Image = null;

                            oldImage.Dispose();
                        }

                        picProductImage.Image = newImage;
                    }
                }
                catch (Exception ex)
                {
                    ClearPicture();

                    MessageBox.Show(
                        "Không thể mở ảnh: " + ex.Message,
                        "Lỗi hình ảnh",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            else
            {
                ClearPicture();
            }
        }

        // Giải phóng ảnh đang hiển thị.
        private void ClearPicture()
        {
            if (picProductImage.Image != null)
            {
                Image oldImage = picProductImage.Image;

                picProductImage.Image = null;

                oldImage.Dispose();
            }
        }

        // Chọn ảnh bằng OpenFileDialog.
        private void btnChooseImage_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Chọn ảnh sản phẩm";

                dialog.Filter =
                    "Image Files|*.jpg;*.jpeg;*.png;*.bmp";

                dialog.Multiselect = false;

                if (dialog.ShowDialog() == DialogResult.OK)
                {
                    currentImagePath = dialog.FileName;

                    LoadProductImage(currentImagePath);
                }
            }
        }

        // Làm mới các ô nhập liệu.
        private void ClearInput()
        {
            errorProvider1.Clear();

            selectedProduct = null;

            txtProductId.Text = GenerateProductId();

            txtProductName.Clear();

            cboCategory.SelectedIndex = -1;

            txtPrice.Clear();

            numQuantity.Value = 1;

            currentImagePath = "";

            ClearPicture();

            dgvProducts.ClearSelection();

            txtProductName.Focus();
        }

        // Hiển thị thông tin sản phẩm được chọn.
        private void DisplaySelectedProduct()
        {
            if (bindingSource.Current is Product product)
            {
                selectedProduct = product;

                txtProductId.Text = product.ProductId;

                txtProductName.Text = product.ProductName;

                cboCategory.SelectedItem = product.Category;

                txtPrice.Text = product.Price.ToString("N0", culture);

                numQuantity.Value = Math.Min(
                    Math.Max(product.Quantity, (int)numQuantity.Minimum),
                    (int)numQuantity.Maximum);

                currentImagePath = product.ImagePath ?? "";

                LoadProductImage(currentImagePath);

                errorProvider1.Clear();
            }
        }

        // Sự kiện chọn dòng trong DataGridView.
        private void dgvProducts_SelectionChanged(object sender, EventArgs e)
        {
            if (dgvProducts.CurrentRow == null ||
                dgvProducts.CurrentRow.IsNewRow)
            {
                return;
            }

            DisplaySelectedProduct();
        }

        // Thêm sản phẩm.
        private void btnAdd_Click(object sender, EventArgs e)
        {
            if (!ValidateInput())
                return;

            decimal.TryParse(
                txtPrice.Text.Trim(),
                NumberStyles.Number,
                culture,
                out decimal price);

            Product product = new Product
            {
                ProductId = GenerateProductId(),
                ProductName = txtProductName.Text.Trim(),
                Category = cboCategory.SelectedItem.ToString(),
                Price = price,
                Quantity = (int)numQuantity.Value,
                ImagePath = currentImagePath
            };

            productList.Add(product);

            bindingSource.Position = bindingSource.IndexOf(product);

            MessageBox.Show(
                "Thêm sản phẩm thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);

            DisplaySelectedProduct();
        }

        // Cập nhật sản phẩm đang chọn.
        private void btnUpdate_Click(object sender, EventArgs e)
        {
            if (selectedProduct == null ||
                !productList.Contains(selectedProduct))
            {
                MessageBox.Show(
                    "Vui lòng chọn sản phẩm cần cập nhật!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            if (!ValidateInput())
                return;

            decimal.TryParse(
                txtPrice.Text.Trim(),
                NumberStyles.Number,
                culture,
                out decimal price);

            selectedProduct.ProductName = txtProductName.Text.Trim();

            selectedProduct.Category = cboCategory.SelectedItem.ToString();

            selectedProduct.Price = price;

            selectedProduct.Quantity = (int)numQuantity.Value;

            selectedProduct.ImagePath = currentImagePath;

            bindingSource.ResetCurrentItem();

            MessageBox.Show(
                "Cập nhật sản phẩm thành công!",
                "Thông báo",
                MessageBoxButtons.OK,
                MessageBoxIcon.Information);
        }

        // Xóa sản phẩm.
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (selectedProduct == null ||
                !productList.Contains(selectedProduct))
            {
                MessageBox.Show(
                    "Vui lòng chọn sản phẩm cần xóa!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);

                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa sản phẩm này không?",
                "Xác nhận xóa",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                productList.Remove(selectedProduct);

                ClearInput();

                MessageBox.Show(
                    "Xóa sản phẩm thành công!",
                    "Thông báo",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);
            }
        }

        // Theo dõi thay đổi dữ liệu để cập nhật thống kê.
        private void ProductList_ListChanged(
            object sender,
            ListChangedEventArgs e)
        {
            UpdateStatusStrip();
        }

        // Tính tổng số mặt hàng, số lượng và giá trị kho.
        private void UpdateStatusStrip()
        {
            int totalProducts = productList.Count;

            int totalQuantity = productList.Sum(p => p.Quantity);

            decimal totalValue = productList.Sum(
                p => p.Price * p.Quantity);

            lblTotalProducts.Text =
                "Mặt hàng: " + totalProducts;

            lblTotalQuantity.Text =
                "Tổng số lượng: " + totalQuantity.ToString("N0", culture);

            lblTotalValue.Text =
                "Giá trị kho: " + totalValue.ToString("N0", culture) + " đ";
        }

        // Chuyển dữ liệu thành định dạng CSV an toàn.
        private string EscapeCsv(string value)
        {
            value = value ?? "";

            return "\"" + value.Replace("\"", "\"\"") + "\"";
        }

        // Xuất danh sách sản phẩm ra CSV.
        private void ExportCsv()
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Xuất danh sách sản phẩm";

                dialog.Filter = "CSV Files (*.csv)|*.csv";

                dialog.FileName = "DanhSachSanPham.csv";

                dialog.DefaultExt = "csv";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    List<string> lines = new List<string>();

                    lines.Add(
                        "ProductId,ProductName,Category,Price,Quantity,ImagePath");

                    foreach (Product product in productList)
                    {
                        string line = string.Join(",",
                            EscapeCsv(product.ProductId),
                            EscapeCsv(product.ProductName),
                            EscapeCsv(product.Category),
                            EscapeCsv(product.Price.ToString(
                                CultureInfo.InvariantCulture)),
                            EscapeCsv(product.Quantity.ToString()),
                            EscapeCsv(product.ImagePath));

                        lines.Add(line);
                    }

                    // UTF8Encoding(true) giúp tạo BOM để Excel đọc tiếng Việt.
                    File.WriteAllLines(
                        dialog.FileName,
                        lines,
                        new UTF8Encoding(true));

                    MessageBox.Show(
                        "Xuất CSV thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Lỗi xuất CSV: " + ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // Phân tích một dòng CSV, hỗ trợ dấu phẩy và dấu ngoặc kép.
        private List<string> ParseCsvLine(string line)
        {
            List<string> fields = new List<string>();

            StringBuilder field = new StringBuilder();

            bool inQuotes = false;

            for (int i = 0; i < line.Length; i++)
            {
                char c = line[i];

                if (c == '"')
                {
                    if (inQuotes &&
                        i + 1 < line.Length &&
                        line[i + 1] == '"')
                    {
                        field.Append('"');
                        i++;
                    }
                    else
                    {
                        inQuotes = !inQuotes;
                    }
                }
                else if (c == ',' && !inQuotes)
                {
                    fields.Add(field.ToString());
                    field.Clear();
                }
                else
                {
                    field.Append(c);
                }
            }

            if (inQuotes)
                throw new FormatException("Dấu ngoặc kép CSV không hợp lệ.");

            fields.Add(field.ToString());

            return fields;
        }

        // Nhập dữ liệu từ CSV.
        private void ImportCsv()
        {
            using (OpenFileDialog dialog = new OpenFileDialog())
            {
                dialog.Title = "Chọn file CSV cần nhập";

                dialog.Filter = "CSV Files (*.csv)|*.csv";

                dialog.Multiselect = false;

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    // Đọc UTF-8 và tự nhận diện BOM nếu có.
                    string[] lines = File.ReadAllLines(
                        dialog.FileName,
                        Encoding.UTF8);

                    if (lines.Length <= 1)
                    {
                        MessageBox.Show(
                            "File CSV không có dữ liệu!",
                            "Thông báo",
                            MessageBoxButtons.OK,
                            MessageBoxIcon.Warning);

                        return;
                    }

                    List<Product> importedProducts = new List<Product>();

                    for (int i = 1; i < lines.Length; i++)
                    {
                        if (string.IsNullOrWhiteSpace(lines[i]))
                            continue;

                        List<string> fields = ParseCsvLine(lines[i]);

                        if (fields.Count != 6)
                        {
                            throw new FormatException(
                                "Dòng " + (i + 1) +
                                " không có đủ 6 trường dữ liệu.");
                        }

                        if (string.IsNullOrWhiteSpace(fields[0]) ||
                            string.IsNullOrWhiteSpace(fields[1]) ||
                            string.IsNullOrWhiteSpace(fields[2]))
                        {
                            throw new FormatException(
                                "Dòng " + (i + 1) +
                                " thiếu thông tin bắt buộc.");
                        }

                        if (!decimal.TryParse(
                            fields[3],
                            NumberStyles.Number,
                            CultureInfo.InvariantCulture,
                            out decimal price) || price < 0)
                        {
                            throw new FormatException(
                                "Đơn giá không hợp lệ tại dòng " + (i + 1));
                        }

                        if (!int.TryParse(fields[4], out int quantity) ||
                            quantity < 0 || quantity > 100000)
                        {
                            throw new FormatException(
                                "Số lượng không hợp lệ tại dòng " + (i + 1));
                        }

                        importedProducts.Add(new Product
                        {
                            ProductId = fields[0],
                            ProductName = fields[1],
                            Category = fields[2],
                            Price = price,
                            Quantity = quantity,
                            ImagePath = fields[5]
                        });
                    }

                    // Chỉ thay danh sách khi toàn bộ file đã đọc hợp lệ.
                    productList.Clear();

                    foreach (Product product in importedProducts)
                    {
                        productList.Add(product);
                    }

                    selectedProduct = null;

                    ClearInput();

                    MessageBox.Show(
                        "Nhập CSV thành công!\nSố sản phẩm: " +
                        importedProducts.Count,
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Không thể nhập file CSV:\n" + ex.Message,
                        "Lỗi dữ liệu",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // Xuất báo cáo tổng hợp kho hàng.
        private void SaveReport()
        {
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = "Lưu báo cáo kho hàng";

                dialog.Filter = "Text Files (*.txt)|*.txt";

                dialog.FileName = "BaoCaoKhoHang.txt";

                if (dialog.ShowDialog() != DialogResult.OK)
                    return;

                try
                {
                    int totalProducts = productList.Count;

                    int totalQuantity = productList.Sum(p => p.Quantity);

                    decimal totalValue = productList.Sum(
                        p => p.Price * p.Quantity);

                    StringBuilder report = new StringBuilder();

                    report.AppendLine("BAO CAO TONG HOP KHO HANG");
                    report.AppendLine("==================================");
                    report.AppendLine(
                        "Thoi gian: " + DateTime.Now.ToString("dd/MM/yyyy HH:mm:ss"));

                    report.AppendLine(
                        "Tong mat hang: " + totalProducts);

                    report.AppendLine(
                        "Tong so luong: " + totalQuantity);

                    report.AppendLine(
                        "Tong gia tri kho: " +
                        totalValue.ToString("N0", culture) + " VND");

                    report.AppendLine("==================================");
                    report.AppendLine("CHI TIET SAN PHAM");

                    foreach (Product product in productList)
                    {
                        report.AppendLine(
                            product.ProductId + " | " +
                            product.ProductName + " | " +
                            product.Category + " | " +
                            product.Price.ToString("N0", culture) + " VND | " +
                            product.Quantity);
                    }

                    File.WriteAllText(
                        dialog.FileName,
                        report.ToString(),
                        new UTF8Encoding(true));

                    MessageBox.Show(
                        "Lưu báo cáo thành công!",
                        "Thông báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(
                        "Lỗi lưu báo cáo: " + ex.Message,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        // Xác nhận trước khi đóng Form.
        private void frmInventoryManager_FormClosing(
            object sender,
            FormClosingEventArgs e)
        {
            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn thoát chương trình không?",
                "Xác nhận thoát",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (result == DialogResult.No)
            {
                e.Cancel = true;
            }
        }

        // Giải phóng tài nguyên khi Form đóng.
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (clockTimer != null)
            {
                clockTimer.Stop();
                clockTimer.Dispose();
            }

            if (productList != null)
            {
                productList.ListChanged -= ProductList_ListChanged;
            }

            ClearPicture();

            base.OnFormClosed(e);
        }
    }
}
