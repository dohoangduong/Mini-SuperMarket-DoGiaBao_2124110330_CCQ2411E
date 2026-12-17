using System.Reflection;

namespace MiniSupermarket.WinForms
{
    public enum OfficeTab
    {
        None,
        Home,
        Categories,
        Customers,
        Users
    }

    // Thanh Menu phẳng kiểu Microsoft Office (cao 36px, nền trắng, viền dưới 1px, vạch tím 3px cho tab đang mở)
    public sealed class OfficeMenuBar : Panel
    {
        private readonly FlowLayoutPanel _flow;
        private readonly Button? _btnHome;
        private readonly Button? _btnCategories;
        private readonly Button? _btnCustomers;
        private readonly Button? _btnUsers;
        private readonly Button _btnLanguage;
        private readonly ContextMenuStrip _langMenu;
        private readonly ToolStripMenuItem _miEnglish;
        private readonly ToolStripMenuItem _miVietnamese;
        private readonly OfficeTab _activeTab;
        private readonly bool _showNavTabs;

        public OfficeMenuBar(OfficeTab activeTab, bool showNavTabs = true)
        {
            _activeTab = activeTab;
            _showNavTabs = showNavTabs;

            BackColor = Color.White;
            Dock = DockStyle.Fill;
            Height = 36;
            Margin = new Padding(0);
            Padding = new Padding(14, 0, 14, 0);

            _flow = new FlowLayoutPanel
            {
                Dock = DockStyle.Fill,
                BackColor = Color.White,
                FlowDirection = FlowDirection.LeftToRight,
                WrapContents = false,
                Margin = new Padding(0),
                Padding = new Padding(0)
            };

            if (_showNavTabs)
            {
                _btnHome = CreateTabButton(OfficeTab.Home);
                _btnHome.Click += (_, _) => NavigateHome();

                _btnCategories = CreateTabButton(OfficeTab.Categories);
                _btnCategories.Click += (_, _) => OpenOrActivate<FormCategoryManagement>();

                _btnCustomers = CreateTabButton(OfficeTab.Customers);
                _btnCustomers.Click += (_, _) => OpenOrActivate<FormCustomerManagement>();

                _btnUsers = CreateTabButton(OfficeTab.Users);
                _btnUsers.Click += (_, _) => OpenOrActivate<FormUserManagement>();

                _flow.Controls.Add(_btnHome);
                _flow.Controls.Add(_btnCategories);
                _flow.Controls.Add(_btnCustomers);
                _flow.Controls.Add(_btnUsers);
            }

            _langMenu = new ContextMenuStrip
            {
                Font = UiTheme.FontBody,
                ShowImageMargin = false
            };

            _miEnglish = new ToolStripMenuItem("English");
            _miEnglish.Click += (_, _) => AppLanguage.Set(UiLang.English);

            _miVietnamese = new ToolStripMenuItem("Tiếng Việt");
            _miVietnamese.Click += (_, _) => AppLanguage.Set(UiLang.Vietnamese);

            _langMenu.Items.Add(_miEnglish);
            _langMenu.Items.Add(_miVietnamese);

            _btnLanguage = CreateTabButton(OfficeTab.None);
            _btnLanguage.Click += (_, _) =>
            {
                UpdateLanguageChecks();
                _langMenu.Show(_btnLanguage, new Point(0, _btnLanguage.Height));
            };
            _flow.Controls.Add(_btnLanguage);

            Controls.Add(_flow);

            Paint += (_, e) =>
            {
                using var pen = new Pen(UiTheme.CardBorder, 1);
                e.Graphics.DrawLine(pen, 0, Height - 1, Width, Height - 1);
            };
            Resize += (_, _) => Invalidate();

            RefreshLocalization();
        }

        public void ApplyRoleState()
        {
            if (_btnUsers == null) return;

            bool isAdmin = string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase);
            if (!isAdmin)
            {
                _btnUsers.Enabled = false;
                _btnUsers.ForeColor = UiTheme.DisabledText;
                _btnUsers.FlatAppearance.MouseOverBackColor = Color.White;
                _btnUsers.FlatAppearance.MouseDownBackColor = Color.White;
            }
            else
            {
                _btnUsers.Enabled = true;
                _btnUsers.ForeColor = _activeTab == OfficeTab.Users ? UiTheme.BrandPurple : UiTheme.TextSecondary;
                _btnUsers.FlatAppearance.MouseOverBackColor = UiTheme.SoftPurpleBg;
                _btnUsers.FlatAppearance.MouseDownBackColor = UiTheme.SoftPurpleHover;
            }
        }

