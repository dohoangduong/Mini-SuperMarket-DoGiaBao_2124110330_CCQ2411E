namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form
    {
        public FormLogin()
        {
            InitializeComponent();
            ApplyLanguage();
            AppLanguage.LanguageChanged += ApplyLanguage;
            FormClosed += (_, _) => AppLanguage.LanguageChanged -= ApplyLanguage;
            UiTheme.AttachDeniedCursor(this);
        }

        private void ApplyLanguage()
        {
            menuBar.RefreshLocalization();
            Text = AppLanguage.T("Sign In - Mini Supermarket", "Đăng nhập - Siêu Thị Mini");
            lblBrandName.Text = AppLanguage.T("MINI SUPERMARKET", "SIÊU THỊ MINI");
            lblTitle.Text = AppLanguage.T("Sign In", "Đăng nhập");
            lblUser.Text = AppLanguage.T("Username", "Tên đăng nhập");
            txtUser.PlaceholderText = AppLanguage.T("Username", "Tên đăng nhập");
            lblPass.Text = AppLanguage.T("Password", "Mật khẩu");
            txtPass.PlaceholderText = AppLanguage.T("Password", "Mật khẩu");
            btnLogin.Text = AppLanguage.T("Sign In", "Đăng nhập");
        }

        // Sự kiện khi người dùng bấm nút Đăng nhập hệ thống
        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ tài khoản và mật khẩu!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                bool success = await ApiClientService.LoginAsync(username, password);
                if (success)
                {
                    MessageBox.Show($"Đăng nhập thành công với vai trò: {UiTheme.FormatRoleDisplay(SessionManager.CurrentRole)}", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);

                    Hide();
                    using var mainForm = new FormMain();
                    mainForm.ShowDialog();

                    if (mainForm.IsLoggingOut)
                    {
                        txtPass.Text = string.Empty;
                        Show();
                        txtUser.Focus();
                    }
                    else
                    {
                        Close();
                    }
                }
                else
                {
                    MessageBox.Show(ApiClientService.LastErrorMessage, "Đăng nhập thất bại", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối đến Server: " + ex.Message, "Lỗi hệ thống", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
