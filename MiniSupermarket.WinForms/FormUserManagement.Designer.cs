namespace MiniSupermarket.WinForms
{
    partial class FormUserManagement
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
            menuBar = new OfficeMenuBar(OfficeTab.Users, showNavTabs: true);
            tlpHeader = new TableLayoutPanel();
            lblTitle = new Label();
            pnlRoleWrap = new FlowLayoutPanel();
            lblRoleBadge = new Label();
            pnlInputCard = new Panel();
            tlpInputWrap = new TableLayoutPanel();
            tlpFields = new TableLayoutPanel();
            lblUserId = new Label();
            txtUserId = new TextBox();
            lblUsername = new Label();
            txtUsername = new TextBox();
            lblRole = new Label();
            cboRole = new ComboBox();
            lblFullName = new Label();
            txtFullName = new TextBox();
            chkIsActive = new CheckBox();
            lblPassword = new Label();
            txtPassword = new TextBox();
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
            dgvUsers = new DataGridView();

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
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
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
            lblTitle.Text = "Users";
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
            tlpFields.ColumnCount = 6;
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 26F));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpFields.Dock = DockStyle.Fill;
            tlpFields.Margin = new Padding(0);
            tlpFields.Name = "tlpFields";
            tlpFields.RowCount = 3;
            tlpFields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpFields.RowStyles.Add(new RowStyle(SizeType.AutoSize));

            // Hàng 1
            lblUserId.AutoSize = true;
            lblUserId.Dock = DockStyle.Fill;
            lblUserId.Font = UiTheme.FontLabel;
            lblUserId.ForeColor = UiTheme.TextSecondary;
            lblUserId.Margin = new Padding(0, 6, 12, 6);
            lblUserId.Name = "lblUserId";
            lblUserId.Text = "ID";
            lblUserId.TextAlign = ContentAlignment.MiddleLeft;
            lblUserId.UseMnemonic = false;

            txtUserId.BackColor = UiTheme.DisabledBg;
            txtUserId.BorderStyle = BorderStyle.FixedSingle;
            txtUserId.Dock = DockStyle.Fill;
            txtUserId.Font = UiTheme.FontInput;
            txtUserId.Margin = new Padding(0, 4, 18, 8);
            txtUserId.Name = "txtUserId";
            txtUserId.ReadOnly = true;
            txtUserId.TabIndex = 1;

            lblUsername.AutoSize = true;
            lblUsername.Dock = DockStyle.Fill;
            lblUsername.Font = UiTheme.FontLabel;
            lblUsername.ForeColor = UiTheme.TextSecondary;
            lblUsername.Margin = new Padding(0, 6, 12, 6);
            lblUsername.Name = "lblUsername";
            lblUsername.Text = "Username";
            lblUsername.TextAlign = ContentAlignment.MiddleLeft;
            lblUsername.UseMnemonic = false;

            txtUsername.BorderStyle = BorderStyle.FixedSingle;
            txtUsername.Dock = DockStyle.Fill;
            txtUsername.Font = UiTheme.FontInput;
            txtUsername.Margin = new Padding(0, 4, 18, 8);
            txtUsername.Name = "txtUsername";
            txtUsername.TabIndex = 2;

            lblRole.AutoSize = true;
            lblRole.Dock = DockStyle.Fill;
            lblRole.Font = UiTheme.FontLabel;
            lblRole.ForeColor = UiTheme.TextSecondary;
            lblRole.Margin = new Padding(0, 6, 12, 6);
            lblRole.Name = "lblRole";
            lblRole.Text = "Role";
            lblRole.TextAlign = ContentAlignment.MiddleLeft;
            lblRole.UseMnemonic = false;

            cboRole.DisplayMember = "Text";
            cboRole.Dock = DockStyle.Fill;
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Font = UiTheme.FontInput;
            cboRole.Margin = new Padding(0, 4, 0, 8);
            cboRole.Name = "cboRole";
            cboRole.TabIndex = 3;
            cboRole.ValueMember = "Value";

            // Hàng 2
            lblFullName.AutoSize = true;
            lblFullName.Dock = DockStyle.Fill;
            lblFullName.Font = UiTheme.FontLabel;
            lblFullName.ForeColor = UiTheme.TextSecondary;
            lblFullName.Margin = new Padding(0, 6, 12, 6);
            lblFullName.Name = "lblFullName";
            lblFullName.Text = "Full Name";
            lblFullName.TextAlign = ContentAlignment.MiddleLeft;
            lblFullName.UseMnemonic = false;

            txtFullName.BorderStyle = BorderStyle.FixedSingle;
            txtFullName.Dock = DockStyle.Fill;
            txtFullName.Font = UiTheme.FontInput;
            txtFullName.Margin = new Padding(0, 4, 18, 8);
            txtFullName.Name = "txtFullName";
            txtFullName.TabIndex = 4;

            chkIsActive.AutoSize = true;
            chkIsActive.Checked = true;
            chkIsActive.CheckState = CheckState.Checked;
            chkIsActive.Dock = DockStyle.Fill;
            chkIsActive.Font = UiTheme.FontLabel;
            chkIsActive.ForeColor = UiTheme.DeepPurple;
            chkIsActive.Margin = new Padding(0, 4, 0, 8);
            chkIsActive.Name = "chkIsActive";
            chkIsActive.TabIndex = 5;
            chkIsActive.Text = "Active";
            chkIsActive.UseMnemonic = false;
            chkIsActive.UseVisualStyleBackColor = true;

            // Hàng 3
            lblPassword.AutoSize = true;
            lblPassword.Dock = DockStyle.Fill;
            lblPassword.Font = UiTheme.FontLabel;
            lblPassword.ForeColor = UiTheme.TextSecondary;
            lblPassword.Margin = new Padding(0, 6, 12, 6);
            lblPassword.Name = "lblPassword";
            lblPassword.Text = "Password";
            lblPassword.TextAlign = ContentAlignment.MiddleLeft;
            lblPassword.UseMnemonic = false;

            txtPassword.BorderStyle = BorderStyle.FixedSingle;
            txtPassword.Dock = DockStyle.Fill;
            txtPassword.Font = UiTheme.FontInput;
            txtPassword.Margin = new Padding(0, 4, 0, 4);
            txtPassword.Name = "txtPassword";
            txtPassword.PlaceholderText = "Password";
            txtPassword.TabIndex = 6;
            txtPassword.UseSystemPasswordChar = true;

            tlpFields.Controls.Add(lblUserId, 0, 0);
            tlpFields.Controls.Add(txtUserId, 1, 0);
            tlpFields.Controls.Add(lblUsername, 2, 0);
            tlpFields.Controls.Add(txtUsername, 3, 0);
            tlpFields.Controls.Add(lblRole, 4, 0);
            tlpFields.Controls.Add(cboRole, 5, 0);

            tlpFields.Controls.Add(lblFullName, 0, 1);
            tlpFields.Controls.Add(txtFullName, 1, 1);
            tlpFields.SetColumnSpan(txtFullName, 3);
            tlpFields.Controls.Add(chkIsActive, 4, 1);
            tlpFields.SetColumnSpan(chkIsActive, 2);

            tlpFields.Controls.Add(lblPassword, 0, 2);
            tlpFields.Controls.Add(txtPassword, 1, 2);
            tlpFields.SetColumnSpan(txtPassword, 5);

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
            btnAdd.TabIndex = 7;
            btnAdd.Text = "Add";
            btnAdd.Click += btnAdd_Click;

            UiTheme.StyleSecondaryButton(btnUpdate);
            btnUpdate.Margin = new Padding(0, 0, 10, 0);
            btnUpdate.Name = "btnUpdate";
            btnUpdate.Size = new Size(110, 36);
            btnUpdate.TabIndex = 8;
            btnUpdate.Text = "Update";
            btnUpdate.Click += btnUpdate_Click;

            UiTheme.StyleDangerButton(btnDelete);
            btnDelete.Margin = new Padding(0, 0, 10, 0);
            btnDelete.Name = "btnDelete";
            btnDelete.Size = new Size(106, 36);
            btnDelete.TabIndex = 9;
            btnDelete.Text = "Delete";
            btnDelete.Click += btnDelete_Click;

            UiTheme.StyleNeutralButton(btnLoad);
            btnLoad.Margin = new Padding(0);
            btnLoad.Name = "btnLoad";
            btnLoad.Size = new Size(106, 36);
            btnLoad.TabIndex = 10;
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
            txtKeyword.TabIndex = 11;
            txtKeyword.KeyDown += txtKeyword_KeyDown;

            UiTheme.StyleSecondaryButton(btnSearch);
            btnSearch.Dock = DockStyle.Fill;
            btnSearch.Margin = new Padding(0, 1, 0, 1);
            btnSearch.Name = "btnSearch";
            btnSearch.TabIndex = 12;
            btnSearch.Text = "Search";
            btnSearch.Click += btnSearch_Click;

            pnlSearchBar.Controls.Add(lblKeyword, 0, 0);
            pnlSearchBar.Controls.Add(txtKeyword, 1, 0);
            pnlSearchBar.Controls.Add(btnSearch, 2, 0);

            // pnlGridCard
            UiTheme.StyleCard(pnlGridCard, 12);
            pnlGridCard.Controls.Add(dgvUsers);
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Margin = new Padding(20, 0, 20, 18);
            pnlGridCard.Name = "pnlGridCard";

            UiTheme.StyleGrid(dgvUsers);
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.Name = "dgvUsers";
            dgvUsers.TabIndex = 13;
            dgvUsers.CellClick += dgvUsers_CellClick;

            tlpRoot.Controls.Add(menuBar, 0, 0);
            tlpRoot.Controls.Add(tlpHeader, 0, 1);
            tlpRoot.Controls.Add(pnlInputCard, 0, 2);
            tlpRoot.Controls.Add(pnlSearchCard, 0, 3);
            tlpRoot.Controls.Add(pnlGridCard, 0, 4);

            // FormUserManagement
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = UiTheme.FormBackground;
            ClientSize = new Size(1080, 680);
            Controls.Add(tlpRoot);
            Font = UiTheme.FontBody;
            MinimumSize = new Size(940, 600);
            Name = "FormUserManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Users - Mini Supermarket";
            Load += FormUserManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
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
        private Label lblUserId = null!;
        private TextBox txtUserId = null!;
        private Label lblUsername = null!;
        private TextBox txtUsername = null!;
        private Label lblRole = null!;
        private ComboBox cboRole = null!;
        private Label lblFullName = null!;
        private TextBox txtFullName = null!;
        private CheckBox chkIsActive = null!;
        private Label lblPassword = null!;
        private TextBox txtPassword = null!;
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
        private DataGridView dgvUsers = null!;
    }
}