        public void RefreshLocalization()
        {
            if (_btnHome != null) _btnHome.Text = AppLanguage.T("Home", "Trang đầu");
            if (_btnCategories != null) _btnCategories.Text = AppLanguage.T("Categories", "Nhóm hàng");
            if (_btnCustomers != null) _btnCustomers.Text = AppLanguage.T("Customers", "Khách hàng");
            if (_btnUsers != null) _btnUsers.Text = AppLanguage.T("Users", "Nhân viên");
            _btnLanguage.Text = AppLanguage.T("Language ▾", "Ngôn ngữ ▾");
            UpdateLanguageChecks();
        }

        private void UpdateLanguageChecks()
        {
            _miEnglish.Text = AppLanguage.Current == UiLang.English ? "✓  English" : "    English";
            _miVietnamese.Text = AppLanguage.Current == UiLang.Vietnamese ? "✓  Tiếng Việt" : "    Tiếng Việt";
        }

        private Button CreateTabButton(OfficeTab tab)
        {
            bool isActive = tab != OfficeTab.None && tab == _activeTab;
            var btn = new Button
            {
                AutoSize = true,
                AutoSizeMode = AutoSizeMode.GrowAndShrink,
                Height = 35,
                MinimumSize = new Size(0, 35),
                FlatStyle = FlatStyle.Flat,
                BackColor = Color.White,
                ForeColor = isActive ? UiTheme.BrandPurple : UiTheme.TextSecondary,
                Font = isActive ? new Font("Segoe UI", 9.5F, FontStyle.Bold) : UiTheme.FontBody,
                Padding = new Padding(10, 0, 10, 0),
                Margin = new Padding(0, 0, 4, 0),
                Cursor = Cursors.Hand,
                UseVisualStyleBackColor = false,
                UseMnemonic = false
            };
            btn.FlatAppearance.BorderSize = 0;
            btn.FlatAppearance.MouseOverBackColor = UiTheme.SoftPurpleBg;
            btn.FlatAppearance.MouseDownBackColor = UiTheme.SoftPurpleHover;

            if (isActive)
            {
                btn.Paint += (s, e) =>
                {
                    if (s is not Control c) return;
                    using var brush = new SolidBrush(UiTheme.PrimaryPurple);
                    e.Graphics.FillRectangle(brush, 6, c.Height - 3, c.Width - 12, 3);
                };
            }

            return btn;
        }

        private static void NavigateHome()
        {
            var main = Application.OpenForms.OfType<FormMain>().FirstOrDefault();
            if (main != null)
            {
                main.Activate();
            }
        }

