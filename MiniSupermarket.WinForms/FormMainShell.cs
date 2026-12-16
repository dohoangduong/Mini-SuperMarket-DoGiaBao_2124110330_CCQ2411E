namespace MiniSupermarket.WinForms
{
    // Khung điều phối Single-Form Shell: Sidebar + TopHeader + MainContent (nhúng động các Form con)
    public partial class FormMainShell : Form
    {
        private static readonly Color MenuNormal = Color.FromArgb(24, 30, 48);
        private static readonly Color MenuActive = Color.FromArgb(41, 100, 180);

        private Form? _activeForm;

        public bool IsLoggingOut { get; private set; }

        public FormMainShell()
        {
            InitializeComponent();
        }

        private void FormMainShell_Load(object? sender, EventArgs e)
        {
            lblUserInfo.Text = $"Nhân viên: {SessionManager.CurrentFullName} ({SessionManager.CurrentUsername}) | Vai trò: [{SessionManager.CurrentRole}]";
            lblUserInfo.Left = panelTopHeader.ClientSize.Width - lblUserInfo.Width - 20;

            string role = (SessionManager.CurrentRole ?? string.Empty).Trim().ToUpperInvariant();
            if (role != "ADMIN" && role != "CASHIER" && role != "WAREHOUSE")
            {
                MessageBox.Show($"Vai trò '{SessionManager.CurrentRole}' không được hỗ trợ trên hệ thống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                SessionManager.Clear();
                IsLoggingOut = true;
                Close();
                return;
            }

            ApplyRolePermissions(role);
            OpenDefaultScreenByRole(role);
        }

        // Ẩn/hiện nút Sidebar theo vai trò (FlowLayoutPanel tự dồn các nút còn lại lên đầu)
        private void ApplyRolePermissions(string role)
        {
            bool admin = role == "ADMIN";
            bool cashier = role == "CASHIER";
            bool warehouse = role == "WAREHOUSE";

            btnPOS.Visible = admin || cashier;
            btnCustomer.Visible = admin || cashier;
            btnCategory.Visible = admin || warehouse;
            btnProduct.Visible = admin || warehouse;
            btnReports.Visible = admin;
            btnUserManage.Visible = admin;
        }

        private void OpenDefaultScreenByRole(string role)
        {
            switch (role)
            {
                case "ADMIN":
                    OpenChildForm(new FormCategoryManagement(), "Quản lý Danh mục", btnCategory);
                    break;
                case "CASHIER":
                    OpenChildForm(new FormPOS(), "Bán hàng (POS)", btnPOS);
                    break;
                case "WAREHOUSE":
                    OpenChildForm(new FormProductManagement(), "Quản lý Sản phẩm", btnProduct);
                    break;
            }
        }

        private void OpenChildForm(Form childForm, string screenTitle, Button senderButton)
        {
            _activeForm?.Close();
            _activeForm?.Dispose();

            HighlightActiveButton(senderButton);

            _activeForm = childForm;
            childForm.TopLevel = false;
            childForm.FormBorderStyle = FormBorderStyle.None;
            childForm.Dock = DockStyle.Fill;

            panelMainContent.Controls.Clear();
            panelMainContent.Controls.Add(childForm);
            panelMainContent.Tag = childForm;

            lblTitle.Text = screenTitle;
            childForm.BringToFront();
            childForm.Show();
        }

        private void HighlightActiveButton(Button active)
        {
            foreach (var btn in new[] { btnPOS, btnCategory, btnProduct, btnCustomer, btnReports, btnUserManage })
            {
                btn.BackColor = btn == active ? MenuActive : MenuNormal;
            }
        }

        private void btnPOS_Click(object? sender, EventArgs e) =>
            OpenChildForm(new FormPOS(), "Bán hàng (POS)", btnPOS);

        private void btnCategory_Click(object? sender, EventArgs e) =>
            OpenChildForm(new FormCategoryManagement(), "Quản lý Danh mục", btnCategory);

        private void btnProduct_Click(object? sender, EventArgs e) =>
            OpenChildForm(new FormProductManagement(), "Quản lý Sản phẩm", btnProduct);

        private void btnCustomer_Click(object? sender, EventArgs e) =>
            OpenChildForm(new FormCustomerManagement(), "Quản lý Khách hàng", btnCustomer);

        private void btnUserManage_Click(object? sender, EventArgs e)
        {
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bạn không có quyền quản trị tài khoản!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(new FormUserManagement(), "Quản trị Tài khoản", btnUserManage);
        }

        // Bảo vệ phân quyền 2 lớp: kiểm tra lại Role ngay tại sự kiện click
        private void btnReports_Click(object? sender, EventArgs e)
        {
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            OpenChildForm(new FormQuickReport(), "Báo cáo Doanh thu", btnReports);
        }

        private void btnLogout_Click(object? sender, EventArgs e)
        {
            var confirm = MessageBox.Show("Bạn có chắc chắn muốn đăng xuất?", "Xác nhận đăng xuất", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm != DialogResult.Yes)
            {
                return;
            }

            _activeForm?.Close();
            _activeForm = null;
            SessionManager.Clear();
            IsLoggingOut = true;
            Close(); // Program.cs sẽ mở lại FormLogin
        }
    }
}
