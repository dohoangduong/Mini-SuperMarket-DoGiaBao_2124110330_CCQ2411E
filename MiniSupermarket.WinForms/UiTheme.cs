using System.Drawing.Drawing2D;
using System.Reflection;

namespace MiniSupermarket.WinForms
{
    // Hệ thống thiết kế Warm Commercial Retail UI (Flat Solid, High-DPI, AntiAlias GDI+)
    public static class UiTheme
    {
        // Surfaces & Borders
        public static readonly Color WorkspaceBg = Color.FromArgb(246, 247, 249);     // #F6F7F9
        public static readonly Color CardBg = Color.White;                            // #FFFFFF
        public static readonly Color BorderColor = Color.FromArgb(229, 231, 235);     // #E5E7EB
        public static readonly Color InputBorder = Color.FromArgb(209, 213, 219);     // #D1D5DB
        public static readonly Color GridLineColor = Color.FromArgb(241, 245, 249);   // #F1F5F9
        public static readonly Color HeaderBg = Color.FromArgb(248, 250, 252);        // #F8FAFC
        public static readonly Color ReadOnlyBg = Color.FromArgb(243, 244, 246);      // #F3F4F6
        public static readonly Color CharcoalBg = Color.FromArgb(30, 36, 43);         // #1E242B

        // Brand Warm Amber
        public static readonly Color Accent = Color.FromArgb(234, 140, 45);           // #EA8C2D
        public static readonly Color AccentHover = Color.FromArgb(217, 119, 6);       // #D97706
        public static readonly Color AccentSoft = Color.FromArgb(255, 244, 230);      // #FFF4E6
        public static readonly Color AccentText = Color.FromArgb(180, 83, 9);         // #B45309

        // Typography
        public static readonly Color TextPrimary = Color.FromArgb(31, 41, 55);        // #1F2937
        public static readonly Color TextSecondary = Color.FromArgb(107, 114, 128);   // #6B7280
        public static readonly Color TextHeader = Color.FromArgb(71, 85, 105);        // #475569
        public static readonly Color TextMuted = Color.FromArgb(156, 163, 175);       // #9CA3AF

        // Semantic Flat Colors
        public static readonly Color InfoText = Color.FromArgb(37, 99, 235);          // #2563EB
        public static readonly Color InfoBg = Color.FromArgb(239, 246, 255);          // #EFF6FF
        public static readonly Color SuccessText = Color.FromArgb(21, 128, 61);       // #15803D
        public static readonly Color SuccessBg = Color.FromArgb(240, 253, 244);       // #F0FDF4
        public static readonly Color DangerText = Color.FromArgb(220, 38, 38);        // #DC2626
        public static readonly Color DangerBg = Color.FromArgb(254, 242, 242);        // #FEF2F2

        // Fonts
        public static Font FontTitle => new("Segoe UI", 14.5F, FontStyle.Bold);
        public static Font FontSection => new("Segoe UI", 11F, FontStyle.Bold);
        public static Font FontLabel => new("Segoe UI", 9.5F, FontStyle.Bold);
        public static Font FontBody => new("Segoe UI", 9.5F, FontStyle.Regular);
        public static Font FontInput => new("Segoe UI", 10F, FontStyle.Regular);
        public static Font FontSmall => new("Segoe UI", 8.5F, FontStyle.Regular);
        public static Font FontButton => new("Segoe UI", 9.5F, FontStyle.Bold);

        public static GraphicsPath CreateRoundedRectPath(Rectangle bounds, int radius)
        {
            var path = new GraphicsPath();
            if (radius <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            int d = Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height));
            if (d <= 0)
            {
                path.AddRectangle(bounds);
                return path;
            }

            path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
            path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
            path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
            path.CloseFigure();
            return path;
        }

