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
            pnlToolbar = new RoundedPanel();
            tlpBody = new TableLayoutPanel();
            pnlGridCard = new RoundedPanel();
            pnlDetailCard = new RoundedPanel();

            lblTitle = new Label();
            btnLoad = UiTheme.CreateSecondaryButton("Làm mới");

            dgvUsers = new DataGridView();

            lblDetailTitle = new Label();
            lblUserId = new Label();
            txtUserId = new RoundedTextBox();
            lblUsername = new Label();
            txtUsername = new RoundedTextBox();
            lblPassword = new Label();
            txtPassword = new RoundedTextBox();
            lblFullName = new Label();
            txtFullName = new RoundedTextBox();
            lblRole = new Label();
            cboRole = new ComboBox();

            btnAdd = UiTheme.CreatePrimaryButton("Thêm mới");
            btnResetPassword = UiTheme.CreateInfoButton("Đặt lại mật khẩu");
            btnToggleLock = UiTheme.CreateDangerButton("Khóa / Mở khóa");
            btnClear = UiTheme.CreateSecondaryButton("Nhập mới");

            tlpRoot.SuspendLayout();
            pnlToolbar.SuspendLayout();
            tlpBody.SuspendLayout();
            pnlGridCard.SuspendLayout();
            pnlDetailCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvUsers).BeginInit();
            SuspendLayout();

            // Root
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.RowCount = 2;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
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
                ColumnCount = 2,
                RowCount = 1,
                BackColor = UiTheme.CardBg
            };
            tlpBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 86F));
            tlpBar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));

            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = UiTheme.FontTitle;
            lblTitle.ForeColor = UiTheme.TextPrimary;
            lblTitle.TextAlign = ContentAlignment.MiddleLeft;
            tlpBar.Controls.Add(lblTitle, 0, 0);

            btnLoad.Dock = DockStyle.Fill;
            btnLoad.Margin = new Padding(0, 2, 0, 2);
            btnLoad.Click += btnLoad_Click;
            tlpBar.Controls.Add(btnLoad, 1, 0);

            pnlToolbar.Controls.Add(tlpBar);

            // Body: 64% Grid / 36% Detail
            tlpBody.Dock = DockStyle.Fill;
            tlpBody.ColumnCount = 2;
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
            tlpBody.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpBody.RowCount = 1;
            tlpBody.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBody.BackColor = UiTheme.WorkspaceBg;
            tlpBody.Controls.Add(pnlGridCard, 0, 0);
            tlpBody.Controls.Add(pnlDetailCard, 1, 0);

            // Grid Card
            pnlGridCard.Dock = DockStyle.Fill;
            pnlGridCard.Margin = new Padding(0, 0, 12, 0);
            pnlGridCard.Padding = new Padding(12);

            UiTheme.StyleDataGridView(dgvUsers);
            dgvUsers.AutoGenerateColumns = false;
            dgvUsers.ReadOnly = true;
            dgvUsers.Dock = DockStyle.Fill;
            dgvUsers.SelectionChanged += dgvUsers_SelectionChanged;
            dgvUsers.DataBindingComplete += dgvUsers_DataBindingComplete;
            dgvUsers.CellFormatting += dgvUsers_CellFormatting;
            pnlGridCard.Controls.Add(dgvUsers);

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
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); // 1: lblId / lblRole
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 2: txtId / cboRole
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); // 3: lblUsername
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 4: txtUsername
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); // 5: lblPassword
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 6: txtPassword
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F)); // 7: lblFullName
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 44F)); // 8: txtFullName
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F)); // 9: Add / Clear
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F)); // 10: ResetPass / ToggleLock
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Percent, 100F)); // 11: Spacer hút khoảng trống thừa

            lblDetailTitle.Dock = DockStyle.Fill;
            lblDetailTitle.Font = UiTheme.FontSection;
            lblDetailTitle.ForeColor = UiTheme.TextPrimary;
            lblDetailTitle.TextAlign = ContentAlignment.MiddleLeft;
            tlpDetail.Controls.Add(lblDetailTitle, 0, 0);
            tlpDetail.SetColumnSpan(lblDetailTitle, 2);

            StyleFieldLabel(lblUserId);
            StyleFieldLabel(lblRole);
            tlpDetail.Controls.Add(lblUserId, 0, 1);
            tlpDetail.Controls.Add(lblRole, 1, 1);

            txtUserId.Dock = DockStyle.Fill;
            txtUserId.ReadOnly = true;
            txtUserId.Margin = new Padding(0, 2, 6, 4);
            tlpDetail.Controls.Add(txtUserId, 0, 2);

            cboRole.Dock = DockStyle.Top;
            cboRole.DropDownStyle = ComboBoxStyle.DropDownList;
            cboRole.Font = UiTheme.FontInput;
            cboRole.Margin = new Padding(6, 6, 0, 4);
            tlpDetail.Controls.Add(cboRole, 1, 2);

            StyleFieldLabel(lblUsername);
            tlpDetail.Controls.Add(lblUsername, 0, 3);
            tlpDetail.SetColumnSpan(lblUsername, 2);

            txtUsername.Dock = DockStyle.Fill;
            txtUsername.MaxLength = 50;
            txtUsername.Margin = new Padding(0, 2, 0, 4);
            tlpDetail.Controls.Add(txtUsername, 0, 4);
            tlpDetail.SetColumnSpan(txtUsername, 2);

            StyleFieldLabel(lblPassword);
            tlpDetail.Controls.Add(lblPassword, 0, 5);
            tlpDetail.SetColumnSpan(lblPassword, 2);

            txtPassword.Dock = DockStyle.Fill;
            txtPassword.MaxLength = 100;
            txtPassword.IsPassword = true;
            txtPassword.Margin = new Padding(0, 2, 0, 4);
            tlpDetail.Controls.Add(txtPassword, 0, 6);
            tlpDetail.SetColumnSpan(txtPassword, 2);

            StyleFieldLabel(lblFullName);
            tlpDetail.Controls.Add(lblFullName, 0, 7);
            tlpDetail.SetColumnSpan(lblFullName, 2);

            txtFullName.Dock = DockStyle.Fill;
            txtFullName.MaxLength = 100;
            txtFullName.Margin = new Padding(0, 2, 0, 6);
            tlpDetail.Controls.Add(txtFullName, 0, 8);
            tlpDetail.SetColumnSpan(txtFullName, 2);

            btnAdd.Dock = DockStyle.Fill;
            btnAdd.Margin = new Padding(0, 8, 6, 4);
            btnAdd.Click += btnAdd_Click;
            tlpDetail.Controls.Add(btnAdd, 0, 9);

            btnClear.Dock = DockStyle.Fill;
            btnClear.Margin = new Padding(6, 8, 0, 4);
            btnClear.Click += (_, _) => ClearInputs();
            tlpDetail.Controls.Add(btnClear, 1, 9);

            btnResetPassword.Dock = DockStyle.Fill;
            btnResetPassword.Margin = new Padding(0, 4, 6, 4);
            btnResetPassword.Click += btnResetPassword_Click;
            tlpDetail.Controls.Add(btnResetPassword, 0, 10);

            btnToggleLock.Dock = DockStyle.Fill;
            btnToggleLock.Margin = new Padding(6, 4, 0, 4);
            btnToggleLock.Click += btnToggleLock_Click;
            tlpDetail.Controls.Add(btnToggleLock, 1, 10);

            pnlDetailCard.Controls.Add(tlpDetail);

            // FormUserManagement
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = UiTheme.WorkspaceBg;
            ClientSize = new Size(1120, 640);
            Controls.Add(tlpRoot);
            Font = UiTheme.FontBody;
            Name = "FormUserManagement";
            Text = "Quản lý nhân viên";
            Load += FormUserManagement_Load;

            ((System.ComponentModel.ISupportInitialize)dgvUsers).EndInit();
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
        private RoundedButton btnLoad = null!;

        private DataGridView dgvUsers = null!;

        private Label lblDetailTitle = null!;
        private Label lblUserId = null!;
        private RoundedTextBox txtUserId = null!;
        private Label lblUsername = null!;
        private RoundedTextBox txtUsername = null!;
        private Label lblPassword = null!;
        private RoundedTextBox txtPassword = null!;
        private Label lblFullName = null!;
        private RoundedTextBox txtFullName = null!;
        private Label lblRole = null!;
        private ComboBox cboRole = null!;

        private RoundedButton btnAdd = null!;
        private RoundedButton btnResetPassword = null!;
        private RoundedButton btnToggleLock = null!;
        private RoundedButton btnClear = null!;
    }
}
