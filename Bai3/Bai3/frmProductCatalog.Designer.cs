
using System.Windows.Forms;
using static System.Net.Mime.MediaTypeNames;

namespace QuanLySieuThi
{
    partial class frmProductCatalog
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.GroupBox grpProduct;
        private System.Windows.Forms.Label lblId;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Label lblCategory;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblQuantity;

        private System.Windows.Forms.TextBox txtId;
        private System.Windows.Forms.TextBox txtName;
        private System.Windows.Forms.ComboBox cboCategory;
        private System.Windows.Forms.TextBox txtPrice;
        private System.Windows.Forms.NumericUpDown numQuantity;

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

            grpProduct = new System.Windows.Forms.GroupBox();

            lblId = new System.Windows.Forms.Label();
            lblName = new System.Windows.Forms.Label();
            lblCategory = new System.Windows.Forms.Label();
            lblPrice = new System.Windows.Forms.Label();
            lblQuantity = new System.Windows.Forms.Label();

            txtId = new System.Windows.Forms.TextBox();
            txtName = new System.Windows.Forms.TextBox();
            cboCategory = new System.Windows.Forms.ComboBox();
            txtPrice = new System.Windows.Forms.TextBox();
            numQuantity = new System.Windows.Forms.NumericUpDown();

            btnAdd = new System.Windows.Forms.Button();
            btnUpdate = new System.Windows.Forms.Button();
            btnDelete = new System.Windows.Forms.Button();
            btnClear = new System.Windows.Forms.Button();

            dgvProducts = new System.Windows.Forms.DataGridView();

            errorProvider1 = new System.Windows.Forms.ErrorProvider(components);

            grpProduct.SuspendLayout();

            ((System.ComponentModel.ISupportInitialize)numQuantity).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();

            SuspendLayout();

            // Form
            Text = "QUẢN LÝ DANH MỤC SẢN PHẨM";

            ClientSize = new System.Drawing.Size(950, 620);

            MinimumSize = new System.Drawing.Size(850, 550);

            StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;

            // GroupBox
            grpProduct.Text = "THÔNG TIN SẢN PHẨM";

            grpProduct.Location = new System.Drawing.Point(20, 20);

            grpProduct.Size = new System.Drawing.Size(900, 220);

            grpProduct.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            // Mã
            lblId.Text = "Mã sản phẩm:";
            lblId.Location = new System.Drawing.Point(20, 35);
            lblId.Size = new System.Drawing.Size(110, 25);

            txtId.Location = new System.Drawing.Point(135, 32);
            txtId.Size = new System.Drawing.Size(220, 27);
            txtId.ReadOnly = true;

            // Tên
            lblName.Text = "Tên sản phẩm:";
            lblName.Location = new System.Drawing.Point(20, 80);
            lblName.Size = new System.Drawing.Size(110, 25);

            txtName.Location = new System.Drawing.Point(135, 77);
            txtName.Size = new System.Drawing.Size(220, 27);

            // Danh mục
            lblCategory.Text = "Danh mục:";
            lblCategory.Location = new System.Drawing.Point(400, 35);
            lblCategory.Size = new System.Drawing.Size(100, 25);

            cboCategory.Location = new System.Drawing.Point(505, 32);
            cboCategory.Size = new System.Drawing.Size(220, 28);

            cboCategory.DropDownStyle =
                System.Windows.Forms.ComboBoxStyle.DropDownList;

            // Giá
            lblPrice.Text = "Đơn giá:";
            lblPrice.Location = new System.Drawing.Point(400, 80);
            lblPrice.Size = new System.Drawing.Size(100, 25);

            txtPrice.Location = new System.Drawing.Point(505, 77);
            txtPrice.Size = new System.Drawing.Size(220, 27);

            // Số lượng
            lblQuantity.Text = "Số lượng:";
            lblQuantity.Location = new System.Drawing.Point(20, 125);
            lblQuantity.Size = new System.Drawing.Size(110, 25);

            numQuantity.Location = new System.Drawing.Point(135, 122);
            numQuantity.Size = new System.Drawing.Size(220, 27);
            numQuantity.Maximum = 100000;

            // Nút chức năng
            btnAdd.Text = "Thêm";
            btnAdd.Location = new System.Drawing.Point(400, 125);
            btnAdd.Size = new System.Drawing.Size(85, 35);

            btnUpdate.Text = "Sửa";
            btnUpdate.Location = new System.Drawing.Point(495, 125);
            btnUpdate.Size = new System.Drawing.Size(85, 35);

            btnDelete.Text = "Xóa";
            btnDelete.Location = new System.Drawing.Point(590, 125);
            btnDelete.Size = new System.Drawing.Size(85, 35);

            btnClear.Text = "Làm mới";
            btnClear.Location = new System.Drawing.Point(685, 125);
            btnClear.Size = new System.Drawing.Size(100, 35);

            grpProduct.Controls.AddRange(
                new System.Windows.Forms.Control[]
                {
                    lblId, txtId,
                    lblName, txtName,
                    lblCategory, cboCategory,
                    lblPrice, txtPrice,
                    lblQuantity, numQuantity,
                    btnAdd, btnUpdate, btnDelete, btnClear
                });

            // DataGridView
            dgvProducts.Location = new System.Drawing.Point(20, 260);
            dgvProducts.Size = new System.Drawing.Size(900, 330);

            dgvProducts.Anchor =
                System.Windows.Forms.AnchorStyles.Top |
                System.Windows.Forms.AnchorStyles.Bottom |
                System.Windows.Forms.AnchorStyles.Left |
                System.Windows.Forms.AnchorStyles.Right;

            dgvProducts.ReadOnly = true;
            dgvProducts.MultiSelect = false;
            dgvProducts.SelectionMode =
                System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;

            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AutoGenerateColumns = false;

            dgvProducts.AutoSizeColumnsMode =
                System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;

            errorProvider1.ContainerControl = this;

            Controls.Add(grpProduct);
            Controls.Add(dgvProducts);

            grpProduct.ResumeLayout(false);
            grpProduct.PerformLayout();

            ((System.ComponentModel.ISupportInitialize)numQuantity).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();

            ResumeLayout(false);
        }
    }
}
