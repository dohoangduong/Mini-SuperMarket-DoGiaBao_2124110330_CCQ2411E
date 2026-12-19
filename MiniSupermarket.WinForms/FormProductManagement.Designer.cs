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

        private void InitializeComponent()
        {
            tlpRoot = new TableLayoutPanel();
            pnlToolbar = new RoundedPanel();
            tlpBody = new TableLayoutPanel();
            pnlGridCard = new RoundedPanel();
            pnlDetailCard = new RoundedPanel();

            lblTitle = new Label();
            txtSearchBarcode = new RoundedTextBox();
            cboFilterCategory = new ComboBox();
            btnSearch = UiTheme.CreatePrimaryButton("Tìm kiếm");
            btnLoad = UiTheme.CreateSecondaryButton("Làm mới");

            dgvProducts = new DataGridView();

            lblDetailTitle = new Label();
            lblId = new Label();
            txtId = new RoundedTextBox();
            lblBarcode = new Label();
            txtBarcode = new RoundedTextBox();
            lblProductName = new Label();
            txtProductName = new RoundedTextBox();
            lblPrice = new Label();
            nudPrice = new NumericUpDown();
            lblStock = new Label();
            nudStock = new NumericUpDown();
            lblCategory = new Label();
            cboCategory = new ComboBox();

            btnAdd = UiTheme.CreatePrimaryButton("Thêm mới");
            btnUpdate = UiTheme.CreateInfoButton("Cập nhật");
            btnDelete = UiTheme.CreateDangerButton("Xóa");
            btnClear = UiTheme.CreateSecondaryButton("Nhập mới");

            tlpRoot.SuspendLayout();
            pnlToolbar.SuspendLayout();
            tlpBody.SuspendLayout();
            pnlGridCard.SuspendLayout();
            pnlDetailCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvProducts).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).BeginInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).BeginInit();
            SuspendLayout();

            // Root layout: Toolbar (top) + 2-column Body (fill)
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.RowCount = 2;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.BackColor = UiTheme.WorkspaceBg;
            tlpRoot.Controls.Add(pnlToolbar, 0, 0);
            tlpRoot.Controls.Add(tlpBody, 0, 1);

            // Toolbar Card
            pnlToolbar.Dock = DockStyle.Fill;
            pnlToolbar.Margin = new Padding(0, 0, 0, 12);
            pnlToolbar.Padding = new Padding(16, 10, 16, 10);

            var tlpBar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                BackColor = UiTheme.CardBg
            };
            tlpBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 24F));
            tlpBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 22F));
            tlpBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11F));
            tlpBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 11F));

            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = UiTheme.FontTitle;
            lblTitle.ForeColor = UiTheme.TextPrimary;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            tlpBar.Controls.Add(lblTitle, 0, 0);

            txtSearchBarcode.Dock = DockStyle.Fill;
            txtSearchBarcode.Margin = new Padding(8, 2, 8, 2);
            txtSearchBarcode.KeyDown += txtSearchBarcode_KeyDown;
            tlpBar.Controls.Add(txtSearchBarcode, 1, 0);

            cboFilterCategory.Dock = DockStyle.Fill;
            cboFilterCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboFilterCategory.Font = UiTheme.FontInput;
            cboFilterCategory.Margin = new Padding(0, 6, 8, 2);
            cboFilterCategory.SelectedIndexChanged += async (_, _) => { if (IsHandleCreated && !_loading) await LoadProductsAsync(); };
            tlpBar.Controls.Add(cboFilterCategory, 2, 0);

            btnSearch.Dock = DockStyle.Fill;
            btnSearch.Margin = new Padding(0, 2, 8, 2);
            btnSearch.Click += btnSearch_Click;
            tlpBar.Controls.Add(btnSearch, 3, 0);

            btnLoad.Dock = DockStyle.Fill;
            btnLoad.Margin = new Padding(0, 2, 0, 2);
            btnLoad.Click += btnLoad_Click;
            tlpBar.Controls.Add(btnLoad, 4, 0);

            pnlToolbar.Controls.Add(tlpBar);

            // Body: 66% Grid Card / 34% Detail Card
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
            tlpBody.RowCount = 1;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBody.BackColor = UiTheme.WorkspaceBg;
            tlpBody.Controls.Add(pnlGridCard, 0, 0);
            tlpBody.Controls.Add(pnlDetailCard, 1, 0);

            // Grid Card
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Margin = new Padding(0, 0, 12, 0);
            pnlGridCard.Padding = new Padding(12);

            UiTheme.StyleDataGridView(dgvProducts);
            dgvProducts.AutoGenerateColumns = false;
            dgvProducts.ReadOnly = true;
            dgvProducts.Dock = DockStyle.Fill;
            dgvProducts.SelectionChanged += dgvProducts_SelectionChanged;
            pnlGridCard.Controls.Add(dgvProducts);

            // Detail Card
            pnlDetailCard.Dock = DockStyle.Fill;
            pnlDetailCard.Margin = new Padding(0);
            pnlDetailCard.Padding = new Padding(18, 16, 18, 16);

            var tlpDetail = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 12,
                BackColor = UiTheme.CardBg,
                AutoScroll = true
            };
            tlpDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F)); // 0: Header
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); // 1: lblId / lblBarcode
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 2: txtId / txtBarcode
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); // 3: lblProductName
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 4: txtProductName
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); // 5: lblPrice / lblStock
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F)); // 6: nudPrice / nudStock
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); // 7: lblCategory
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F)); // 8: cboCategory
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F)); // 9: Add / Update
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F)); // 10: Delete / Clear
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // 11: Spacer hút khoảng trống thừa

            lblDetailTitle.Dock = DockStyle.Fill;
            lblDetailTitle.Font = UiTheme.FontSection;
            lblDetailTitle.ForeColor = UiTheme.TextPrimary;
            lblDetailTitle.TextAlign = ContentAlignment.MiddleLeft;
            tlpDetail.Controls.Add(lblDetailTitle, 0, 0);
            tlpDetail.SetColumnSpan(lblDetailTitle, 2);

            StyleFieldLabel(lblId);
            StyleFieldLabel(lblBarcode);
            tlpDetail.Controls.Add(lblId, 0, 1);
            tlpDetail.Controls.Add(lblBarcode, 1, 1);

            txtId.Dock = DockStyle.Fill;
            txtId.ReadOnly = true;
            txtId.Margin = new Padding(0, 2, 6, 4);
            tlpDetail.Controls.Add(txtId, 0, 2);

            txtBarcode.Dock = DockStyle.Fill;
            txtBarcode.Margin = new Padding(6, 2, 0, 4);
            tlpDetail.Controls.Add(txtBarcode, 1, 2);

            StyleFieldLabel(lblProductName);
            tlpDetail.Controls.Add(lblProductName, 0, 3);
            tlpDetail.SetColumnSpan(lblProductName, 2);

            txtProductName.Dock = DockStyle.Fill;
            txtProductName.Margin = new Padding(0, 2, 0, 4);
            tlpDetail.Controls.Add(txtProductName, 0, 4);
            tlpDetail.SetColumnSpan(txtProductName, 2);

            StyleFieldLabel(lblPrice);
            StyleFieldLabel(lblStock);
            tlpDetail.Controls.Add(lblPrice, 0, 5);
            tlpDetail.Controls.Add(lblStock, 1, 5);

            nudPrice.Dock = DockStyle.Top;
            nudPrice.Font = UiTheme.FontInput;
            nudPrice.Maximum = 1000000000;
            nudPrice.Increment = 1000;
            nudPrice.ThousandsSeparator = true;
            nudPrice.TextAlign = HorizontalAlignment.Right;
            nudPrice.Margin = new Padding(0, 4, 6, 4);
            tlpDetail.Controls.Add(nudPrice, 0, 6);

            nudStock.Dock = DockStyle.Top;
            nudStock.Font = UiTheme.FontInput;
            nudStock.Maximum = 1000000;
            nudStock.ThousandsSeparator = true;
            nudStock.TextAlign = HorizontalAlignment.Right;
            nudStock.Margin = new Padding(6, 4, 0, 4);
            tlpDetail.Controls.Add(nudStock, 1, 6);

            StyleFieldLabel(lblCategory);
            tlpDetail.Controls.Add(lblCategory, 0, 7);
            tlpDetail.SetColumnSpan(lblCategory, 2);

            cboCategory.Dock = DockStyle.Top;
            cboCategory.DropDownStyle = ComboBoxStyle.DropDownList;
            cboCategory.DisplayMember = "CategoryName";
            cboCategory.ValueMember = "CategoryId";
            cboCategory.Font = UiTheme.FontInput;
            cboCategory.Margin = new Padding(0, 4, 0, 8);
            tlpDetail.Controls.Add(cboCategory, 0, 8);
            tlpDetail.SetColumnSpan(cboCategory, 2);

            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Margin = new Padding(0, 6, 6, 4);
            btnAdd.Click += btnAdd_Click;
            tlpDetail.Controls.Add(btnAdd, 0, 9);

            btnUpdate.Dock = DockStyle.Fill;
            btnUpdate.Margin = new Padding(6, 6, 0, 4);
            btnUpdate.Click += btnUpdate_Click;
            tlpDetail.Controls.Add(btnUpdate, 1, 9);

            btnDelete.Dock = DockStyle.Fill;
            btnDelete.Margin = new Padding(0, 4, 6, 4);
            btnDelete.Click += btnDelete_Click;
            tlpDetail.Controls.Add(btnDelete, 0, 10);

            btnClear.Dock = DockStyle.Fill;
            btnClear.Margin = new Padding(6, 4, 0, 4);
            btnClear.Click += btnClear_Click;
            tlpDetail.Controls.Add(btnClear, 1, 10);

            pnlDetailCard.Controls.Add(tlpDetail);

            // FormProductManagement
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = UiTheme.WorkspaceBg;
            ClientSize = new Size(1180, 650);
            Controls.Add(tlpRoot);
            Font = UiTheme.FontBody;
            Name = "FormProductManagement";
            Text = "Quản lý sản phẩm";
            Load += FormProductManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvProducts).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudPrice).EndInit();
            ((System.ComponentModel.ISupportInitialize)nudStock).EndInit();
            pnlDetailCard.ResumeLayout(false);
            pnlGridCard.ResumeLayout(false);
            tlpBody.ResumeLayout(false);
            pnlToolbar.ResumeLayout(false);
            tlpRoot.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void StyleFieldLabel(Label lbl)
        {
            lbl.Dock = DockStyle.Fill;
            lbl.Font = UiTheme.FontLabel;
            lbl.ForeColor = UiTheme.TextSecondary;
            lbl.TextAlign = ContentAlignment.BottomLeft;
        }

        private TableLayoutPanel tlpRoot = null!;
        private RoundedPanel pnlToolbar = null!;
        private TableLayoutPanel tlpBody = null!;
        private RoundedPanel pnlGridCard = null!;
        private RoundedPanel pnlDetailCard = null!;

        private Label lblTitle = null!;
        private RoundedTextBox txtSearchBarcode = null!;
        private ComboBox cboFilterCategory = null!;
        private RoundedButton btnSearch = null!;
        private RoundedButton btnLoad = null!;

        private DataGridView dgvProducts = null!;

        private Label lblDetailTitle = null!;
        private Label lblId = null!;
        private RoundedTextBox txtId = null!;
        private Label lblBarcode = null!;
        private RoundedTextBox txtBarcode = null!;
        private Label lblProductName = null!;
        private RoundedTextBox txtProductName = null!;
        private Label lblPrice = null!;
        private NumericUpDown nudPrice = null!;
        private Label lblStock = null!;
        private NumericUpDown nudStock = null!;
        private Label lblCategory = null!;
        private ComboBox cboCategory = null!;

        private RoundedButton btnAdd = null!;
        private RoundedButton btnUpdate = null!;
        private RoundedButton btnDelete = null!;
        private RoundedButton btnClear = null!;
    }
}
