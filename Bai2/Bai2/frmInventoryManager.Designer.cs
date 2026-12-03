
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace QuanLyKho
{
    partial class frmInventoryManager
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStrip toolStrip1;
        private System.Windows.Forms.StatusStrip statusStrip1;

        private System.Windows.Forms.ToolStripMenuItem menuSystem;
        private System.Windows.Forms.ToolStripMenuItem menuOpen;
        private System.Windows.Forms.ToolStripMenuItem menuSaveReport;
        private System.Windows.Forms.ToolStripMenuItem menuExit;
        private System.Windows.Forms.ToolStripMenuItem menuTools;
        private System.Windows.Forms.ToolStripMenuItem menuImport;
        private System.Windows.Forms.ToolStripMenuItem menuExport;

        private System.Windows.Forms.ToolStripButton tsbOpen;
        private System.Windows.Forms.ToolStripButton tsbImport;
        private System.Windows.Forms.ToolStripButton tsbSave;
        private System.Windows.Forms.ToolStripButton tsbExport;
        private System.Windows.Forms.ToolStripButton tsbAdd;
        private System.Windows.Forms.ToolStripButton tsbDelete;
        private System.Windows.Forms.ToolStripButton tsbExit;

        private System.Windows.Forms.ToolStripStatusLabel lblTotalProducts;
        private System.Windows.Forms.ToolStripStatusLabel lblTotalQuantity;
        private System.Windows.Forms.ToolStripStatusLabel lblTotalValue;
        private System.Windows.Forms.ToolStripStatusLabel lblTime;

        private System.Windows.Forms.GroupBox grpProduct;
        private System.Windows.Forms.Label lblProductId;
        private System.Windows.Forms.Label lblProductName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblQuantity;

        private System.Windows.Forms.TextBox txtProductId;
        private System.Windows.Forms.TextBox txtProductName;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.NumericUpDown numQuantity;

        private System.Windows.Forms.PictureBox picProductImage;
        private System.Windows.Forms.Button btnChooseImage;
        private System.Windows.Forms.Label lblImage;

        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnUpdate;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.Button btnClear;

        private System.Windows.Forms.DataGridView dgvProducts;
        private System.Windows.Forms.ErrorProvider errorProvider1;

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
            toolStrip1 = new System.Windows.Forms.ToolStrip();
            statusStrip1 = new System.Windows.Forms.StatusStrip();

            menuSystem = new System.Windows.Forms.ToolStripMenuItem();
            menuOpen = new System.Windows.Forms.ToolStripMenuItem();
            menuSaveReport = new System.Windows.Forms.ToolStripMenuItem();
            menuExit = new System.Windows.Forms.ToolStripMenuItem();

            menuTools = new System.Windows.Forms.ToolStripMenuItem();
            menuImport = new System.Windows.Forms.ToolStripMenuItem();
            menuExport = new System.Windows.Forms.ToolStripMenuItem();

            tsbOpen = new System.Windows.Forms.ToolStripButton();
            tsbImport = new System.Windows.Forms.ToolStripButton();
            tsbSave = new System.Windows.Forms.ToolStripButton();
            tsbExport = new System.Windows.Forms.ToolStripButton();
            tsbAdd = new System.Windows.Forms.ToolStripButton();
            tsbDelete = new System.Windows.Forms.ToolStripButton();
            tsbExit = new System.Windows.Forms.ToolStripButton();

            lblTotalProducts = new System.Windows.Forms.ToolStripStatusLabel();
            lblTotalQuantity = new System.Windows.Forms.ToolStripStatusLabel();
            lblTotalValue = new System.Windows.Forms.ToolStripStatusLabel();
            lblTime = new System.Windows.Forms.ToolStripStatusLabel();

            grpProduct = new System.Windows.Forms.GroupBox();

            lblProductId = new System.Windows.Forms.Label();
            lblProductName = new System.Windows.Forms.Label();
            lblCategory = new System.Windows.Forms.Label();
            lblPrice = new System.Windows.Forms.Label();
            lblQuantity = new System.Windows.Forms.Label();
            lblImage = new System.Windows.Forms.Label();

            txtProductId = new System.Windows.Forms.TextBox();
            txtProductName = new System.Windows.Forms.TextBox();
            cboCategory = new System.Windows.Forms.ComboBox();
            txtPrice = new System.Windows.Forms.TextBox();
            numQuantity = new System.Windows.Forms.NumericUpDown();

            picProductImage = new System.Windows.Forms.PictureBox();
            btnChooseImage = new System.Windows.Forms.Button();

            btnAdd = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();

            dgvProducts = new System.Windows.Forms.DataGridView();

            errorProvider1 = new System.Windows.Forms.ErrorProvider(components);

            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            statusStrip1.SuspendLayout();
            grpProduct.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)picProductImage).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();

            SuspendLayout();

            // Form
            AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            ClientSize = new System.Drawing.Size(1150, 790);
            MinimumSize = new System.Drawing.Size(1000, 700);
            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            Text = "PHẦN MỀM QUẢN LÝ KHO VÀ XUẤT BÁO CÁO";

            // MenuStrip
            menuSystem.Text = "System";

            menuOpen.Text = "Open File";
            menuSaveReport.Text = "Save Report";
            menuExit.Text = "Exit";

            menuSystem.DropDownItems.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    menuOpen,
                    menuSaveReport,
                    new System.Windows.Forms.ToolStripSeparator(),
                    menuExit
                });

            menuTools.Text = "Tools";
            menuImport.Text = "Import CSV";
            menuExport.Text = "Export CSV";

            menuTools.DropDownItems.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    menuImport,
                    menuExport
                });

            menuStrip1.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    menuSystem,
                    menuTools
                });

            menuStrip1.Dock = System.Windows.Forms.DockStyle.Top;

            // ToolStrip
            tsbOpen.Text = "Open";
            tsbImport.Text = "Import";
            tsbSave.Text = "Save Report";
            tsbExport.Text = "Export";
            tsbAdd.Text = "Thêm";
            tsbDelete.Text = "Xóa";
            tsbExit.Text = "Thoát";

            tsbOpen.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            tsbImport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            tsbSave.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            tsbExport.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            tsbAdd.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            tsbDelete.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;
            tsbExit.DisplayStyle = System.Windows.Forms.ToolStripItemDisplayStyle.Text;

            toolStrip1.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    tsbOpen,
                    tsbImport,
                    new System.Windows.Forms.ToolStripSeparator(),
                    tsbSave,
                    tsbExport,
                    new System.Windows.Forms.ToolStripSeparator(),
                    tsbAdd,
                    tsbDelete,
                    new System.Windows.Forms.ToolStripSeparator(),
                    tsbExit
                });

            toolStrip1.Dock = System.Windows.Forms.DockStyle.Top;

            // GroupBox
            grpProduct.Text = "THÔNG TIN SẢN PHẨM";
            grpProduct.Location = new System.Drawing.Point(20, 75);
            grpProduct.Size = new System.Drawing.Size(1110, 275);
            grpProduct.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            // Mã sản phẩm
            lblProductId.Text = "Mã sản phẩm:";
            lblProductId.Location = new System.Drawing.Point(20, 35);
            lblProductId.Size = new System.Drawing.Size(115, 25);

            txtProductId.Location = new System.Drawing.Point(140, 32);
            txtProductId.Size = new System.Drawing.Size(260, 27);
            txtProductId.ReadOnly = true;

            // Tên sản phẩm
            lblProductName.Text = "Tên sản phẩm:";
            lblProductName.Location = new System.Drawing.Point(20, 80);
            lblProductName.Size = new System.Drawing.Size(115, 25);

            txtProductName.Location = new System.Drawing.Point(140, 77);
            txtProductName.Size = new System.Drawing.Size(260, 27);

            // Danh mục
            lblCategory.Text = "Danh mục:";
            lblCategory.Location = new System.Drawing.Point(20, 125);
            lblCategory.Size = new System.Drawing.Size(115, 25);

            cboCategory.Location = new System.Drawing.Point(140, 122);
            cboCategory.Size = new System.Drawing.Size(260, 28);
            cboCategory.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Đơn giá
            lblPrice.Text = "Đơn giá:";
            lblPrice.Location = new System.Drawing.Point(430, 35);
            lblPrice.Size = new System.Drawing.Size(100, 25);

            txtPrice.Location = new System.Drawing.Point(530, 32);
            txtPrice.Size = new System.Drawing.Size(220, 27);

            // Số lượng
            lblQuantity.Text = "Số lượng:";
            lblQuantity.Location = new System.Drawing.Point(430, 80);
            lblQuantity.Size = new System.Drawing.Size(100, 25);

            numQuantity.Location = new System.Drawing.Point(530, 77);
            numQuantity.Size = new System.Drawing.Size(220, 27);
            numQuantity.Minimum = 0;
            numQuantity.Maximum = 100000;
            numQuantity.Value = 1;

            // Hình ảnh
            lblImage.Text = "Ảnh sản phẩm:";
            lblImage.Location = new System.Drawing.Point(790, 30);
            lblImage.Size = new System.Drawing.Size(150, 25);

            picProductImage.Location = new System.Drawing.Point(790, 60);
            picProductImage.Size = new System.Drawing.Size(150, 140);
            picProductImage.SizeMode =
                System.Windows.Forms.PictureBoxSizeMode.Zoom;

            picProductImage.BorderStyle =
                System.Windows.Forms.BorderStyle.FixedSingle;

            btnChooseImage.Text = "Chọn ảnh";
            btnChooseImage.Location = new System.Drawing.Point(790, 210);
            btnChooseImage.Size = new System.Drawing.Size(150, 32);

            // Các nút chức năng
            btnAdd.Text = "Thêm mới";
            btnAdd.Location = new System.Drawing.Point(140, 190);
            btnAdd.Size = new System.Drawing.Size(115, 35);

            btnUpdate.Text = "Cập nhật";
            btnUpdate.Location = new System.Drawing.Point(270, 190);
            btnUpdate.Size = new System.Drawing.Size(115, 35);

            btnDelete.Text = "Xóa";
            btnDelete.Location = new System.Drawing.Point(400, 190);
            btnDelete.Size = new System.Drawing.Size(115, 35);

            btnClear.Text = "Làm mới";
            btnClear.Location = new System.Drawing.Point(530, 190);
            btnClear.Size = new System.Drawing.Size(115, 35);

            grpProduct.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    lblProductId,
                    txtProductId,
                    lblProductName,
                    txtProductName,
                    lblCategory,
                    cboCategory,
                    lblPrice,
                    txtPrice,
                    lblQuantity,
                    numQuantity,
                    lblImage,
                    picProductImage,
                    btnChooseImage,
                    btnAdd,
                    btnUpdate,
                    btnDelete,
                    btnClear
                });

            // DataGridView
            dgvProducts.Location = new System.Drawing.Point(20, 365);
            dgvProducts.Size = new System.Drawing.Size(1110, 340);
            dgvProducts.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            // StatusStrip
            lblTotalProducts.Text = "Mặt hàng: 0";
            lblTotalQuantity.Text = "Tổng số lượng: 0";
            lblTotalValue.Text = "Giá trị kho: 0 đ";
            lblTime.Text = "Thời gian:";

            lblTotalProducts.BorderSides =
                System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;

            lblTotalQuantity.BorderSides =
                System.Windows.Forms.ToolStripStatusLabelBorderSides.Right;

            lblTotalValue.Spring = true;
            lblTime.TextAlign =
                System.Drawing.ContentAlignment.MiddleRight;

            statusStrip1.Items.AddRange(
                new System.Windows.Forms.ToolStripItem[]
                {
                    lblTotalProducts,
                    lblTotalQuantity,
                    lblTotalValue,
                    lblTime
                });

            statusStrip1.Dock = System.Windows.Forms.DockStyle.Bottom;

            // ErrorProvider
            errorProvider1.ContainerControl = this;
            errorProvider1.BlinkStyle =
                System.Windows.Forms.ErrorBlinkStyle.NeverBlink;

            // Thêm các Control vào Form
            Controls.Add(grpProduct);
            Controls.Add(dgvProducts);
            Controls.Add(toolStrip1);
            Controls.Add(menuStrip1);
            Controls.Add(statusStrip1);

            MainMenuStrip = menuStrip1;

            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();

            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();

            statusStrip1.ResumeLayout(false);
            statusStrip1.PerformLayout();

            grpProduct.ResumeLayout(false);
            grpProduct.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)picProductImage).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();

            ResumeLayout(false);
            PerformLayout();
        }
    }
}