        // Vẽ huy hiệu biểu tượng siêu thị (mái hiên & giỏ hàng nét vector mảnh #EA8C2D trên nền #FFF4E6)
        public static void DrawStoreBadge(Graphics g, Rectangle rect, int radius = 10)
        {
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            using var path = CreateRoundedRectPath(rect, radius);
            using var fill = new SolidBrush(AccentSoft);
            using var border = new Pen(Accent, 1.5F);
            g.FillPath(fill, path);
            g.DrawPath(border, path);

            // Vẽ biểu tượng mái hiên cửa hàng + giỏ hàng tối giản bằng nét vector mảnh
            float s = rect.Width;
            float ox = rect.X;
            float oy = rect.Y;

            using var pen = new Pen(Accent, Math.Max(1.6F, s * 0.042F))
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };

            // Mái hiên cửa hàng (hình thang gọn phía trên)
            var awning = new PointF[]
            {
                new(ox + s * 0.24F, oy + s * 0.28F),
                new(ox + s * 0.76F, oy + s * 0.28F),
                new(ox + s * 0.82F, oy + s * 0.44F),
                new(ox + s * 0.18F, oy + s * 0.44F)
            };
            g.DrawPolygon(pen, awning);

            // Đường sóng mái hiên
            g.DrawLine(pen, ox + s * 0.40F, oy + s * 0.28F, ox + s * 0.38F, oy + s * 0.44F);
            g.DrawLine(pen, ox + s * 0.60F, oy + s * 0.28F, ox + s * 0.62F, oy + s * 0.44F);

            // Thân cửa hàng / quầy hàng phía dưới
            g.DrawLine(pen, ox + s * 0.25F, oy + s * 0.44F, ox + s * 0.25F, oy + s * 0.74F);
            g.DrawLine(pen, ox + s * 0.75F, oy + s * 0.44F, ox + s * 0.75F, oy + s * 0.74F);
            g.DrawLine(pen, ox + s * 0.20F, oy + s * 0.74F, ox + s * 0.80F, oy + s * 0.74F);

