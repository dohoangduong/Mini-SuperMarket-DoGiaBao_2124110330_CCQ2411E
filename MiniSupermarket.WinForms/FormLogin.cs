using System.Drawing.Drawing2D;

namespace MiniSupermarket.WinForms
{
    public partial class FormLogin : Form, ILocalizableForm
    {
        public FormLogin()
        {
            InitializeComponent();
            AppLanguage.LanguageChanged += OnLanguageChanged;
            FormClosed += (_, _) => AppLanguage.LanguageChanged -= OnLanguageChanged;
            ApplyLanguage();
        }

        private void OnLanguageChanged()
        {
            if (IsDisposed) return;
            ApplyLanguage();
        }

        public void ApplyLanguage()
        {
            Text = AppLanguage.T("login.window_title");
            lblHeading.Text = AppLanguage.T("login.heading");
            lblSubheading.Text = AppLanguage.T("login.subheading");
            lblUser.Text = AppLanguage.T("login.username");
            txtUser.PlaceholderText = AppLanguage.T("login.username_placeholder");
            lblPass.Text = AppLanguage.T("login.password");
            txtPass.PlaceholderText = AppLanguage.T("login.password_placeholder");
            btnLogin.Text = AppLanguage.T("login.submit");
            pnlLeft.Invalidate();
            btnLang.Invalidate();
        }

        private void pnlLeft_Paint(object? sender, PaintEventArgs e)
        {
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            int padX = 34;
            int y = 52;

            // Bộ nhận diện thương hiệu vector (huy hiệu mái hiên cửa hàng + tên thương hiệu)
            UiTheme.DrawBrandLockup(g, padX, y, 50, darkBackground: true);
            y += 74;

            // Mô tả gọn
            using (var tagFont = new Font("Segoe UI", 9.8F, FontStyle.Regular))
            {
                TextRenderer.DrawText(
                    g,
                    AppLanguage.T("app.tagline"),
                    tagFont,
                    new Rectangle(padX, y, pnlLeft.Width - padX * 2, 42),
                    Color.FromArgb(182, 192, 204),
                    TextFormatFlags.Left | TextFormatFlags.WordBreak | TextFormatFlags.NoPrefix);
            }
            y += 56;

            // Đường phân cách mảnh
            using (var sepPen = new Pen(Color.FromArgb(52, 60, 70), 1))
            {
                g.DrawLine(sepPen, padX, y, pnlLeft.Width - padX, y);
            }
            y += 28;

            // 3 gạch đầu dòng nghiệp vụ
            string[] bullets =
            {
                AppLanguage.T("login.bullet1"),
                AppLanguage.T("login.bullet2"),
                AppLanguage.T("login.bullet3")
            };

            using var bulletFont = new Font("Segoe UI", 9.8F, FontStyle.Regular);
            using var dotBrush = new SolidBrush(UiTheme.Accent);
            foreach (string text in bullets)
            {
                g.FillEllipse(dotBrush, padX, y + 8, 7, 7);
                TextRenderer.DrawText(
                    g,
                    text,
                    bulletFont,
                    new Rectangle(padX + 18, y, pnlLeft.Width - padX * 2 - 18, 28),
                    Color.FromArgb(229, 234, 240),
                    TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
                y += 36;
            }
        }

        private void Input_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnLogin.PerformClick();
            }
        }

        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            if (keyData == Keys.Enter && btnLogin.Enabled)
            {
                btnLogin.PerformClick();
                return true;
            }
            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Sự kiện khi người dùng bấm nút Đăng nhập
        private async void btnLogin_Click(object? sender, EventArgs e)
        {
            lblError.Text = string.Empty;
            string username = txtUser.Text.Trim();
            string password = txtPass.Text.Trim();

            if (string.IsNullOrEmpty(username) || string.IsNullOrEmpty(password))
            {
                lblError.Text = AppLanguage.T("err.missing_credentials");
                if (string.IsNullOrEmpty(username)) txtUser.Focus();
                else txtPass.Focus();
                return;
            }

            btnLogin.Enabled = false;
            btnLogin.Text = AppLanguage.T("login.signing_in");
            try
            {
                bool success = await ApiClientService.LoginAsync(username, password);
                if (success)
                {
                    DialogResult = DialogResult.OK;
                    Close();
                }
                else
                {
                    lblError.Text = string.IsNullOrWhiteSpace(ApiClientService.LastErrorMessage)
                        ? AppLanguage.T("err.invalid_credentials")
                        : ApiClientService.LastErrorMessage;
                    txtPass.Focus();
                    txtPass.SelectAll();
                }
            }
            catch
            {
                lblError.Text = AppLanguage.T("err.connection");
            }
            finally
            {
                btnLogin.Enabled = true;
                btnLogin.Text = AppLanguage.T("login.submit");
            }
        }
    }
}
