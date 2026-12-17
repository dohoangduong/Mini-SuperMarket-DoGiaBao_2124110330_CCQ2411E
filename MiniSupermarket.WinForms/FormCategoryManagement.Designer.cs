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
            menuBar = new OfficeMenuBar(OfficeTab.Categories, showNavTabs: true);
            tlpHeader = new TableLayoutPanel();
            lblTitle = new Label();
            pnlRoleWrap = new FlowLayoutPanel();
            lblRoleBadge = new Label();
            pnlInputCard = new Panel();
            tlpInputWrap = new TableLayoutPanel();
            tlpFields = new TableLayoutPanel();
            lblId = new Label();
            txtId = new TextBox();
            lblCategoryName = new Label();
            txtCategoryName = new TextBox();
            lblDescription = new Label();
            txtDescription = new TextBox();
            pnlActions = new FlowLayoutPanel();
            btnAdd = new Button();
            btnUpdate = new Button();
            btnDelete = new Button();
            btnLoad = new Button();
            pnlSearchCard = new Panel();
            pnlSearchBar = new TableLayoutPanel();
            lblKeyword = new Label();
            txtKeyword = new TextBox();
            btnSearch = new Button();
            pnlGridCard = new Panel();
            dgvCategories = new DataGridView();

            tlpRoot.SuspendLayout();
            tlpHeader.SuspendLayout();
            pnlRoleWrap.SuspendLayout();
            pnlInputCard.SuspendLayout();
            tlpInputWrap.SuspendLayout();
            tlpFields.SuspendLayout();
            pnlActions.SuspendLayout();
            pnlSearchCard.SuspendLayout();
            pnlSearchBar.SuspendLayout();
            pnlGridCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCategories).BeginInit();
            SuspendLayout();

            // tlpRoot: Menu Office 36px -> Header 50px -> Card nhập liệu -> Thanh tìm kiếm 52px -> Bảng 100%
            tlpRoot.BackColor = UiTheme.FormBackground;
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 5;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // tlpHeader
            tlpHeader.BackColor = UiTheme.BrandPurple;
            tlpHeader.ColumnCount = 3;
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpHeader.Dock = DockStyle.Fill;
            tlpHeader.Margin = new Padding(0);
            tlpHeader.Name = "tlpHeader";
            tlpHeader.Padding = new Padding(20, 0, 20, 0);
            tlpHeader.RowCount = 1;
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = UiTheme.FontHeader;
            lblTitle.ForeColor = Color.White;
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Categories";
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            lblTitle.UseMnemonic = false;

            pnlRoleWrap.AutoSize = true;
            pnlRoleWrap.BackColor = Color.Transparent;
            pnlRoleWrap.Controls.Add(lblRoleBadge);
            pnlRoleWrap.Dock = DockStyle.Fill;
            pnlRoleWrap.FlowDirection = FlowDirection.LeftToRight;
            pnlRoleWrap.Padding = new Padding(0, 10, 0, 0);
            pnlRoleWrap.WrapContents = false;

            UiTheme.StyleRoleBadge(lblRoleBadge);
            lblRoleBadge.Name = "lblRoleBadge";
            lblRoleBadge.Text = "Role: -";

            tlpHeader.Controls.Add(lblTitle, 0, 0);
            tlpHeader.Controls.Add(pnlRoleWrap, 2, 0);

            // pnlInputCard
            UiTheme.StyleCard(pnlInputCard, 16);
            pnlInputCard.AutoSize = true;
            pnlInputCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlInputCard.Controls.Add(tlpInputWrap);
            pnlInputCard.Dock = DockStyle.Fill;
            pnlInputCard.Margin = new Padding(20, 14, 20, 10);
            pnlInputCard.Name = "pnlInputCard";

            tlpInputWrap.AutoSize = true;
            tlpInputWrap.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpInputWrap.ColumnCount = 1;
            tlpInputWrap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpInputWrap.Dock = DockStyle.Fill;
            tlpInputWrap.Margin = new Padding(0);
            tlpInputWrap.Name = "tlpInputWrap";
            tlpInputWrap.RowCount = 2;
            tlpInputWrap.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpInputWrap.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // tlpFields
            tlpFields.AutoSize = true;
            tlpFields.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            tlpFields.ColumnCount = 4;
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 72F));
            tlpFields.Dock = DockStyle.Fill;
            tlpFields.Margin = new Padding(0);
            tlpFields.Name = "tlpFields";
            tlpFields.RowCount = 2;
            tlpFields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            lblId.AutoSize = true;
            lblId.Dock = DockStyle.Fill;
            lblId.Font = UiTheme.FontLabel;
            lblId.ForeColor = UiTheme.TextSecondary;
            lblId.Margin = new Padding(0, 6, 12, 6);
            lblId.Name = "lblId";
            lblId.Text = "ID";
            lblId.TextAlign = ContentAlignment.MiddleLeft;
            lblId.UseMnemonic = false;

            txtId.BackColor = UiTheme.DisabledBg;
            txtId.BorderStyle = BorderStyle.FixedSingle;
            txtId.Dock = DockStyle.Fill;
            txtId.Font = UiTheme.FontInput;
            txtId.Margin = new Padding(0, 4, 20, 8);
            txtId.Name = "txtId";
            txtId.ReadOnly = true;
            txtId.TabIndex = 1;

            lblCategoryName.AutoSize = true;
            lblCategoryName.Dock = DockStyle.Fill;
            lblCategoryName.Font = UiTheme.FontLabel;
            lblCategoryName.ForeColor = UiTheme.TextSecondary;
            lblCategoryName.Margin = new Padding(0, 6, 12, 6);
            lblCategoryName.Name = "lblCategoryName";
            lblCategoryName.Text = "Name";
            lblCategoryName.TextAlign = ContentAlignment.MiddleLeft;
            lblCategoryName.UseMnemonic = false;

            txtCategoryName.BorderStyle = BorderStyle.FixedSingle;
            txtCategoryName.Dock = DockStyle.Fill;
            txtCategoryName.Font = UiTheme.FontInput;
            txtCategoryName.Margin = new Padding(0, 4, 0, 8);
            txtCategoryName.Name = "txtCategoryName";
            txtCategoryName.TabIndex = 2;

            lblDescription.AutoSize = true;
            lblDescription.Dock = DockStyle.Fill;
            lblDescription.Font = UiTheme.FontLabel;
            lblDescription.ForeColor = UiTheme.TextSecondary;
            lblDescription.Margin = new Padding(0, 6, 12, 6);
            lblDescription.Name = "lblDescription";
            lblDescription.Text = "Description";
            lblDescription.TextAlign = ContentAlignment.MiddleLeft;
            lblDescription.UseMnemonic = false;

            txtDescription.BorderStyle = BorderStyle.FixedSingle;
            txtDescription.Dock = DockStyle.Fill;
            txtDescription.Font = UiTheme.FontInput;
            txtDescription.Margin = new Padding(0, 4, 0, 4);
            txtDescription.Name = "txtDescription";
            txtDescription.TabIndex = 3;

            tlpFields.Controls.Add(lblId, 0, 0);
            tlpFields.Controls.Add(txtId, 1, 0);
            tlpFields.Controls.Add(lblCategoryName, 2, 0);
            tlpFields.Controls.Add(txtCategoryName, 3, 0);
            tlpFields.Controls.Add(lblDescription, 0, 1);
            tlpFields.Controls.Add(txtDescription, 1, 1);
            tlpFields.SetColumnSpan(txtDescription, 3);

            // pnlActions
            pnlActions.AutoSize = true;
            pnlActions.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlActions.Dock = DockStyle.Fill;
            pnlActions.Margin = new Padding(0, 10, 0, 0);
            pnlActions.Name = "pnlActions";
            pnlActions.WrapContents = false;
            pnlActions.Controls.Add(btnAdd);
            pnlActions.Controls.Add(btnUpdate);
            pnlActions.Controls.Add(btnDelete);
            pnlActions.Controls.Add(btnLoad);

            UiTheme.StylePrimaryButton(btnAdd);
            btnAdd.Margin = new Padding(0, 0, 10, 0);
            btnAdd.Name = "btnAdd";
            btnAdd.Size = new Size(110, 36);
            btnAdd.TabIndex = 4;
            btnAdd.Text = "Add";
            btnAdd.Click += btnAdd_Click;

            UiTheme.StyleSecondaryButton(btnUpdate);
            btnUpdate.Margin = new Padding(0, 0, 10, 0);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(110, 36);
            btnUpdate.TabIndex = 5;
            btnUpdate.Text = "Update";
            btnUpdate.Click += btnUpdate_Click;

            UiTheme.StyleDangerButton(btnDelete);
            btnDelete.Margin = new Padding(0, 0, 10, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(106, 36);
            btnDelete.TabIndex = 6;
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;

            UiTheme.StyleNeutralButton(btnLoad);
            btnLoad.Margin = new Padding(0);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(106, 36);
            btnLoad.TabIndex = 7;
            btnLoad.Text = "Reset";
            btnLoad.Click += btnLoad_Click;

            tlpInputWrap.Controls.Add(tlpFields, 0, 0);
            tlpInputWrap.Controls.Add(pnlActions, 0, 1);

            // pnlSearchCard
            UiTheme.StyleCard(pnlSearchCard, 8);
            pnlSearchCard.Controls.Add(pnlSearchBar);
            pnlSearchCard.Dock = DockStyle.Fill;
            pnlSearchCard.Margin = new Padding(20, 0, 20, 10);
            pnlSearchCard.Name = "pnlSearchCard";

            pnlSearchBar.ColumnCount = 3;
            pnlSearchBar.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            pnlSearchBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            pnlSearchBar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 110F));
            pnlSearchBar.Dock = DockStyle.Fill;
            pnlSearchBar.Margin = new Padding(0);
            pnlSearchBar.Name = "pnlSearchBar";
            pnlSearchBar.Padding = new Padding(8, 0, 4, 0);
            pnlSearchBar.RowCount = 1;
            pnlSearchBar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblKeyword.AutoSize = true;
            lblKeyword.Dock = DockStyle.Fill;
            lblKeyword.Font = UiTheme.FontLabel;
            lblKeyword.ForeColor = UiTheme.TextSecondary;
            lblKeyword.Margin = new Padding(0, 0, 12, 0);
            lblKeyword.Name = "lblKeyword";
            lblKeyword.Text = "Search";
            lblKeyword.TextAlign = ContentAlignment.MiddleLeft;
            lblKeyword.UseMnemonic = false;

            txtKeyword.BorderStyle = BorderStyle.FixedSingle;
            txtKeyword.Dock = DockStyle.Fill;
            txtKeyword.Font = UiTheme.FontInput;
            txtKeyword.Margin = new Padding(0, 5, 10, 5);
            txtKeyword.Name = "txtKeyword";
            txtKeyword.PlaceholderText = "Search...";
            txtKeyword.TabIndex = 8;
            txtKeyword.KeyDown += txtKeyword_KeyDown;

            UiTheme.StyleSecondaryButton(btnSearch);
            btnSearch.Dock = DockStyle.Fill;
            btnSearch.Margin = new Padding(0, 1, 0, 1);
            btnSearch.Name = "btnSearch";
            btnSearch.TabIndex = 9;
            btnSearch.Text = "Search";
            btnSearch.Click += btnSearch_Click;

            pnlSearchBar.Controls.Add(lblKeyword, 0, 0);
            pnlSearchBar.Controls.Add(txtKeyword, 1, 0);
            pnlSearchBar.Controls.Add(btnSearch, 2, 0);

            // pnlGridCard
            UiTheme.StyleCard(pnlGridCard, 12);
            pnlGridCard.Controls.Add(dgvCategories);
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Margin = new Padding(20, 0, 20, 18);
            pnlGridCard.Name = "pnlGridCard";

            UiTheme.StyleGrid(dgvCategories);
            dgvCategories.Dock = DockStyle.Fill;
            dgvCategories.Name = "dgvCategories";
            dgvCategories.TabIndex = 10;
            dgvCategories.CellClick += dgvCategories_CellClick;

            tlpRoot.Controls.Add(menuBar, 0, 0);
            tlpRoot.Controls.Add(tlpHeader, 0, 1);
            tlpRoot.Controls.Add(pnlInputCard, 0, 2);
            tlpRoot.Controls.Add(pnlSearchCard, 0, 3);
            tlpRoot.Controls.Add(pnlGridCard, 0, 4);

            // FormCategoryManagement
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = UiTheme.FormBackground;
            ClientSize = new Size(1080, 680);
            Controls.Add(tlpRoot);
            Font = UiTheme.FontBody;
            MinimumSize = new Size(940, 600);
            Name = "FormCategoryManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Categories - Mini Supermarket";
            Load += FormCategoryManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvCategories).EndInit();
            pnlGridCard.ResumeLayout(false);
            pnlSearchBar.ResumeLayout(false);
            pnlSearchBar.PerformLayout();
            pnlSearchCard.ResumeLayout(false);
            pnlActions.ResumeLayout(false);
            tlpFields.ResumeLayout(false);
            tlpFields.PerformLayout();
            tlpInputWrap.ResumeLayout(false);
            tlpInputWrap.PerformLayout();
            pnlInputCard.ResumeLayout(false);
            pnlInputCard.PerformLayout();
            pnlRoleWrap.ResumeLayout(false);
            pnlRoleWrap.PerformLayout();
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            tlpRoot.ResumeLayout(false);
            tlpRoot.PerformLayout();
            ResumeLayout(false);
        }

        private TableLayoutPanel tlpRoot = null!;
        private OfficeMenuBar menuBar = null!;
        private TableLayoutPanel tlpHeader = null!;
        private Label lblTitle = null!;
        private FlowLayoutPanel pnlRoleWrap = null!;
        private Label lblRoleBadge = null!;
        private Panel pnlInputCard = null!;
        private TableLayoutPanel tlpInputWrap = null!;
        private TableLayoutPanel tlpFields = null!;
        private Label lblId = null!;
        private TextBox txtId = null!;
        private Label lblCategoryName = null!;
        private TextBox txtCategoryName = null!;
        private Label lblDescription = null!;
        private TextBox txtDescription = null!;
        private FlowLayoutPanel pnlActions = null!;
        private Button btnAdd = null!;
        private Button btnUpdate = null!;
        private Button btnDelete = null!;
        private Button btnLoad = null!;
        private Panel pnlSearchCard = null!;
        private TableLayoutPanel pnlSearchBar = null!;
        private Label lblKeyword = null!;
        private TextBox txtKeyword = null!;
        private Button btnSearch = null!;
        private Panel pnlGridCard = null!;
        private DataGridView dgvCategories = null!;
    }
}
