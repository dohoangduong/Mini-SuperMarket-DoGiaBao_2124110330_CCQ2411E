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

        private static Button CreateMenuButton(string name, string text)
        {
            var btn = new Button
            {
                Name = name,
                Text = text,
                FlatStyle = FlatStyle.Flat,
                Height = 45,
                Width = 230,
                Margin = new Padding(0),
                ForeColor = Color.White,
                BackColor = Color.FromArgb(24, 30, 48),
                Font = new Font("Segoe UI", 10.5F),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(14, 0, 0, 0),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false
            };
            btn.FlatAppearance.BorderSize = 0;
            return btn;
        }

        private void InitializeComponent()
        {
            panelMainContent = new Panel();
            panelTopHeader = new Panel();
            lblTitle = new Label();
            lblUserInfo = new Label();
            panelSidebar = new Panel();
            flowMenu = new FlowLayoutPanel();
            lblLogo = new Label();
            panelUserFooter = new Panel();
            btnLogout = new Button();
            btnPOS = CreateMenuButton("btnPOS", "🛒  Bán hàng (POS)");
            btnCategory = CreateMenuButton("btnCategory", "📁  Quản lý Danh mục");
            btnProduct = CreateMenuButton("btnProduct", "📦  Quản lý Sản phẩm");
            btnCustomer = CreateMenuButton("btnCustomer", "👥  Quản lý Khách hàng");
            btnReports = CreateMenuButton("btnReports", "📊  Báo cáo Doanh thu");
            btnUserManage = CreateMenuButton("btnUserManage", "🛡  Quản trị Tài khoản");

            panelTopHeader.SuspendLayout();
            panelSidebar.SuspendLayout();
            panelUserFooter.SuspendLayout();
            flowMenu.SuspendLayout();
            SuspendLayout();

            // panelMainContent
            panelMainContent.BackColor = Color.FromArgb(244, 245, 247);
            panelMainContent.Dock = DockStyle.Fill;
            panelMainContent.Name = "panelMainContent";
            panelMainContent.TabIndex = 0;

            // panelTopHeader
            panelTopHeader.BackColor = Color.White;
            panelTopHeader.Controls.Add(lblTitle);
            panelTopHeader.Controls.Add(lblUserInfo);
            panelTopHeader.Dock = DockStyle.Top;
            panelTopHeader.Height = 60;
            panelTopHeader.Name = "panelTopHeader";
            panelTopHeader.TabIndex = 1;

            // lblTitle
            lblTitle.AutoSize = true;
            lblTitle.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblTitle.ForeColor = Color.FromArgb(30, 41, 59);
            lblTitle.Location = new Point(20, 15);
            lblTitle.Name = "lblTitle";
            lblTitle.Text = "Trang chủ";

            // lblUserInfo
            lblUserInfo.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            lblUserInfo.AutoSize = true;
            lblUserInfo.Font = new Font("Segoe UI", 10F);
            lblUserInfo.ForeColor = Color.FromArgb(71, 85, 105);
            lblUserInfo.Location = new Point(700, 20);
            lblUserInfo.Name = "lblUserInfo";
            lblUserInfo.Text = "Nhân viên:";

            // panelSidebar
            panelSidebar.BackColor = Color.FromArgb(24, 30, 48);
            panelSidebar.Controls.Add(flowMenu);
            panelSidebar.Controls.Add(lblLogo);
            panelSidebar.Controls.Add(panelUserFooter);
            panelSidebar.Dock = DockStyle.Left;
            panelSidebar.Name = "panelSidebar";
            panelSidebar.Width = 230;
            panelSidebar.TabIndex = 2;

            // lblLogo
            lblLogo.BackColor = Color.FromArgb(24, 30, 48);
            lblLogo.Dock = DockStyle.Top;
            lblLogo.Font = new Font("Segoe UI", 14F, FontStyle.Bold);
            lblLogo.ForeColor = Color.White;
            lblLogo.Height = 60;
            lblLogo.Name = "lblLogo";
            lblLogo.Text = "🛒 MiniMart POS";
            lblLogo.TextAlign = ContentAlignment.MiddleCenter;

            // flowMenu: các nút bị ẩn (Visible = false) tự động được dồn lên đầu
            flowMenu.BackColor = Color.FromArgb(24, 30, 48);
            flowMenu.Controls.Add(btnPOS);
            flowMenu.Controls.Add(btnCategory);
            flowMenu.Controls.Add(btnProduct);
            flowMenu.Controls.Add(btnCustomer);
            flowMenu.Controls.Add(btnReports);
            flowMenu.Controls.Add(btnUserManage);
            flowMenu.Dock = DockStyle.Fill;
            flowMenu.FlowDirection = FlowDirection.TopDown;
            flowMenu.Name = "flowMenu";
            flowMenu.WrapContents = false;

            // panelUserFooter
            panelUserFooter.BackColor = Color.FromArgb(24, 30, 48);
            panelUserFooter.Controls.Add(btnLogout);
            panelUserFooter.Dock = DockStyle.Bottom;
            panelUserFooter.Height = 60;
            panelUserFooter.Name = "panelUserFooter";

            // btnLogout
            btnLogout.BackColor = Color.FromArgb(185, 28, 28);
            btnLogout.Cursor = Cursors.Hand;
            btnLogout.Dock = DockStyle.Fill;
            btnLogout.FlatAppearance.BorderSize = 0;
            btnLogout.FlatStyle = FlatStyle.Flat;
            btnLogout.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLogout.ForeColor = Color.White;
            btnLogout.Name = "btnLogout";
            btnLogout.Text = "🚪 Đăng xuất";
            btnLogout.UseVisualStyleBackColor = false;
            btnLogout.Click += btnLogout_Click;

            btnPOS.Click += btnPOS_Click;
            btnCategory.Click += btnCategory_Click;
            btnProduct.Click += btnProduct_Click;
            btnCustomer.Click += btnCustomer_Click;
            btnReports.Click += btnReports_Click;
            btnUserManage.Click += btnUserManage_Click;

            // FormMainShell - Z-Order: Fill -> Top -> Left
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 720);
            Controls.Add(panelMainContent);
            Controls.Add(panelTopHeader);
            Controls.Add(panelSidebar);
            MinimumSize = new Size(1024, 600);
            Name = "FormMainShell";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Hệ thống Quản lý Bán lẻ & Tồn kho Siêu thị Mini";
            Load += FormMainShell_Load;

            flowMenu.ResumeLayout(false);
            panelUserFooter.ResumeLayout(false);
            panelSidebar.ResumeLayout(false);
            panelTopHeader.ResumeLayout(false);
            panelTopHeader.PerformLayout();
            ResumeLayout(false);
        }

        private Panel panelMainContent = null!;
        private Panel panelTopHeader = null!;
        private Label lblTitle = null!;
        private Label lblUserInfo = null!;
        private Panel panelSidebar = null!;
        private FlowLayoutPanel flowMenu = null!;
        private Label lblLogo = null!;
        private Panel panelUserFooter = null!;
        private Button btnLogout = null!;
        private Button btnPOS = null!;
        private Button btnCategory = null!;
        private Button btnProduct = null!;
        private Button btnCustomer = null!;
        private Button btnReports = null!;
        private Button btnUserManage = null!;
    }
}
