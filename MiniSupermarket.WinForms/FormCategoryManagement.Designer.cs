namespace MiniSupermarket.WinForms
{
    partial class FormCategoryManagement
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
            txtKeyword = new RoundedTextBox();
            btnSearch = UiTheme.CreatePrimaryButton("Tìm kiếm");
            btnLoad = UiTheme.CreateSecondaryButton("Làm mới");

            dgvCategories = new DataGridView();

            lblDetailTitle = new Label();
            lblId = new Label();
            txtId = new RoundedTextBox();
            lblCategoryName = new Label();
            txtCategoryName = new RoundedTextBox();
            lblDescription = new Label();
            txtDescription = new RoundedTextBox();

            btnAdd = UiTheme.CreatePrimaryButton("Thêm mới");
            btnUpdate = UiTheme.CreateInfoButton("Cập nhật");
            btnDelete = UiTheme.CreateDangerButton("Xóa");
            btnClear = UiTheme.CreateSecondaryButton("Nhập mới");

            tlpRoot.SuspendLayout();
            pnlToolbar.SuspendLayout();
            tlpBody.SuspendLayout();
            pnlGridCard.SuspendLayout();
            pnlDetailCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();

            // Root
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.RowCount = 2;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 70F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.BackColor = UiTheme.WorkspaceBg;
            tlpRoot.Controls.Add(pnlToolbar, 0, 0);
            tlpRoot.Controls.Add(tlpBody, 0, 1);

            // Toolbar
            pnlToolbar.Dock = DockStyle.Fill;
            pnlToolbar.Margin = new Padding(0, 0, 0, 12);
            pnlToolbar.Padding = new Padding(16, 10, 16, 10);

            var tlpBar = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 4,
                RowCount = 1,
                BackColor = UiTheme.CardBg
            };
            tlpBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
            tlpBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            tlpBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            tlpBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));

            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = UiTheme.FontTitle;
            lblTitle.ForeColor = UiTheme.TextPrimary;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            tlpBar.Controls.Add(lblTitle, 0, 0);

            txtKeyword.Dock = DockStyle.Fill;
            txtKeyword.Margin = new Padding(8, 2, 8, 2);
            txtKeyword.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) { e.SuppressKeyPress = true; btnSearch.PerformClick(); } };
            tlpBar.Controls.Add(txtKeyword, 1, 0);

            btnSearch.Dock = DockStyle.Fill;
            btnSearch.Margin = new Padding(0, 2, 8, 2);
            btnSearch.Click += btnSearch_Click;
            tlpBar.Controls.Add(btnSearch, 2, 0);

            btnLoad.Dock = DockStyle.Fill;
            btnLoad.Margin = new Padding(0, 2, 0, 2);
            btnLoad.Click += btnLoad_Click;
            tlpBar.Controls.Add(btnLoad, 3, 0);

            pnlToolbar.Controls.Add(tlpBar);

            // Body: 65% Grid / 35% Detail
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpBody.RowCount = 1;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBody.BackColor = UiTheme.WorkspaceBg;
            tlpBody.Controls.Add(pnlGridCard, 0, 0);
            tlpBody.Controls.Add(pnlDetailCard, 1, 0);

            // Grid Card
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Margin = new Padding(0, 0, 12, 0);
            pnlGridCard.Padding = new Padding(12);

            UiTheme.StyleDataGridView(dgvCategories);
            dgvCategories.AutoGenerateColumns = false;
            dgvCategories.ReadOnly = true;
            dgvCategories.Dock = DockStyle.Fill;
            dgvCategories.CellClick += dgvCategories_CellClick;
            pnlGridCard.Controls.Add(dgvCategories);

            // Detail Card
            pnlDetailCard.Dock = DockStyle.Fill;
            pnlDetailCard.Margin = new Padding(0);
            pnlDetailCard.Padding = new Padding(18, 16, 18, 16);

            var tlpDetail = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 10,
                BackColor = UiTheme.CardBg
            };
            tlpDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F)); // 0: Header
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F)); // 1: lblId
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 2: txtId
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F)); // 3: lblCategoryName
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 4: txtCategoryName
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F)); // 5: lblDescription
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F)); // 6: txtDescription
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F)); // 7: Add / Update
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F)); // 8: Delete / Clear
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // 9: Spacer hút khoảng trống thừa

            lblDetailTitle.Dock = DockStyle.Fill;
            lblDetailTitle.Font = UiTheme.FontSection;
            lblDetailTitle.ForeColor = UiTheme.TextPrimary;
            lblDetailTitle.TextAlign = ContentAlignment.MiddleLeft;
            tlpDetail.Controls.Add(lblDetailTitle, 0, 0);
            tlpDetail.SetColumnSpan(lblDetailTitle, 2);

            StyleFieldLabel(lblId);
            tlpDetail.Controls.Add(lblId, 0, 1);
            tlpDetail.SetColumnSpan(lblId, 2);

            txtId.Dock = DockStyle.Fill;
            txtId.ReadOnly = true;
            txtId.Margin = new Padding(0, 2, 0, 4);
            tlpDetail.Controls.Add(txtId, 0, 2);
            tlpDetail.SetColumnSpan(txtId, 2);

            StyleFieldLabel(lblCategoryName);
            tlpDetail.Controls.Add(lblCategoryName, 0, 3);
            tlpDetail.SetColumnSpan(lblCategoryName, 2);

            txtCategoryName.Dock = DockStyle.Fill;
            txtCategoryName.Margin = new Padding(0, 2, 0, 4);
            tlpDetail.Controls.Add(txtCategoryName, 0, 4);
            tlpDetail.SetColumnSpan(txtCategoryName, 2);

            StyleFieldLabel(lblDescription);
            tlpDetail.Controls.Add(lblDescription, 0, 5);
            tlpDetail.SetColumnSpan(lblDescription, 2);

            txtDescription.Dock = DockStyle.Fill;
            txtDescription.Margin = new Padding(0, 2, 0, 8);
            tlpDetail.Controls.Add(txtDescription, 0, 6);
            tlpDetail.SetColumnSpan(txtDescription, 2);

            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Margin = new Padding(0, 8, 6, 4);
            btnAdd.Click += btnAdd_Click;
            tlpDetail.Controls.Add(btnAdd, 0, 7);

            btnUpdate.Dock = DockStyle.Fill;
            btnUpdate.Margin = new Padding(6, 8, 0, 4);
            btnUpdate.Click += btnUpdate_Click;
            tlpDetail.Controls.Add(btnUpdate, 1, 7);

            btnDelete.Dock = DockStyle.Fill;
            btnDelete.Margin = new Padding(0, 4, 6, 4);
            btnDelete.Click += btnDelete_Click;
            tlpDetail.Controls.Add(btnDelete, 0, 8);

            btnClear.Dock = DockStyle.Fill;
            btnClear.Margin = new Padding(6, 4, 0, 4);
            btnClear.Click += (_, _) => ClearInputs();
            tlpDetail.Controls.Add(btnClear, 1, 8);

            pnlDetailCard.Controls.Add(tlpDetail);

            // FormCategoryManagement
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = UiTheme.WorkspaceBg;
            ClientSize = new Size(1100, 620);
            Controls.Add(tlpRoot);
            Font = UiTheme.FontBody;
            Name = "FormCategoryManagement";
            Text = "Quản lý nhóm hàng";
            Load += FormCategoryManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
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
        private RoundedTextBox txtKeyword = null!;
        private RoundedButton btnSearch = null!;
        private RoundedButton btnLoad = null!;

        private DataGridView dgvCategories = null!;

        private Label lblDetailTitle = null!;
        private Label lblId = null!;
        private RoundedTextBox txtId = null!;
        private Label lblCategoryName = null!;
        private RoundedTextBox txtCategoryName = null!;
        private Label lblDescription = null!;
        private RoundedTextBox txtDescription = null!;

        private RoundedButton btnAdd = null!;
        private RoundedButton btnUpdate = null!;
        private RoundedButton btnDelete = null!;
        private RoundedButton btnClear = null!;
    }
}