            // Cửa ra vào gọn ở giữa
            g.DrawRectangle(pen, ox + s * 0.43F, oy + s * 0.56F, s * 0.14F, s * 0.18F);
        }

        // Vẽ trọn bộ nhận diện: Huy hiệu vector + SIÊU THỊ MINI / Bán lẻ & Kho hàng
        public static void DrawBrandLockup(Graphics g, int x, int y, int badgeSize, bool darkBackground, int maxWidth = 0)
        {
            DrawStoreBadge(g, new Rectangle(x, y, badgeSize, badgeSize), Math.Max(8, badgeSize / 4));

            int textX = x + badgeSize + 10;
            int textWidth = maxWidth > 0 ? Math.Max(60, maxWidth - textX - 4) : 220;
            Color titleColor = darkBackground ? Color.White : TextPrimary;
            Color subColor = darkBackground ? Color.FromArgb(182, 192, 204) : TextSecondary;

            float titleSize = badgeSize >= 46 ? 12.5F : 10F;
            float subSize = badgeSize >= 46 ? 8.8F : 7.8F;

            using var titleFont = new Font("Segoe UI", titleSize, FontStyle.Bold);
            using var subFont = new Font("Segoe UI", subSize, FontStyle.Regular);

            int halfH = badgeSize / 2;
            TextRenderer.DrawText(
                g,
                AppLanguage.T("app.brand"),
                titleFont,
                new Rectangle(textX, y, textWidth, halfH + 3),
                titleColor,
                TextFormatFlags.Left | TextFormatFlags.Bottom | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            TextRenderer.DrawText(
                g,
                AppLanguage.T("app.short_tagline"),
                subFont,
                new Rectangle(textX, y + halfH + 1, textWidth, halfH),
                subColor,
                TextFormatFlags.Left | TextFormatFlags.Top | TextFormatFlags.NoPadding | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }

        public static void EnableDoubleBuffering(Control control)
        {
            typeof(Control)
                .GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic)
                ?.SetValue(control, true, null);
        }

        // Chuẩn hóa toàn bộ DataGridView theo Warm Commercial Retail UI
        public static void StyleDataGridView(DataGridView dgv)
        {
            EnableDoubleBuffering(dgv);

            dgv.BackgroundColor = CardBg;
            dgv.BorderStyle = BorderStyle.None;
            dgv.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgv.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.Single;
            dgv.GridColor = GridLineColor;
            dgv.EnableHeadersVisualStyles = false;
            dgv.RowHeadersVisible = false;
            dgv.AllowUserToAddRows = false;
            dgv.AllowUserToDeleteRows = false;
            dgv.AllowUserToResizeRows = false;
            dgv.MultiSelect = false;
            dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            float dpiScale = dgv.DeviceDpi > 0 ? dgv.DeviceDpi / 96F : 1F;

            dgv.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgv.ColumnHeadersHeight = Math.Max(42, (int)Math.Ceiling(42 * dpiScale));
            dgv.ColumnHeadersDefaultCellStyle.BackColor = HeaderBg;
            dgv.ColumnHeadersDefaultCellStyle.ForeColor = TextHeader;
            dgv.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            dgv.ColumnHeadersDefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgv.ColumnHeadersDefaultCellStyle.SelectionBackColor = HeaderBg;
            dgv.ColumnHeadersDefaultCellStyle.SelectionForeColor = TextHeader;

            dgv.RowTemplate.Height = Math.Max(38, (int)Math.Ceiling(38 * dpiScale));
            dgv.DefaultCellStyle.BackColor = CardBg;
            dgv.DefaultCellStyle.ForeColor = TextPrimary;
            dgv.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular);
            dgv.DefaultCellStyle.Padding = new Padding(8, 0, 8, 0);
            dgv.DefaultCellStyle.SelectionBackColor = AccentSoft;
            dgv.DefaultCellStyle.SelectionForeColor = TextPrimary;

            dgv.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(252, 252, 253);
            dgv.AlternatingRowsDefaultCellStyle.SelectionBackColor = AccentSoft;
            dgv.AlternatingRowsDefaultCellStyle.SelectionForeColor = TextPrimary;
        }

        // Gắn con trỏ 🚫 (Cursors.No) cho nút/mục không có quyền
        public static void AttachDeniedCursor(Control control, bool isDenied)
        {
            control.Cursor = isDenied ? Cursors.No : Cursors.Hand;
            control.Tag = isDenied ? "DENIED" : null;
        }

        public static bool IsDenied(Control control) => Equals(control.Tag, "DENIED");

        // Nút hành động chuẩn phẳng, không gradient
        public static RoundedButton CreatePrimaryButton(string text) => new()
        {
            Text = text,
            FillColor = Accent,
            HoverColor = AccentHover,
            TextColor = Color.White,
            BorderColor = Accent,
            CornerRadius = 8,
            Font = FontButton,
            Cursor = Cursors.Hand
        };

        public static RoundedButton CreateSecondaryButton(string text) => new()
        {
            Text = text,
            FillColor = CardBg,
            HoverColor = HeaderBg,
            TextColor = TextPrimary,
            BorderColor = InputBorder,
            CornerRadius = 8,
            Font = FontButton,
            Cursor = Cursors.Hand
        };

        public static RoundedButton CreateInfoButton(string text) => new()
        {
            Text = text,
            FillColor = InfoBg,
            HoverColor = Color.FromArgb(219, 234, 254),
            TextColor = InfoText,
            BorderColor = Color.FromArgb(191, 219, 254),
            CornerRadius = 8,
            Font = FontButton,
            Cursor = Cursors.Hand
        };

        public static RoundedButton CreateSuccessButton(string text) => new()
        {
            Text = text,
            FillColor = SuccessBg,
            HoverColor = Color.FromArgb(220, 252, 231),
            TextColor = SuccessText,
            BorderColor = Color.FromArgb(187, 247, 208),
            CornerRadius = 8,
            Font = FontButton,
            Cursor = Cursors.Hand
        };

        public static RoundedButton CreateDangerButton(string text) => new()
        {
            Text = text,
            FillColor = DangerBg,
            HoverColor = Color.FromArgb(254, 226, 226),
            TextColor = DangerText,
            BorderColor = Color.FromArgb(254, 202, 202),
            CornerRadius = 8,
            Font = FontButton,
            Cursor = Cursors.Hand
        };
    }
}