        private static void OpenOrActivate<T>() where T : Form, new()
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

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                _langMenu.Dispose();
            }
            base.Dispose(disposing);
        }
    }

    // Hệ thống giao diện dùng chung theo tông Tím văn phòng hiện đại (Unified Office Purple)
    public static class UiTheme
    {
        // Bảng màu Tím văn phòng đồng nhất
        public static readonly Color BrandPurple = Color.FromArgb(91, 33, 182);        // #5B21B6
        public static readonly Color PrimaryPurple = Color.FromArgb(109, 40, 217);     // #6D28D9
        public static readonly Color PrimaryPurpleHover = Color.FromArgb(91, 33, 182); // #5B21B6
        public static readonly Color DeepPurple = Color.FromArgb(76, 29, 149);         // #4C1D95
        public static readonly Color DarkestPurple = Color.FromArgb(59, 7, 100);       // #3B0764

        public static readonly Color SoftPurpleBg = Color.FromArgb(237, 233, 254);     // #EDE9FE
        public static readonly Color SoftPurpleHover = Color.FromArgb(221, 214, 254);  // #DDD6FE
        public static readonly Color SoftPurpleBorder = Color.FromArgb(196, 181, 253); // #C4B5FD
        public static readonly Color GridAltRow = Color.FromArgb(250, 245, 255);       // #FAF5FF
        public static readonly Color GridSelectText = Color.FromArgb(46, 16, 101);     // #2E1065

        public static readonly Color FormBackground = Color.FromArgb(248, 250, 252);   // #F8FAFC
        public static readonly Color CardBackground = Color.White;                     // #FFFFFF
        public static readonly Color CardBorder = Color.FromArgb(226, 232, 240);       // #E2E8F0

        public static readonly Color TextPrimary = Color.FromArgb(15, 23, 42);         // #0F172A
        public static readonly Color TextSecondary = Color.FromArgb(51, 65, 85);       // #334155
        public static readonly Color TextMuted = Color.FromArgb(100, 116, 139);        // #64748B

        public static readonly Color DangerSoftBg = Color.FromArgb(254, 242, 242);     // #FEF2F2
        public static readonly Color DangerSoftHover = Color.FromArgb(254, 226, 226);  // #FEE2E2
        public static readonly Color DangerBorder = Color.FromArgb(254, 202, 202);     // #FECACA
        public static readonly Color DangerText = Color.FromArgb(220, 38, 38);         // #DC2626

        public static readonly Color NeutralHover = Color.FromArgb(248, 250, 252);     // #F8FAFC
        public static readonly Color NeutralBorder = Color.FromArgb(203, 213, 225);    // #CBD5E1

        public static readonly Color DisabledBg = Color.FromArgb(241, 245, 249);       // #F1F5F9
        public static readonly Color DisabledText = Color.FromArgb(148, 163, 184);     // #94A3B8
        public static readonly Color DisabledBorder = Color.FromArgb(226, 232, 240);   // #E2E8F0

        public static readonly Font FontHeader = new("Segoe UI", 13F, FontStyle.Bold);
        public static readonly Font FontSection = new("Segoe UI", 10.5F, FontStyle.Bold);
        public static readonly Font FontLabel = new("Segoe UI", 9.5F, FontStyle.Bold);
        public static readonly Font FontBody = new("Segoe UI", 9.5F, FontStyle.Regular);
        public static readonly Font FontInput = new("Segoe UI", 10F, FontStyle.Regular);
        public static readonly Font FontButton = new("Segoe UI", 9.5F, FontStyle.Bold);

        public static string FormatRoleDisplay(string? role) => AppLanguage.FormatRole(role);

        // Tắt UseMnemonic cho toàn bộ Label để ký tự '&' không bị biến thành gạch chân
        public static void DisableMnemonics(Control root)
        {
            if (root is Label lbl)
            {
                lbl.UseMnemonic = false;
            }

            foreach (Control child in root.Controls)
            {
                DisableMnemonics(child);
            }
        }

        // Định dạng Panel dạng Card phẳng nền trắng viền mảnh 1px #E2E8F0
        public static void StyleCard(Panel panel, int padding = 16)
        {
            panel.BackColor = CardBackground;
            panel.BorderStyle = BorderStyle.None;
            panel.Padding = new Padding(padding);
            panel.Paint -= CardPanel_Paint;
            panel.Paint += CardPanel_Paint;
            panel.Resize -= CardPanel_Resize;
            panel.Resize += CardPanel_Resize;
        }

        private static void CardPanel_Paint(object? sender, PaintEventArgs e)
        {
            if (sender is not Control ctrl) return;
            using var pen = new Pen(CardBorder, 1);
            e.Graphics.DrawRectangle(pen, 0, 0, ctrl.Width - 1, ctrl.Height - 1);
        }

        private static void CardPanel_Resize(object? sender, EventArgs e)
        {
            if (sender is Control ctrl) ctrl.Invalidate();
        }

        public static void StylePrimaryButton(Button btn)
        {
            ConfigureFlatButton(btn, PrimaryPurple, PrimaryPurpleHover, Color.White, 0, Color.Transparent);
        }

        public static void StyleSecondaryButton(Button btn)
        {
            ConfigureFlatButton(btn, SoftPurpleBg, SoftPurpleHover, DeepPurple, 1, SoftPurpleBorder);
        }

        public static void StyleNeutralButton(Button btn)
        {
            ConfigureFlatButton(btn, Color.White, NeutralHover, TextSecondary, 1, NeutralBorder);
        }

        public static void StyleDangerButton(Button btn)
        {
            ConfigureFlatButton(btn, DangerSoftBg, DangerSoftHover, DangerText, 1, DangerBorder);
        }

        public static void StyleHeaderLogoutButton(Button btn)
        {
            ConfigureFlatButton(btn, DeepPurple, DarkestPurple, Color.White, 1, SoftPurpleBorder);
        }

        public static void ApplyDisabledStyle(Button btn)
        {
            btn.Enabled = false;
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = DisabledBg;
            btn.ForeColor = DisabledText;
            btn.FlatAppearance.BorderSize = 1;
            btn.FlatAppearance.BorderColor = DisabledBorder;
            btn.FlatAppearance.MouseOverBackColor = DisabledBg;
            btn.FlatAppearance.MouseDownBackColor = DisabledBg;
            btn.UseVisualStyleBackColor = false;
        }

        public static void StyleRoleBadge(Label lbl)
        {
            lbl.AutoSize = true;
            lbl.UseMnemonic = false;
            lbl.BackColor = SoftPurpleBg;
            lbl.ForeColor = DeepPurple;
            lbl.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lbl.Padding = new Padding(10, 4, 10, 4);
            lbl.TextAlign = ContentAlignment.MiddleCenter;
        }

        public static void StyleGrid(DataGridView dgv)
        {
            typeof(DataGridView)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(dgv, true, null);

            dgv.BorderStyle = BorderStyle.None;
            dgv.BackgroundColor = CardBackground;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.GridColor = CardBorder;
            dgv.RowHeadersVisible = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.MultiSelect = false;
            dgv.ReadOnly = true;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgv.EnableHeadersVisualStyles = false;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            dgv.ColumnHeadersHeight = 40;
            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersDefaultCellStyle.BackColor = DeepPurple;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = DeepPurple;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = Color.White;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);

            dgv.RowTemplate.Height = 36;
            dgv.DefaultCellStyle.BackColor = CardBackground;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.Font = FontBody;
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgv.DefaultCellStyle.SelectionBackColor = SoftPurpleBg;
            dgv.DefaultCellStyle.SelectionForeColor = GridSelectText;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = GridAltRow;
            dgv.AlternatingRowsDefaultCellStyle.ForeColor = TextPrimary;
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = SoftPurpleBg;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = GridSelectText;
        }

        // Đệ quy gắn sự kiện chuột lên mọi container để hiện icon Denied (Cursors.No) khi rê vào nút bị khóa
        public static void AttachDeniedCursor(Control root)
        {
            DisableMnemonics(root);
            AttachDeniedCursorRecursive(root);
        }

        private static void AttachDeniedCursorRecursive(Control container)
        {
            container.MouseMove -= Container_DeniedCursorMouseMove;
            container.MouseMove += Container_DeniedCursorMouseMove;
            container.MouseLeave -= Container_DeniedCursorMouseLeave;
            container.MouseLeave += Container_DeniedCursorMouseLeave;

            foreach (Control child in container.Controls)
            {
                if (child.HasChildren)
                {
                    AttachDeniedCursorRecursive(child);
                }
            }
        }

        private static void Container_DeniedCursorMouseMove(object? sender, MouseEventArgs e)
        {
            if (sender is not Control container) return;
            var child = container.GetChildAtPoint(e.Location, GetChildAtPointSkip.Invisible);
            container.Cursor = (child != null && !child.Enabled) ? Cursors.No : Cursors.Default;
        }

        private static void Container_DeniedCursorMouseLeave(object? sender, EventArgs e)
        {
            if (sender is Control container)
            {
                container.Cursor = Cursors.Default;
            }
        }

        private static void ConfigureFlatButton(Button btn, Color bg, Color hover, Color fg, int borderSize, Color borderColor)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.BackColor = bg;
            btn.ForeColor = fg;
            btn.Font = FontButton;
            btn.Height = 36;
            btn.Cursor = Cursors.Hand;
            btn.UseMnemonic = false;
            btn.FlatAppearance.BorderSize = borderSize;
            if (borderSize > 0)
            {
                btn.FlatAppearance.BorderColor = borderColor;
            }
            btn.FlatAppearance.MouseOverBackColor = hover;
            btn.FlatAppearance.MouseDownBackColor = hover;
            btn.UseVisualStyleBackColor = false;
        }
    }
}
