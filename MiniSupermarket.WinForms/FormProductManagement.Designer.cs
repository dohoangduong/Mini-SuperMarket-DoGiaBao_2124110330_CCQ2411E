namespace MiniSupermarket.WinForms
{
    partial class FormProductManagement
    {
        private System.ComponentModel.IContainer components = null!;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        private static Button MakeButton(string name, string text, Color color, EventHandler click)
        {
            var b = new Button
            {
                Name = name,
                Text = text,
                BackColor = color,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                Cursor = Cursors.Hand,
                Dock = DockStyle.Fill,
                Margin = new Padding(0, 0, 6, 0),
                UseVisualStyleBackColor = false
            };
            b.FlatAppearance.BorderSize = 0;
            b.Click += click;
            return b;
        }

        private static Label MakeLabel(string text) => new()
        {
            Text = text,
            AutoSize = true,
            Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
            ForeColor = Color.FromArgb(51, 65, 85),
            Margin = new Padding(0, 8, 0, 2)
        };

        private void InitializeComponent()
        {
            pnlFilter = new FlowLayoutPanel();
            txtSearchBarcode = new TextBox();
            cboFilterCategory = new ComboBox();
            btnSearch = new Button();
            btnLoad = new Button();
            tlpBody = new TableLayoutPanel();
            dgvProducts = new DataGridView();
            grpDetail = new GroupBox();
            tlpDetail = new TableLayoutPanel();
            txtId = new TextBox();
            txtBarcode = new TextBox();
            txtProductName = new TextBox();
            nudPrice = new NumericUpDown();
            nudStock = new NumericUpDown();
            cboCategory = new ComboBox();
            tlpButtons = new TableLayoutPanel();
            btnAdd = MakeButton("btnAdd", "Thêm mới", Color.FromArgb(22, 163, 74), btnAdd_Click);
            btnUpdate = MakeButton("btnUpdate", "Cập nhật", Color.FromArgb(37, 99, 235), btnUpdate_Click);
            btnDelete = MakeButton("btnDelete", "Xóa", Color.FromArgb(220, 38, 38), btnDelete_Click);
            btnClear = MakeButton("btnClear", "Làm mới", Color.FromArgb(71, 85, 105), btnClear_Click);

            pnlFilter.SuspendLayout();
            tlpBody.SuspendLayout();
            grpDetail.SuspendLayout();
            tlpDetail.SuspendLayout();
            tlpButtons.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            SuspendLayout();

            // pnlFilter
            pnlFilter.BackColor = Color.White;
            pnlFilter.Controls.Add(txtSearchBarcode);
            pnlFilter.Controls.Add(cboFilterCategory);
            pnlFilter.Controls.Add(btnSearch);
            pnlFilter.Controls.Add(btnLoad);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Height = 56;
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Padding = new Padding(12, 12, 12, 0);

            txtSearchBarcode.Font = new Font("Segoe UI", 10F);
            txtSearchBarcode.Name = "txtSearchBarcode";
            txtSearchBarcode.PlaceholderText = "Mã vạch hoặc tên sản phẩm...";
            txtSearchBarcode.Size = new Size(280, 25);
            txtSearchBarcode.KeyDown += txtSearchBarcode_KeyDown;

            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.Font = new Font("Segoe UI", 10F);
            cboFilterCategory.Name = "cboFilterCategory";
            cboFilterCategory.Size = new Size(240, 25);

            btnSearch.BackColor = Color.FromArgb(15, 118, 110);
            btnSearch.FlatAppearance.BorderSize = 0;
            btnSearch.FlatStyle = FlatStyle.Flat;
            btnSearch.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnSearch.ForeColor = Color.White;
            btnSearch.Name = "btnSearch";
            btnSearch.Size = new Size(110, 30);
            btnSearch.Text = "Tìm kiếm";
            btnSearch.UseVisualStyleBackColor = false;
            btnSearch.Click += btnSearch_Click;

            btnLoad.BackColor = Color.FromArgb(71, 85, 105);
            btnLoad.FlatAppearance.BorderSize = 0;
            btnLoad.FlatStyle = FlatStyle.Flat;
            btnLoad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnLoad.ForeColor = Color.White;
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(110, 30);
            btnLoad.Text = "Tải lại";
            btnLoad.UseVisualStyleBackColor = false;
            btnLoad.Click += btnLoad_Click;

            // tlpBody: Trái 68% - Phải 32%
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpBody.Controls.Add(dgvProducts, 0, 0);
            tlpBody.Controls.Add(grpDetail, 1, 0);
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Name = "tlpBody";
            tlpBody.Padding = new Padding(12);
            tlpBody.RowCount = 1;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // dgvProducts
            dgvProducts.AllowUserToAddRows = false;
            dgvProducts.AllowUserToDeleteRows = false;
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvProducts.BackgroundColor = Color.White;
            dgvProducts.BorderStyle = BorderStyle.FixedSingle;
            dgvProducts.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(241, 245, 249);
            dgvProducts.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgvProducts.ColumnHeadersHeight = 34;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.EnableHeadersVisualStyles = false;
            dgvProducts.Margin = new Padding(0, 0, 10, 0);
            dgvProducts.MultiSelect = false;
            dgvProducts.Name = "dgvProducts";
            dgvProducts.ReadOnly = true;
            dgvProducts.RowHeadersVisible = false;
            dgvProducts.RowTemplate.Height = 28;
            dgvProducts.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;

            // grpDetail
            grpDetail.BackColor = Color.White;
            grpDetail.Controls.Add(tlpDetail);
            grpDetail.Dock = DockStyle.Fill;
            grpDetail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            grpDetail.Margin = new Padding(0);
            grpDetail.Name = "grpDetail";
            grpDetail.Padding = new Padding(12, 6, 12, 12);
            grpDetail.Text = "Thông tin sản phẩm";

            // tlpDetail
            tlpDetail.AutoScroll = true;
            tlpDetail.ColumnCount = 1;
            tlpDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDetail.Dock = DockStyle.Fill;
            tlpDetail.Name = "tlpDetail";
            int r = 0;
            void Row(string caption, Control input)
            {
                tlpDetail.Controls.Add(MakeLabel(caption), 0, r++);
                tlpDetail.RowStyles.Add(new RowStyle(SizeType.AutoSize));
                input.Dock = DockStyle.Top;
                input.Font = new Font("Segoe UI", 10F);
                tlpDetail.Controls.Add(input, 0, r++);
                tlpDetail.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            }
            Row("Mã sản phẩm", txtId);
            Row("Mã vạch (Barcode)", txtBarcode);
            Row("Tên sản phẩm", txtProductName);
            Row("Đơn giá (đ)", nudPrice);
            Row("Tồn kho", nudStock);
            Row("Nhóm hàng", cboCategory);
            tlpDetail.Controls.Add(tlpButtons, 0, r++);
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
            tlpDetail.RowCount = r;

            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.BackColor = Color.FromArgb(241, 245, 249);
            txtBarcode.MaxLength = 50;
            txtBarcode.Name = "txtBarcode";
            txtProductName.MaxLength = 150;
            txtProductName.Name = "txtProductName";
            nudPrice.Maximum = 1_000_000_000;
            nudPrice.Name = "nudPrice";
            nudPrice.ThousandsSeparator = true;
            nudPrice.Increment = 1000;
            nudStock.Maximum = 1_000_000;
            nudStock.Name = "nudStock";
            nudStock.ThousandsSeparator = true;
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.Name = "cboCategory";
            cboCategory.ValueMember = "CategoryId";

            // tlpButtons
            tlpButtons.ColumnCount = 4;
            for (int i = 0; i < 4; i++) tlpButtons.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
            tlpButtons.Controls.Add(btnAdd, 0, 0);
            tlpButtons.Controls.Add(btnUpdate, 1, 0);
            tlpButtons.Controls.Add(btnDelete, 2, 0);
            tlpButtons.Controls.Add(btnClear, 3, 0);
            tlpButtons.Dock = DockStyle.Fill;
            tlpButtons.Margin = new Padding(0, 14, 0, 0);
            tlpButtons.Name = "tlpButtons";
            tlpButtons.RowCount = 1;
            tlpButtons.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // FormProductManagement (Z-order: Fill trước, Top sau)
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1040, 640);
            Controls.Add(tlpBody);
            Controls.Add(pnlFilter);
            Name = "FormProductManagement";
            Text = "Quản lý Sản phẩm";
            Load += FormProductManagement_Load;

            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            tlpButtons.ResumeLayout(false);
            tlpDetail.ResumeLayout(false);
            tlpDetail.PerformLayout();
            grpDetail.ResumeLayout(false);
            tlpBody.ResumeLayout(false);
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            ResumeLayout(false);
        }

        private FlowLayoutPanel pnlFilter = null!;
        private TextBox txtSearchBarcode = null!;
        private ComboBox cboFilterCategory = null!;
        private Button btnSearch = null!;
        private Button btnLoad = null!;
        private TableLayoutPanel tlpBody = null!;
        private DataGridView dgvProducts = null!;
        private GroupBox grpDetail = null!;
        private TableLayoutPanel tlpDetail = null!;
        private TextBox txtId = null!;
        private TextBox txtBarcode = null!;
        private TextBox txtProductName = null!;
        private NumericUpDown nudPrice = null!;
        private NumericUpDown nudStock = null!;
        private ComboBox cboCategory = null!;
        private TableLayoutPanel tlpButtons = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnClear = null!;
    }
}
