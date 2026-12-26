namespace MiniSupermarket.WinForms
{
    public partial class FormMainShell : Form, ILocalizableForm
    {
        private Form? _activeForm;
        private NavTabButton? _activeTab;
        private System.Windows.Forms.Timer? _clockTimer;

        public bool IsLoggingOut { get; private set; }

        public FormMainShell()
        {
            InitializeComponent();
            AppLanguage.LanguageChanged += OnLanguageChanged;
            FormClosed += (_, _) =>
            {
                AppLanguage.LanguageChanged -= OnLanguageChanged;
                _clockTimer?.Stop();
                _clockTimer?.Dispose();
            };
        }

        private void OnLanguageChanged()
        {
            if (IsDisposed) return;
            ApplyLanguage();
            if (_activeForm is ILocalizableForm localizable)
            {
                localizable.ApplyLanguage();
            }
        }

        public void ApplyLanguage()
        {
            Text = AppLanguage.T("app.title");
            btnPOS.Text = AppLanguage.T("nav.sales");
            btnProduct.Text = AppLanguage.T("nav.products");
            btnCategory.Text = AppLanguage.T("nav.categories");
            btnCustomer.Text = AppLanguage.T("nav.customers");
            btnUserManage.Text = AppLanguage.T("nav.staff");
            btnReports.Text = AppLanguage.T("nav.reports");
            btnLogout.Text = AppLanguage.T("nav.logout");

            lblBrandTitle.Text = AppLanguage.T("app.brand");
            lblBrandSubtitle.Text = AppLanguage.T("app.short_tagline");
            lblStaffName.Text = string.IsNullOrWhiteSpace(SessionManager.CurrentFullName)
                ? SessionManager.CurrentUsername
                : SessionManager.CurrentFullName;
            lblStaffRole.Text = AppLanguage.TranslateRole(SessionManager.CurrentRole);
            pnlBrandBadge.Invalidate();
            btnLang.Invalidate();
        }

        private void FormMainShell_Load(object? sender, EventArgs e)
        {
            string role = (SessionManager.CurrentRole ?? string.Empty).Trim().ToUpperInvariant();
            if (role != "ADMIN" && role != "CASHIER" && role != "WAREHOUSE")
            {
                MessageBox.Show(AppLanguage.T("err.unsupported_role"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SessionManager.Clear();
                IsLoggingOut = true;
                Close();
                return;
            }

            ApplyLanguage();
            StartClock();
            ApplyRolePermissions(role);
            OpenDefaultScreenByRole(role);
        }

        private void StartClock()
        {
            UpdateClock();
            _clockTimer = new System.Windows.Forms.Timer { Interval = 30_000 };
            _clockTimer.Tick += (_, _) => UpdateClock();
            _clockTimer.Start();
        }

        private void UpdateClock()
        {
            var now = DateTime.Now;
            lblClockTime.Text = now.ToString("HH:mm");
            lblClockDate.Text = now.ToString("dd/MM");
        }

        private void panelTopCommand_Paint(object? sender, PaintEventArgs e)
        {
            using var pen = new Pen(UiTheme.BorderColor, 1);
            e.Graphics.DrawLine(pen, 0, panelTopCommand.Height - 1, panelTopCommand.Width, panelTopCommand.Height - 1);
        }

        private void pnlBrandBadge_Paint(object? sender, PaintEventArgs e)
        {
            int size = Math.Min(pnlBrandBadge.ClientSize.Width, pnlBrandBadge.ClientSize.Height) - 2;
            if (size <= 4) return;
            int x = (pnlBrandBadge.ClientSize.Width - size) / 2;
            int y = (pnlBrandBadge.ClientSize.Height - size) / 2;
            UiTheme.DrawStoreBadge(e.Graphics, new Rectangle(x, y, size, size), Math.Max(8, size / 4));
        }

        // Phân quyền trực quan: giữ nhãn gọn, làm mờ tinh tế và gắn con trỏ Cursors.No
        private void ApplyRolePermissions(string role)
        {
            bool admin = role == "ADMIN";
            bool cashier = role == "CASHIER";
            bool warehouse = role == "WAREHOUSE";

            btnPOS.IsDenied = !(admin || cashier);
            btnCustomer.IsDenied = !(admin || cashier);
            btnProduct.IsDenied = !(admin || warehouse);
            btnCategory.IsDenied = !(admin || warehouse);
            btnUserManage.IsDenied = !admin;
            btnReports.IsDenied = !(admin || cashier);
        }

        private void OpenDefaultScreenByRole(string role)
        {
            switch (role)
            {
                case "ADMIN":
                    OpenChildForm(new FormPOS(), btnPOS);
                    break;
                case "CASHIER":
                    OpenChildForm(new FormPOS(), btnPOS);
                    break;
                case "WAREHOUSE":
                    OpenChildForm(new FormProductManagement(), btnProduct);
                    break;
            }
        }

        private void OpenChildForm(Form childForm, NavTabButton senderTab)
        {
            if (senderTab.IsDenied)
            {
                MessageBox.Show(AppLanguage.T("err.denied"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_activeTab == senderTab && _activeForm != null && !_activeForm.IsDisposed)
            {
                return;
            }

            var previousForm = _activeForm;
            HighlightActiveTab(senderTab);

            UiTheme.EnableDoubleBuffering(childForm);
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            // Chống chớp trắng: khóa layout, thêm form mới lên trên rồi mới gỡ/hủy form cũ
            panelMainContent.SuspendLayout();
            try
            {
                _activeForm = childForm;
                panelMainContent.Controls.Add(childForm);
                panelMainContent.Tag = childForm;
                childForm.Show();
                childForm.BringToFront();

                if (previousForm != null)
                {
                    panelMainContent.Controls.Remove(previousForm);
                    previousForm.Close();
                    previousForm.Dispose();
                }
            }
            finally
            {
                panelMainContent.ResumeLayout(true);
            }
        }

        private void HighlightActiveTab(NavTabButton active)
        {
            _activeTab = active;
            foreach (var tab in new[] { btnPOS, btnProduct, btnCategory, btnCustomer, btnUserManage, btnReports })
            {
                tab.IsActive = tab == active;
            }
        }

        private void TryOpenTab(NavTabButton tab, Func<Form> factory)
        {
            if (tab.IsDenied)
            {
                MessageBox.Show(AppLanguage.T("err.denied"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (_activeTab == tab && _activeForm != null && !_activeForm.IsDisposed)
            {
                return;
            }

            OpenChildForm(factory(), tab);
        }

        private void btnPOS_Click(object? sender, EventArgs e) => TryOpenTab(btnPOS, () => new FormPOS());

        private void btnProduct_Click(object? sender, EventArgs e) => TryOpenTab(btnProduct, () => new FormProductManagement());

        private void btnCategory_Click(object? sender, EventArgs e) => TryOpenTab(btnCategory, () => new FormCategoryManagement());

        private void btnCustomer_Click(object? sender, EventArgs e) => TryOpenTab(btnCustomer, () => new FormCustomerManagement());

        private void btnUserManage_Click(object? sender, EventArgs e)
        {
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                btnUserManage.IsDenied = true;
            }

            TryOpenTab(btnUserManage, () => new FormUserManagement());
        }

        private void btnReports_Click(object? sender, EventArgs e)
        {
            string role = (SessionManager.CurrentRole ?? string.Empty).Trim().ToUpperInvariant();
            if (role != "ADMIN" && role != "CASHIER")
            {
                btnReports.IsDenied = true;
            }

            TryOpenTab(btnReports, () => new FormQuickReport());
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show(AppLanguage.T("nav.logout_confirm"), AppLanguage.T("common.confirm"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes) return;

            _activeForm?.Close();
            _activeForm = null;
            SessionManager.Clear();
            IsLoggingOut = true;
            Close();
        }
    }
}
