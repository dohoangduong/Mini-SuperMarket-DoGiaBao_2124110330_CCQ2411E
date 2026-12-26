using System.Drawing.Drawing2D;

namespace MiniSupermarket.WinForms
{
    partial class FormMainShell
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
            panelTopCommand = new Panel();
            pnlBrand = new Panel();
            pnlBrandBadge = new Panel();
            pnlBrandText = new Panel();
            lblBrandTitle = new Label();
            lblBrandSubtitle = new Label();
            flowTabs = new FlowLayoutPanel();
            pnlRightBar = new FlowLayoutPanel();
            pnlClockPill = new RoundedPanel();
            lblClockTime = new Label();
            lblClockDate = new Label();
            pnlStaffInfo = new Panel();
            lblStaffName = new Label();
            lblStaffRole = new Label();
            btnLang = new LanguageToggleButton();
            btnLogout = UiTheme.CreateSecondaryButton("Đăng xuất");
            panelMainContent = new Panel();

            btnPOS = new NavTabButton { Name = "btnPOS", IconGlyph = "\uE7BF", Text = "Bán hàng" };
            btnProduct = new NavTabButton { Name = "btnProduct", IconGlyph = "\uE7B8", Text = "Sản phẩm" };
            btnCategory = new NavTabButton { Name = "btnCategory", IconGlyph = "\uE8B7", Text = "Nhóm hàng" };
            btnCustomer = new NavTabButton { Name = "btnCustomer", IconGlyph = "\uE716", Text = "Khách hàng" };
            btnUserManage = new NavTabButton { Name = "btnUserManage", IconGlyph = "\uE77B", Text = "Nhân viên" };
            btnReports = new NavTabButton { Name = "btnReports", IconGlyph = "\uE9D2", Text = "Báo cáo" };

            panelTopCommand.SuspendLayout();
            pnlBrand.SuspendLayout();
            pnlBrandText.SuspendLayout();
            flowTabs.SuspendLayout();
            pnlRightBar.SuspendLayout();
            pnlClockPill.SuspendLayout();
            pnlStaffInfo.SuspendLayout();
            SuspendLayout();

            // Top Command Bar (Height = 68px, nền trắng, viền đáy #E5E7EB)
            panelTopCommand.BackColor = UiTheme.CardBg;
            panelTopCommand.Dock = DockStyle.Top;
            panelTopCommand.Height = 68;
            panelTopCommand.Padding = new Padding(16, 0, 16, 1);
            panelTopCommand.Paint += panelTopCommand_Paint;

            // Left: Bộ nhận diện thương hiệu (huy hiệu vector + SIÊU THỊ MINI / Bán lẻ & Kho hàng)
            pnlBrand.Dock = DockStyle.Left;
            pnlBrand.Width = 216;
            pnlBrand.Padding = new Padding(4, 12, 8, 12);
            pnlBrand.BackColor = UiTheme.CardBg;
            UiTheme.EnableDoubleBuffering(pnlBrand);

            pnlBrandBadge.Dock = DockStyle.Left;
            pnlBrandBadge.Width = 42;
            pnlBrandBadge.BackColor = UiTheme.CardBg;
            UiTheme.EnableDoubleBuffering(pnlBrandBadge);
            pnlBrandBadge.Paint += pnlBrandBadge_Paint;

            pnlBrandText.Dock = DockStyle.Fill;
            pnlBrandText.Padding = new Padding(10, 2, 0, 2);
            pnlBrandText.BackColor = UiTheme.CardBg;

