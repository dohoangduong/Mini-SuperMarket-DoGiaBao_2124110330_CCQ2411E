namespace MiniSupermarket.WinForms
{
    partial class FormCustomerManagement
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
            menuBar = new OfficeMenuBar(OfficeTab.Customers, showNavTabs: true);
            tlpHeader = new TableLayoutPanel();
            lblTitle = new Label();
            pnlRoleWrap = new FlowLayoutPanel();
            lblRoleBadge = new Label();
            pnlInputCard = new Panel();
            tlpInputWrap = new TableLayoutPanel();
            tlpFields = new TableLayoutPanel();
            lblCustomerId = new Label();
            txtCustomerId = new TextBox();
            lblCustomerName = new Label();
            txtCustomerName = new TextBox();
            lblPhoneNumber = new Label();
            txtPhoneNumber = new TextBox();
            lblRewardPoints = new Label();
            txtRewardPoints = new TextBox();
            lblMembershipRank = new Label();
            cboMembershipRank = new ComboBox();
            lblAddress = new Label();
            txtAddress = new TextBox();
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
            dgvCustomers = new DataGridView();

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
            ((System.ComponentModel.ISupportInitialize)dgvCustomers).BeginInit();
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
            lblTitle.Text = "Customers";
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
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 28F));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.AutoSize));
            tlpFields.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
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
            lblCustomerId.AutoSize = true;
            lblCustomerId.Dock = DockStyle.Fill;
            lblCustomerId.Font = UiTheme.FontLabel;
            lblCustomerId.ForeColor = UiTheme.TextSecondary;
            lblCustomerId.Margin = new Padding(0, 6, 12, 6);
            lblCustomerId.Name = "lblCustomerId";
            lblCustomerId.Text = "ID";
            lblCustomerId.TextAlign = ContentAlignment.MiddleLeft;
            lblCustomerId.UseMnemonic = false;

            txtCustomerId.BackColor = UiTheme.DisabledBg;
            txtCustomerId.BorderStyle = BorderStyle.FixedSingle;
            txtCustomerId.Dock = DockStyle.Fill;
            txtCustomerId.Font = UiTheme.FontInput;
            txtCustomerId.Margin = new Padding(0, 4, 18, 8);
            txtCustomerId.Name = "txtCustomerId";
            txtCustomerId.ReadOnly = true;
            txtCustomerId.TabIndex = 1;

            lblCustomerName.AutoSize = true;
            lblCustomerName.Dock = DockStyle.Fill;
            lblCustomerName.Font = UiTheme.FontLabel;
            lblCustomerName.ForeColor = UiTheme.TextSecondary;
            lblCustomerName.Margin = new Padding(0, 6, 12, 6);
            lblCustomerName.Name = "lblCustomerName";
            lblCustomerName.Text = "Name";
            lblCustomerName.TextAlign = ContentAlignment.MiddleLeft;
            lblCustomerName.UseMnemonic = false;

            txtCustomerName.BorderStyle = BorderStyle.FixedSingle;
            txtCustomerName.Dock = DockStyle.Fill;
            txtCustomerName.Font = UiTheme.FontInput;
            txtCustomerName.Margin = new Padding(0, 4, 0, 8);
            txtCustomerName.Name = "txtCustomerName";
            txtCustomerName.TabIndex = 2;

            // Hàng 2
            lblPhoneNumber.AutoSize = true;
            lblPhoneNumber.Dock = DockStyle.Fill;
            lblPhoneNumber.Font = UiTheme.FontLabel;
            lblPhoneNumber.ForeColor = UiTheme.TextSecondary;
            lblPhoneNumber.Margin = new Padding(0, 6, 12, 6);
            lblPhoneNumber.Name = "lblPhoneNumber";
            lblPhoneNumber.Text = "Phone";
            lblPhoneNumber.TextAlign = ContentAlignment.MiddleLeft;
            lblPhoneNumber.UseMnemonic = false;

            txtPhoneNumber.BorderStyle = BorderStyle.FixedSingle;
            txtPhoneNumber.Dock = DockStyle.Fill;
            txtPhoneNumber.Font = UiTheme.FontInput;
            txtPhoneNumber.Margin = new Padding(0, 4, 18, 8);
            txtPhoneNumber.Name = "txtPhoneNumber";
            txtPhoneNumber.TabIndex = 3;

            lblRewardPoints.AutoSize = true;
            lblRewardPoints.Dock = DockStyle.Fill;
            lblRewardPoints.Font = UiTheme.FontLabel;
            lblRewardPoints.ForeColor = UiTheme.TextSecondary;
            lblRewardPoints.Margin = new Padding(0, 6, 12, 6);
            lblRewardPoints.Name = "lblRewardPoints";
            lblRewardPoints.Text = "Points";
            lblRewardPoints.TextAlign = ContentAlignment.MiddleLeft;
            lblRewardPoints.UseMnemonic = false;

            txtRewardPoints.BorderStyle = BorderStyle.FixedSingle;
            txtRewardPoints.Dock = DockStyle.Fill;
            txtRewardPoints.Font = UiTheme.FontInput;
            txtRewardPoints.Margin = new Padding(0, 4, 18, 8);
            txtRewardPoints.Name = "txtRewardPoints";
            txtRewardPoints.TabIndex = 4;

            lblMembershipRank.AutoSize = true;
            lblMembershipRank.Dock = DockStyle.Fill;
            lblMembershipRank.Font = UiTheme.FontLabel;
            lblMembershipRank.ForeColor = UiTheme.TextSecondary;
            lblMembershipRank.Margin = new Padding(0, 6, 12, 6);
            lblMembershipRank.Name = "lblMembershipRank";
            lblMembershipRank.Text = "Tier";
            lblMembershipRank.TextAlign = ContentAlignment.MiddleLeft;
            lblMembershipRank.UseMnemonic = false;

            cboMembershipRank.DisplayMember = "Text";
            cboMembershipRank.Dock = DockStyle.Fill;
            cboMembershipRank.DropDownStyle = ComboBoxStyle.DropDownList;
            cboMembershipRank.Font = UiTheme.FontInput;
            cboMembershipRank.Margin = new Padding(0, 4, 0, 8);
            cboMembershipRank.Name = "cboMembershipRank";
            cboMembershipRank.TabIndex = 5;
            cboMembershipRank.ValueMember = "Value";

            // Hàng 3
            lblAddress.AutoSize = true;
            lblAddress.Dock = DockStyle.Fill;
            lblAddress.Font = UiTheme.FontLabel;
            lblAddress.ForeColor = UiTheme.TextSecondary;
            lblAddress.Margin = new Padding(0, 6, 12, 6);
            lblAddress.Name = "lblAddress";
            lblAddress.Text = "Address";
            lblAddress.TextAlign = ContentAlignment.MiddleLeft;
            lblAddress.UseMnemonic = false;

            txtAddress.BorderStyle = BorderStyle.FixedSingle;
            txtAddress.Dock = DockStyle.Fill;
            txtAddress.Font = UiTheme.FontInput;
            txtAddress.Margin = new Padding(0, 4, 0, 4);
            txtAddress.Name = "txtAddress";
            txtAddress.TabIndex = 6;

            tlpFields.Controls.Add(lblCustomerId, 0, 0);
            tlpFields.Controls.Add(txtCustomerId, 1, 0);
            tlpFields.Controls.Add(lblCustomerName, 2, 0);
            tlpFields.Controls.Add(txtCustomerName, 3, 0);
            tlpFields.SetColumnSpan(txtCustomerName, 3);

            tlpFields.Controls.Add(lblPhoneNumber, 0, 1);
            tlpFields.Controls.Add(txtPhoneNumber, 1, 1);
            tlpFields.Controls.Add(lblRewardPoints, 2, 1);
            tlpFields.Controls.Add(txtRewardPoints, 3, 1);
            tlpFields.Controls.Add(lblMembershipRank, 4, 1);
            tlpFields.Controls.Add(cboMembershipRank, 5, 1);

            tlpFields.Controls.Add(lblAddress, 0, 2);
            tlpFields.Controls.Add(txtAddress, 1, 2);
            tlpFields.SetColumnSpan(txtAddress, 5);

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
            pnlGridCard.Controls.Add(dgvCustomers);
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Margin = new Padding(20, 0, 20, 18);
            pnlGridCard.Name = "pnlGridCard";

            UiTheme.StyleGrid(dgvCustomers);
            dgvCustomers.Dock = DockStyle.Fill;
            dgvCustomers.Name = "dgvCustomers";
            dgvCustomers.TabIndex = 13;
            dgvCustomers.CellClick += dgvCustomers_CellClick;

            tlpRoot.Controls.Add(menuBar, 0, 0);
            tlpRoot.Controls.Add(tlpHeader, 0, 1);
            tlpRoot.Controls.Add(pnlInputCard, 0, 2);
            tlpRoot.Controls.Add(pnlSearchCard, 0, 3);
            tlpRoot.Controls.Add(pnlGridCard, 0, 4);

            // FormCustomerManagement
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = UiTheme.FormBackground;
            ClientSize = new Size(1080, 680);
            Controls.Add(tlpRoot);
            Font = UiTheme.FontBody;
            MinimumSize = new Size(940, 600);
            Name = "FormCustomerManagement";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Customers - Mini Supermarket";
            Load += FormCustomerManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvCustomers).EndInit();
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
        private Label lblCustomerId = null!;
        private TextBox txtCustomerId = null!;
        private Label lblCustomerName = null!;
        private TextBox txtCustomerName = null!;
        private Label lblPhoneNumber = null!;
        private TextBox txtPhoneNumber = null!;
        private Label lblRewardPoints = null!;
        private TextBox txtRewardPoints = null!;
        private Label lblMembershipRank = null!;
        private ComboBox cboMembershipRank = null!;
        private Label lblAddress = null!;
        private TextBox txtAddress = null!;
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
        private DataGridView dgvCustomers = null!;
    }
}
