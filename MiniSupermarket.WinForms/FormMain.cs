namespace MiniSupermarket.WinForms
{
    public partial class FormMain : Form
    {
        public bool IsLoggingOut { get; private set; }

        public FormMain()
        {
            InitializeComponent();
        }

        private void FormMain_Load(object? sender, EventArgs e)
        {
            menuBar.ApplyRoleState();

            if (SessionManager.CurrentRole != "Admin")
            {
                UiTheme.ApplyDisabledStyle(btnUserManagement);
            }

            ApplyLanguage();
            AppLanguage.LanguageChanged += ApplyLanguage;
            FormClosed += (_, _) => AppLanguage.LanguageChanged -= ApplyLanguage;
            UiTheme.AttachDeniedCursor(this);
        }

        private void ApplyLanguage()
        {
            menuBar.RefreshLocalization();
            string roleDisplay = AppLanguage.FormatRole(SessionManager.CurrentRole);
            lblBrand.Text = AppLanguage.T("MINI SUPERMARKET", "SIÊU THỊ MINI");
            lblSubtitle.Text = $"{AppLanguage.T("Role", "Vai trò")}: {roleDisplay}";
            btnLogout.Text = AppLanguage.T("Sign Out", "Đăng xuất");
            lblTitle.Text = AppLanguage.T("Home", "Trang chủ");
            lblCardCategories.Text = AppLanguage.T("Categories", "Nhóm hàng hóa");
            lblCardCustomers.Text = AppLanguage.T("Customers", "Khách hàng");
            lblCardUsers.Text = AppLanguage.T("Users", "Nhân viên");
            string openText = AppLanguage.T("Open", "Mở");
            btnOpenCategories.Text = openText;
            btnOpenCustomers.Text = openText;
            btnUserManagement.Text = openText;
            Text = $"{AppLanguage.T("Mini Supermarket - Home", "Siêu Thị Mini - Trang chủ")} ({roleDisplay})";
        }

        private void btnOpenCategories_Click(object? sender, EventArgs e)
        {
            OpenOrActivateForm<FormCategoryManagement>();
        }

        private void btnOpenCustomers_Click(object? sender, EventArgs e)
        {
            OpenOrActivateForm<FormCustomerManagement>();
        }

        private void btnUserManagement_Click(object? sender, EventArgs e)
        {
            OpenOrActivateForm<FormUserManagement>();
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            foreach (var form in Application.OpenForms.Cast<Form>().ToList())
            {
                if (form is FormCategoryManagement || form is FormCustomerManagement || form is FormUserManagement)
                {
                    form.Close();
                }
            }

            SessionManager.Clear();
            IsLoggingOut = true;
            Close();
        }

        private static void OpenOrActivateForm<T>() where T : Form, new()
        {
            var existing = Application.OpenForms.OfType<T>().FirstOrDefault();
            if (existing != null)
            {
                existing.Activate();
                return;
            }

            var form = new T();
            form.Show();
        }
    }
}
