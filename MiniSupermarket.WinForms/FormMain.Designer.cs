namespace MiniSupermarket.WinForms
{
    partial class FormMain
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

        // Tạo thẻ chức năng tối giản: chỉ gồm Tiêu đề rõ nét + Nút hành động ngắn gọn
        private static Panel BuildModuleCard(string cardName, Label titleLabel, Button actionButton)
        {
            var card = new Panel
            {
                Name = cardName,
                Dock = DockStyle.Fill,
                Margin = new Padding(10)
            };
            UiTheme.StyleCard(card, 22);

            var layout = new TableLayoutPanel
            {
                ColumnCount = 1,
                RowCount = 3,
                Dock = DockStyle.Fill,
                BackColor = Color.Transparent,
                Margin = new Padding(0)
            };
            layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));

            titleLabel.AutoSize = false;
            titleLabel.Dock = DockStyle.Fill;
            titleLabel.Height = 36;
            titleLabel.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            titleLabel.ForeColor = UiTheme.TextPrimary;
            titleLabel.Margin = new Padding(0);
            titleLabel.UseMnemonic = false;

            actionButton.Dock = DockStyle.Fill;
            actionButton.Height = 38;
            actionButton.Margin = new Padding(0);

            layout.Controls.Add(titleLabel, 0, 0);
            layout.Controls.Add(actionButton, 0, 2);

            card.Controls.Add(layout);
            return card;
        }

        private void InitializeComponent()
        {
            tlpRoot = new TableLayoutPanel();
            menuBar = new OfficeMenuBar(OfficeTab.Home, showNavTabs: true);
            tlpHeader = new TableLayoutPanel();
            lblBrand = new Label();
            pnlHeaderRight = new FlowLayoutPanel();
            lblSubtitle = new Label();
            btnLogout = new Button();
            tlpBody = new TableLayoutPanel();
            lblTitle = new Label();
            tlpCards = new TableLayoutPanel();
            lblCardCategories = new Label();
            lblCardCustomers = new Label();
            lblCardUsers = new Label();
            btnOpenCategories = new Button();
            btnOpenCustomers = new Button();
            btnUserManagement = new Button();

            tlpRoot.SuspendLayout();
            tlpHeader.SuspendLayout();
            pnlHeaderRight.SuspendLayout();
            tlpBody.SuspendLayout();
            tlpCards.SuspendLayout();
            SuspendLayout();

            // tlpRoot: Menu Office 36px -> Header tím 52px -> Body 100%
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 3;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));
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
            tlpHeader.Padding = new Padding(24, 0, 24, 0);
            tlpHeader.RowCount = 1;
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblBrand.AutoSize = true;
            lblBrand.Dock = DockStyle.Fill;
            lblBrand.Font = new Font("Segoe UI", 13F, FontStyle.Bold);
            lblBrand.ForeColor = Color.White;
            lblBrand.Name = "lblBrand";
            lblBrand.Text = "MINI SUPERMARKET";
            lblBrand.TextAlign = ContentAlignment.MiddleLeft;
            lblBrand.UseMnemonic = false;

            pnlHeaderRight.AutoSize = true;
            pnlHeaderRight.BackColor = Color.Transparent;
            pnlHeaderRight.Dock = DockStyle.Fill;
            pnlHeaderRight.FlowDirection = FlowDirection.LeftToRight;
            pnlHeaderRight.Margin = new Padding(0);
            pnlHeaderRight.Padding = new Padding(0, 9, 0, 0);
            pnlHeaderRight.WrapContents = false;

            UiTheme.StyleRoleBadge(lblSubtitle);
            lblSubtitle.Margin = new Padding(0, 4, 12, 0);
            lblSubtitle.Name = "lblSubtitle";
            lblSubtitle.Text = "Role: -";

            UiTheme.StyleHeaderLogoutButton(btnLogout);
            btnLogout.Margin = new Padding(0);
            btnLogout.Name = "btnLogout";
            btnLogout.Size = new Size(104, 34);
            btnLogout.TabIndex = 3;
            btnLogout.Text = "Sign Out";
            btnLogout.Click += btnLogout_Click;

            pnlHeaderRight.Controls.Add(lblSubtitle);
            pnlHeaderRight.Controls.Add(btnLogout);

            tlpHeader.Controls.Add(lblBrand, 0, 0);
            tlpHeader.Controls.Add(pnlHeaderRight, 2, 0);

            // tlpBody: Tối giản, thẻ gọn gàng cao 164px
            tlpBody.BackColor = UiTheme.FormBackground;
            tlpBody.ColumnCount = 1;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.Margin = new Padding(0);
            tlpBody.Name = "tlpBody";
            tlpBody.Padding = new Padding(28, 28, 28, 28);
            tlpBody.RowCount = 3;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Absolute, 168F));
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.TextPrimary;
            lblTitle.Margin = new Padding(10, 0, 10, 16);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Home";
            lblTitle.UseMnemonic = false;

            UiTheme.StylePrimaryButton(btnOpenCategories);
            btnOpenCategories.Name = "btnOpenCategories";
            btnOpenCategories.TabIndex = 0;
            btnOpenCategories.Text = "Open";
            btnOpenCategories.Click += btnOpenCategories_Click;

            UiTheme.StylePrimaryButton(btnOpenCustomers);
            btnOpenCustomers.Name = "btnOpenCustomers";
            btnOpenCustomers.TabIndex = 1;
            btnOpenCustomers.Text = "Open";
            btnOpenCustomers.Click += btnOpenCustomers_Click;

            UiTheme.StylePrimaryButton(btnUserManagement);
            btnUserManagement.Name = "btnUserManagement";
            btnUserManagement.TabIndex = 2;
            btnUserManagement.Text = "Open";
            btnUserManagement.Click += btnUserManagement_Click;

            lblCardCategories.Name = "lblCardCategories";
            lblCardCategories.Text = "Categories";

            lblCardCustomers.Name = "lblCardCustomers";
            lblCardCustomers.Text = "Customers";

            lblCardUsers.Name = "lblCardUsers";
            lblCardUsers.Text = "Users";

            tlpCards.BackColor = Color.Transparent;
            tlpCards.ColumnCount = 3;
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tlpCards.Dock = DockStyle.Fill;
            tlpCards.Margin = new Padding(0);
            tlpCards.Name = "tlpCards";
            tlpCards.RowCount = 1;
            tlpCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            pnlCardCategories = BuildModuleCard("pnlCardCategories", lblCardCategories, btnOpenCategories);
            pnlCardCustomers = BuildModuleCard("pnlCardCustomers", lblCardCustomers, btnOpenCustomers);
            pnlCardUsers = BuildModuleCard("pnlCardUsers", lblCardUsers, btnUserManagement);

            tlpCards.Controls.Add(pnlCardCategories, 0, 0);
            tlpCards.Controls.Add(pnlCardCustomers, 1, 0);
            tlpCards.Controls.Add(pnlCardUsers, 2, 0);

            tlpBody.Controls.Add(lblTitle, 0, 0);
            tlpBody.Controls.Add(tlpCards, 0, 1);

            tlpRoot.Controls.Add(menuBar, 0, 0);
            tlpRoot.Controls.Add(tlpHeader, 0, 1);
            tlpRoot.Controls.Add(tlpBody, 0, 2);

            // FormMain
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = UiTheme.FormBackground;
            ClientSize = new Size(1060, 600);
            Controls.Add(tlpRoot);
            Font = UiTheme.FontBody;
            MinimumSize = new Size(920, 540);
            Name = "FormMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Mini Supermarket - Home";
            Load += FormMain_Load;

            tlpCards.ResumeLayout(false);
            tlpBody.ResumeLayout(false);
            tlpBody.PerformLayout();
            pnlHeaderRight.ResumeLayout(false);
            pnlHeaderRight.PerformLayout();
            tlpHeader.ResumeLayout(false);
            tlpHeader.PerformLayout();
            tlpRoot.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel tlpRoot = null!;
        private OfficeMenuBar menuBar = null!;
        private TableLayoutPanel tlpHeader = null!;
        private Label lblBrand = null!;
        private FlowLayoutPanel pnlHeaderRight = null!;
        private Label lblSubtitle = null!;
        private Button btnLogout = null!;
        private TableLayoutPanel tlpBody = null!;
        private Label lblTitle = null!;
        private TableLayoutPanel tlpCards = null!;
        private Panel pnlCardCategories = null!;
        private Panel pnlCardCustomers = null!;
        private Panel pnlCardUsers = null!;
        private Label lblCardCategories = null!;
        private Label lblCardCustomers = null!;
        private Label lblCardUsers = null!;
        private Button btnOpenCategories = null!;
        private Button btnOpenCustomers = null!;
        private Button btnUserManagement = null!;
    }
}
