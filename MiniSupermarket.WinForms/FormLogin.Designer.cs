namespace MiniSupermarket.WinForms
{
    partial class FormLogin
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
            tlpOuter = new TableLayoutPanel();
            menuBar = new OfficeMenuBar(OfficeTab.None, showNavTabs: false);
            tlpRoot = new TableLayoutPanel();
            pnlBrand = new Panel();
            lblBrandName = new Label();
            tlpRightWrap = new TableLayoutPanel();
            pnlCard = new Panel();
            tlpForm = new TableLayoutPanel();
            lblTitle = new Label();
            lblUser = new Label();
            txtUser = new TextBox();
            lblPass = new Label();
            txtPass = new TextBox();
            btnLogin = new Button();

            tlpOuter.SuspendLayout();
            tlpRoot.SuspendLayout();
            pnlBrand.SuspendLayout();
            tlpRightWrap.SuspendLayout();
            pnlCard.SuspendLayout();
            tlpForm.SuspendLayout();
            SuspendLayout();

            // tlpOuter: Thanh Menu Office 36px ở đỉnh + Nội dung 100%
            tlpOuter.ColumnCount = 1;
            tlpOuter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpOuter.Dock = DockStyle.Fill;
            tlpOuter.Margin = new Padding(0);
            tlpOuter.Name = "tlpOuter";
            tlpOuter.RowCount = 2;
            tlpOuter.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            tlpOuter.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // tlpRoot: 40% cột tím thương hiệu - 60% khung đăng nhập
            tlpRoot.ColumnCount = 2;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 60F));
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Name = "tlpRoot";
            tlpRoot.RowCount = 1;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // pnlBrand: Chỉ giữ duy nhất tên thương hiệu căn giữa tinh gọn
            pnlBrand.BackColor = UiTheme.BrandPurple;
            pnlBrand.Controls.Add(lblBrandName);
            pnlBrand.Dock = DockStyle.Fill;
            pnlBrand.Margin = new Padding(0);
            pnlBrand.Name = "pnlBrand";
            pnlBrand.Padding = new Padding(24);

            lblBrandName.AutoSize = false;
            lblBrandName.Dock = DockStyle.Fill;
            lblBrandName.Font = new Font("Segoe UI", 21F, FontStyle.Bold);
            lblBrandName.ForeColor = Color.White;
            lblBrandName.Name = "lblBrandName";
            lblBrandName.Text = "MINI SUPERMARKET";
            lblBrandName.TextAlign = ContentAlignment.MiddleCenter;
            lblBrandName.UseMnemonic = false;

            // tlpRightWrap: Căn giữa thẻ đăng nhập theo %
            tlpRightWrap.BackColor = UiTheme.FormBackground;
            tlpRightWrap.ColumnCount = 3;
            tlpRightWrap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            tlpRightWrap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 76F));
            tlpRightWrap.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 12F));
            tlpRightWrap.Dock = DockStyle.Fill;
            tlpRightWrap.Margin = new Padding(0);
            tlpRightWrap.Name = "tlpRightWrap";
            tlpRightWrap.RowCount = 3;
            tlpRightWrap.RowStyles.Add(new RowStyle(SizeType.Percent, 14F));
            tlpRightWrap.RowStyles.Add(new RowStyle(SizeType.Percent, 72F));
            tlpRightWrap.RowStyles.Add(new RowStyle(SizeType.Percent, 14F));

            // pnlCard
            UiTheme.StyleCard(pnlCard, 28);
            pnlCard.Controls.Add(tlpForm);
            pnlCard.Dock = DockStyle.Fill;
            pnlCard.Margin = new Padding(0);
            pnlCard.Name = "pnlCard";

            // tlpForm: Tối giản tuyệt đối (Sign In -> Username -> Password -> Sign In)
            tlpForm.ColumnCount = 1;
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpForm.Dock = DockStyle.Fill;
            tlpForm.Name = "tlpForm";
            tlpForm.RowCount = 7;
            tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));

            lblTitle.AutoSize = true;
            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblTitle.ForeColor = UiTheme.TextPrimary;
            lblTitle.Margin = new Padding(0, 0, 0, 20);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Sign In";
            lblTitle.UseMnemonic = false;

            lblUser.AutoSize = true;
            lblUser.Dock = DockStyle.Fill;
            lblUser.Font = UiTheme.FontLabel;
            lblUser.ForeColor = UiTheme.TextSecondary;
            lblUser.Margin = new Padding(0, 0, 0, 6);
            lblUser.Name = "lblUser";
            lblUser.Text = "Username";
            lblUser.UseMnemonic = false;

            txtUser.BorderStyle = BorderStyle.FixedSingle;
            txtUser.Dock = DockStyle.Fill;
            txtUser.Font = new Font("Segoe UI", 10.5F);
            txtUser.Margin = new Padding(0, 0, 0, 14);
            txtUser.Name = "txtUser";
            txtUser.PlaceholderText = "Username";
            txtUser.TabIndex = 1;

            lblPass.AutoSize = true;
            lblPass.Dock = DockStyle.Fill;
            lblPass.Font = UiTheme.FontLabel;
            lblPass.ForeColor = UiTheme.TextSecondary;
            lblPass.Margin = new Padding(0, 0, 0, 6);
            lblPass.Name = "lblPass";
            lblPass.Text = "Password";
            lblPass.UseMnemonic = false;

            txtPass.BorderStyle = BorderStyle.FixedSingle;
            txtPass.Dock = DockStyle.Fill;
            txtPass.Font = new Font("Segoe UI", 10.5F);
            txtPass.Margin = new Padding(0, 0, 0, 10);
            txtPass.Name = "txtPass";
            txtPass.PlaceholderText = "Password";
            txtPass.TabIndex = 2;
            txtPass.UseSystemPasswordChar = true;

            UiTheme.StylePrimaryButton(btnLogin);
            btnLogin.Dock = DockStyle.Fill;
            btnLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLogin.Margin = new Padding(0);
            btnLogin.Name = "btnLogin";
            btnLogin.TabIndex = 3;
            btnLogin.Text = "Sign In";
            btnLogin.Click += btnLogin_Click;

            tlpForm.Controls.Add(lblTitle, 0, 0);
            tlpForm.Controls.Add(lblUser, 0, 1);
            tlpForm.Controls.Add(txtUser, 0, 2);
            tlpForm.Controls.Add(lblPass, 0, 3);
            tlpForm.Controls.Add(txtPass, 0, 4);
            tlpForm.Controls.Add(btnLogin, 0, 6);

            tlpRightWrap.Controls.Add(pnlCard, 1, 1);

            tlpRoot.Controls.Add(pnlBrand, 0, 0);
            tlpRoot.Controls.Add(tlpRightWrap, 1, 0);

            tlpOuter.Controls.Add(menuBar, 0, 0);
            tlpOuter.Controls.Add(tlpRoot, 0, 1);

            // FormLogin
            AcceptButton = btnLogin;
            AutoScaleDimensions = new SizeF(96F, 96F);
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = UiTheme.FormBackground;
            ClientSize = new Size(860, 500);
            Controls.Add(tlpOuter);
            Font = UiTheme.FontBody;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Sign In - Mini Supermarket";

            tlpForm.ResumeLayout(false);
            tlpForm.PerformLayout();
            pnlCard.ResumeLayout(false);
            tlpRightWrap.ResumeLayout(false);
            pnlBrand.ResumeLayout(false);
            tlpRoot.ResumeLayout(false);
            tlpOuter.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel tlpOuter = null!;
        private OfficeMenuBar menuBar = null!;
        private TableLayoutPanel tlpRoot = null!;
        private Panel pnlBrand = null!;
        private Label lblBrandName = null!;
        private TableLayoutPanel tlpRightWrap = null!;
        private Panel pnlCard = null!;
        private TableLayoutPanel tlpForm = null!;
        private Label lblTitle = null!;
        private Label lblUser = null!;
        private TextBox txtUser = null!;
        private Label lblPass = null!;
        private TextBox txtPass = null!;
        private Button btnLogin = null!;
    }
}