            lblBrandTitle.Dock = DockStyle.Top;
            lblBrandTitle.Height = 20;
            lblBrandTitle.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold);
            lblBrandTitle.ForeColor = UiTheme.TextPrimary;
            lblBrandTitle.TextAlign = ContentAlignment.BottomLeft;
            lblBrandTitle.AutoEllipsis = true;
            lblBrandTitle.UseMnemonic = false;
            lblBrandTitle.Text = "SIÊU THỊ MINI";

            lblBrandSubtitle.Dock = DockStyle.Fill;
            lblBrandSubtitle.Font = new Font("Segoe UI", 8F, FontStyle.Regular);
            lblBrandSubtitle.ForeColor = UiTheme.TextSecondary;
            lblBrandSubtitle.TextAlign = ContentAlignment.TopLeft;
            lblBrandSubtitle.AutoEllipsis = true;
            lblBrandSubtitle.UseMnemonic = false;
            lblBrandSubtitle.Text = "Bán lẻ & Kho hàng";

            pnlBrandText.Controls.Add(lblBrandSubtitle);
            pnlBrandText.Controls.Add(lblBrandTitle);
            pnlBrand.Controls.Add(pnlBrandText);
            pnlBrand.Controls.Add(pnlBrandBadge);

            // Center: Horizontal Nav Tabs
            flowTabs.Dock = DockStyle.Fill;
            flowTabs.BackColor = UiTheme.CardBg;
            flowTabs.FlowDirection = FlowDirection.LeftToRight;
            flowTabs.WrapContents = false;
            flowTabs.Padding = new Padding(8, 0, 0, 0);
            foreach (var tab in new[] { btnPOS, btnProduct, btnCategory, btnCustomer, btnUserManage, btnReports })
            {
                tab.Height = 67;
                tab.Width = 98;
                tab.Margin = new Padding(2, 0, 2, 0);
                flowTabs.Controls.Add(tab);
            }

            btnPOS.Click += btnPOS_Click;
            btnProduct.Click += btnProduct_Click;
            btnCategory.Click += btnCategory_Click;
            btnCustomer.Click += btnCustomer_Click;
            btnUserManage.Click += btnUserManage_Click;
            btnReports.Click += btnReports_Click;

            // Right: Clock pill + Staff info + VI|EN + Logout
            pnlRightBar.Dock = DockStyle.Right;
            pnlRightBar.AutoSize = true;
            pnlRightBar.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            pnlRightBar.BackColor = UiTheme.CardBg;
            pnlRightBar.FlowDirection = FlowDirection.LeftToRight;
            pnlRightBar.WrapContents = false;
            pnlRightBar.Padding = new Padding(8, 12, 0, 12);

            // Clock Pill (#FFF4E6)
            pnlClockPill.CardColor = UiTheme.AccentSoft;
            pnlClockPill.BorderColor = Color.FromArgb(253, 230, 200);
            pnlClockPill.CornerRadius = 8;
            pnlClockPill.Size = new Size(76, 42);
            pnlClockPill.Margin = new Padding(0, 0, 12, 0);
            pnlClockPill.Padding = new Padding(6, 3, 6, 3);

            lblClockTime.Dock = DockStyle.Top;
            lblClockTime.Height = 20;
            lblClockTime.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            lblClockTime.ForeColor = UiTheme.AccentText;
            lblClockTime.TextAlign = ContentAlignment.MiddleCenter;
            lblClockTime.BackColor = Color.Transparent;

            lblClockDate.Dock = DockStyle.Fill;
            lblClockDate.Font = new Font("Segoe UI", 8F, FontStyle.Regular);
            lblClockDate.ForeColor = UiTheme.AccentText;
            lblClockDate.TextAlign = ContentAlignment.MiddleCenter;
            lblClockDate.BackColor = Color.Transparent;

            pnlClockPill.Controls.Add(lblClockDate);
            pnlClockPill.Controls.Add(lblClockTime);

            // Staff info
            pnlStaffInfo.BackColor = UiTheme.CardBg;
            pnlStaffInfo.Size = new Size(136, 42);
            pnlStaffInfo.Margin = new Padding(0, 0, 10, 0);

            lblStaffName.Dock = DockStyle.Top;
            lblStaffName.Height = 21;
            lblStaffName.Font = new Font("Segoe UI", 9.2F, FontStyle.Bold);
            lblStaffName.ForeColor = UiTheme.TextPrimary;
            lblStaffName.TextAlign = ContentAlignment.BottomRight;
            lblStaffName.AutoEllipsis = true;
            lblStaffName.UseMnemonic = false;

            lblStaffRole.Dock = DockStyle.Fill;
            lblStaffRole.Font = new Font("Segoe UI", 8.2F, FontStyle.Regular);
            lblStaffRole.ForeColor = UiTheme.TextSecondary;
            lblStaffRole.TextAlign = ContentAlignment.TopRight;
            lblStaffRole.AutoEllipsis = true;
            lblStaffRole.UseMnemonic = false;

            pnlStaffInfo.Controls.Add(lblStaffRole);
            pnlStaffInfo.Controls.Add(lblStaffName);

            // Language toggle
            btnLang.Margin = new Padding(0, 6, 10, 0);

            // Logout button
            btnLogout.Size = new Size(94, 34);
            btnLogout.Margin = new Padding(0, 4, 0, 0);
            btnLogout.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnLogout.TextColor = UiTheme.DangerText;
            btnLogout.BorderColor = Color.FromArgb(254, 202, 202);
            btnLogout.FillColor = UiTheme.DangerBg;
            btnLogout.HoverColor = Color.FromArgb(254, 226, 226);
            btnLogout.Click += btnLogout_Click;

            pnlRightBar.Controls.Add(pnlClockPill);
            pnlRightBar.Controls.Add(pnlStaffInfo);
            pnlRightBar.Controls.Add(btnLang);
            pnlRightBar.Controls.Add(btnLogout);

            // Z-order inside panelTopCommand: Fill -> Left -> Right
            panelTopCommand.Controls.Add(flowTabs);
            panelTopCommand.Controls.Add(pnlBrand);
            panelTopCommand.Controls.Add(pnlRightBar);

            // Workspace Main Content (DoubleBuffered chống nháy trắng khi chuyển tab)
            panelMainContent.BackColor = UiTheme.WorkspaceBg;
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.Padding = new Padding(16);
            panelMainContent.Name = "panelMainContent";
            UiTheme.EnableDoubleBuffering(panelMainContent);

            // FormMainShell
            AutoScaleMode = AutoScaleMode.Dpi;
            DoubleBuffered = true;
            BackColor = UiTheme.WorkspaceBg;
            ClientSize = new Size(1400, 760);
            MinimumSize = new Size(1260, 640);
            Controls.Add(panelMainContent);
            Controls.Add(panelTopCommand);
            Font = UiTheme.FontBody;
            Name = "FormMainShell";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Siêu thị Mini — Quản lý Bán lẻ";
            Load += FormMainShell_Load;

            pnlStaffInfo.ResumeLayout(false);
            pnlClockPill.ResumeLayout(false);
            pnlRightBar.ResumeLayout(false);
            pnlBrandText.ResumeLayout(false);
            pnlBrand.ResumeLayout(false);
            flowTabs.ResumeLayout(false);
            panelTopCommand.ResumeLayout(false);
            ResumeLayout(false);
        }

        private Panel panelTopCommand = null!;
        private Panel pnlBrand = null!;
        private Panel pnlBrandBadge = null!;
        private Panel pnlBrandText = null!;
        private Label lblBrandTitle = null!;
        private Label lblBrandSubtitle = null!;
        private FlowLayoutPanel flowTabs = null!;
        private FlowLayoutPanel pnlRightBar = null!;
        private RoundedPanel pnlClockPill = null!;
        private Label lblClockTime = null!;
        private Label lblClockDate = null!;
        private Panel pnlStaffInfo = null!;
        private Label lblStaffName = null!;
        private Label lblStaffRole = null!;
        private LanguageToggleButton btnLang = null!;
        private RoundedButton btnLogout = null!;
        private Panel panelMainContent = null!;

        private NavTabButton btnPOS = null!;
        private NavTabButton btnProduct = null!;
        private NavTabButton btnCategory = null!;
        private NavTabButton btnCustomer = null!;
        private NavTabButton btnUserManage = null!;
        private NavTabButton btnReports = null!;
    }
}
