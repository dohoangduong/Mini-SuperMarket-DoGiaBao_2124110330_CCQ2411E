using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace MiniSupermarket.WinForms
{
    // Thẻ nội dung bo góc phẳng (nền trắng, viền 1px #E5E7EB, bo góc 8-10px)
    public class RoundedPanel : Panel
    {
        [DefaultValue(10)]
        public int CornerRadius { get; set; } = 10;

        public Color CardColor { get; set; } = UiTheme.CardBg;
        public Color BorderColor { get; set; } = UiTheme.BorderColor;

        [DefaultValue(1)]
        public int BorderThickness { get; set; } = 1;

        public RoundedPanel()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.Transparent;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width <= 0 || Height <= 0) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using var path = UiTheme.CreateRoundedRectPath(rect, CornerRadius);
            using var fill = new SolidBrush(CardColor);
            e.Graphics.FillPath(fill, path);

            if (BorderThickness > 0 && BorderColor != Color.Transparent)
            {
                using var pen = new Pen(BorderColor, BorderThickness);
                e.Graphics.DrawPath(pen, path);
            }
        }
    }

    // Nút bấm bo góc phẳng (không gradient, hỗ trợ trạng thái bị hạn chế quyền với Cursors.No)
    public class RoundedButton : Control
    {
        private bool _hovered;
        private bool _pressed;
        private bool _isDenied;

        [DefaultValue(8)]
        public int CornerRadius { get; set; } = 8;

        public Color FillColor { get; set; } = UiTheme.Accent;
        public Color HoverColor { get; set; } = UiTheme.AccentHover;
        public Color TextColor { get; set; } = Color.White;
        public Color BorderColor { get; set; } = UiTheme.Accent;

        [DefaultValue(false)]
        public bool IsDenied
        {
            get => _isDenied;
            set
            {
                _isDenied = value;
                UiTheme.AttachDeniedCursor(this, value);
                Invalidate();
            }
        }

        public RoundedButton()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint | ControlStyles.Selectable, true);
            BackColor = Color.Transparent;
            Font = UiTheme.FontButton;
            Cursor = Cursors.Hand;
            Size = new Size(120, 38);
        }

        public void PerformClick()
        {
            if (Enabled) OnClick(EventArgs.Empty);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hovered = false;
            _pressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left)
            {
                _pressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            _pressed = false;
            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width <= 0 || Height <= 0) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            Color bg;
            Color fg;
            Color border;

            if (!Enabled || _isDenied)
            {
                bg = UiTheme.ReadOnlyBg;
                fg = UiTheme.TextMuted;
                border = UiTheme.BorderColor;
            }
            else if (_pressed)
            {
                bg = HoverColor;
                fg = TextColor;
                border = HoverColor;
            }
            else if (_hovered)
            {
                bg = HoverColor;
                fg = TextColor;
                border = BorderColor == FillColor ? HoverColor : BorderColor;
            }
            else
            {
                bg = FillColor;
                fg = TextColor;
                border = BorderColor;
            }

            using var path = UiTheme.CreateRoundedRectPath(rect, CornerRadius);
            using var fill = new SolidBrush(bg);
            e.Graphics.FillPath(fill, path);

            if (border != Color.Transparent)
            {
                using var pen = new Pen(border, 1);
                e.Graphics.DrawPath(pen, path);
            }

            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                rect,
                fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
        }
    }

    // Ô nhập liệu bo góc đổi viền #EA8C2D khi focus, hỗ trợ nút bật/tắt hiện mật khẩu
    public class RoundedTextBox : UserControl
    {
        private readonly TextBox _inner;
        private readonly Label _btnToggle;
        private bool _focused;
        private bool _isPassword;
        private bool _passwordVisible;

        public TextBox InnerTextBox => _inner;

        [System.Diagnostics.CodeAnalysis.AllowNull]
        public override string Text
        {
            get => _inner.Text;
            set => _inner.Text = value ?? string.Empty;
        }

        public string PlaceholderText
        {
            get => _inner.PlaceholderText;
            set => _inner.PlaceholderText = value;
        }

        public bool ReadOnly
        {
            get => _inner.ReadOnly;
            set
            {
                _inner.ReadOnly = value;
                _inner.BackColor = value ? UiTheme.ReadOnlyBg : UiTheme.CardBg;
                Invalidate();
            }
        }

        public int MaxLength
        {
            get => _inner.MaxLength;
            set => _inner.MaxLength = value;
        }

        public bool IsPassword
        {
            get => _isPassword;
            set
            {
                _isPassword = value;
                _passwordVisible = false;
                _inner.UseSystemPasswordChar = value;
                _btnToggle.Visible = value;
                LayoutChildren();
            }
        }

        public HorizontalAlignment TextAlign
        {
            get => _inner.TextAlign;
            set => _inner.TextAlign = value;
        }

        public new event EventHandler? TextChanged
        {
            add => _inner.TextChanged += value;
            remove => _inner.TextChanged -= value;
        }

        public new event KeyEventHandler? KeyDown
        {
            add => _inner.KeyDown += value;
            remove => _inner.KeyDown -= value;
        }

        public RoundedTextBox()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.Transparent;
            Height = 40;

            _inner = new TextBox
            {
                BorderStyle = BorderStyle.None,
                Font = UiTheme.FontInput,
                ForeColor = UiTheme.TextPrimary,
                BackColor = UiTheme.CardBg
            };
            _inner.Enter += (_, _) => { _focused = true; Invalidate(); };
            _inner.Leave += (_, _) => { _focused = false; Invalidate(); };

            _btnToggle = new Label
            {
                Text = "\uE7B3", // Segoe MDL2 Eye icon
                Font = new Font("Segoe MDL2 Assets", 11F, FontStyle.Regular),
                ForeColor = UiTheme.TextSecondary,
                BackColor = UiTheme.CardBg,
                TextAlign = ContentAlignment.MiddleCenter,
                Cursor = Cursors.Hand,
                Visible = false,
                Width = 34
            };
            _btnToggle.Click += (_, _) =>
            {
                _passwordVisible = !_passwordVisible;
                _inner.UseSystemPasswordChar = !_passwordVisible;
                _btnToggle.ForeColor = _passwordVisible ? UiTheme.Accent : UiTheme.TextSecondary;
            };

            Controls.Add(_inner);
            Controls.Add(_btnToggle);
            Click += (_, _) => _inner.Focus();
            Resize += (_, _) => LayoutChildren();
            LayoutChildren();
        }

        public void Clear() => _inner.Clear();
        public void SelectAll() => _inner.SelectAll();
        public new bool Focus() => _inner.Focus();

        private void LayoutChildren()
        {
            int padX = 12;
            int rightReserve = _btnToggle.Visible ? 38 : padX;
            int innerHeight = _inner.PreferredHeight;
            int y = Math.Max(4, (Height - innerHeight) / 2);

            _inner.SetBounds(padX, y, Math.Max(20, Width - padX - rightReserve), innerHeight);
            if (_btnToggle.Visible)
            {
                _btnToggle.SetBounds(Width - 36, 4, 32, Math.Max(16, Height - 8));
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width <= 0 || Height <= 0) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            Color bg = _inner.ReadOnly ? UiTheme.ReadOnlyBg : UiTheme.CardBg;
            Color border = _focused ? UiTheme.Accent : UiTheme.InputBorder;
            float thickness = _focused ? 1.8F : 1F;

            using var path = UiTheme.CreateRoundedRectPath(rect, 8);
            using var fill = new SolidBrush(bg);
            e.Graphics.FillPath(fill, path);

            using var pen = new Pen(border, thickness);
            e.Graphics.DrawPath(pen, path);
        }
    }

    // Pill hiển thị số tiền in đậm căn phải trên nền #FFF4E6
    public class AmountPill : Control
    {
        public Color FillColor { get; set; } = UiTheme.AccentSoft;
        public Color TextColor { get; set; } = UiTheme.AccentText;

        [DefaultValue(8)]
        public int CornerRadius { get; set; } = 8;

        public AmountPill()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.Transparent;
            Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            Text = "0 đ";
            Height = 46;
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width <= 0 || Height <= 0) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (rect.Width <= 0 || rect.Height <= 0) return;

            using var path = UiTheme.CreateRoundedRectPath(rect, CornerRadius);
            using var fill = new SolidBrush(FillColor);
            e.Graphics.FillPath(fill, path);

            var textRect = new Rectangle(12, 0, Math.Max(10, Width - 24), Height);
            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                textRect,
                TextColor,
                TextFormatFlags.Right | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis);
        }
    }

    // Tab điều hướng ngang Top Command Bar: icon mảnh ở trên + nhãn ngắn ở dưới + gạch chân 3px #EA8C2D
    public class NavTabButton : Control
    {
        private bool _hovered;
        private bool _isActive;
        private bool _isDenied;

        public string IconGlyph { get; set; } = "\uE7BF";

        public bool IsActive
        {
            get => _isActive;
            set { _isActive = value; Invalidate(); }
        }

        public bool IsDenied
        {
            get => _isDenied;
            set
            {
                _isDenied = value;
                UiTheme.AttachDeniedCursor(this, value);
                Invalidate();
            }
        }

        public NavTabButton()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = UiTheme.CardBg;
            Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            Cursor = Cursors.Hand;
            Size = new Size(106, 66);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            _hovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            _hovered = false;
            Invalidate();
        }

        protected override void OnTextChanged(EventArgs e)
        {
            base.OnTextChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Color bg = _isActive
                ? UiTheme.AccentSoft
                : (_hovered && !_isDenied ? UiTheme.HeaderBg : UiTheme.CardBg);

            using (var bgBrush = new SolidBrush(bg))
            {
                e.Graphics.FillRectangle(bgBrush, ClientRectangle);
            }

            Color iconColor;
            Color labelColor;
            if (_isDenied)
            {
                iconColor = Color.FromArgb(196, 202, 210);
                labelColor = Color.FromArgb(180, 186, 195);
            }
            else if (_isActive)
            {
                iconColor = UiTheme.Accent;
                labelColor = UiTheme.AccentText;
            }
            else
            {
                iconColor = _hovered ? UiTheme.TextPrimary : UiTheme.TextSecondary;
                labelColor = _hovered ? UiTheme.TextPrimary : UiTheme.TextHeader;
            }

            var iconRect = new Rectangle(0, 10, Width, 24);
            using (var iconFont = new Font("Segoe MDL2 Assets", 14F, FontStyle.Regular))
            {
                TextRenderer.DrawText(
                    e.Graphics,
                    IconGlyph,
                    iconFont,
                    iconRect,
                    iconColor,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.NoPadding);
            }

            var labelRect = new Rectangle(4, 36, Width - 8, 22);
            TextRenderer.DrawText(
                e.Graphics,
                Text,
                Font,
                labelRect,
                labelColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);

            if (_isActive && !_isDenied)
            {
                using var barBrush = new SolidBrush(UiTheme.Accent);
                e.Graphics.FillRectangle(barBrush, 0, Height - 3, Width, 3);
            }
        }
    }

    // Nút chuyển ngôn ngữ gọn VI | EN
    public class LanguageToggleButton : Control
    {
        private bool _hovered;

        public LanguageToggleButton()
        {
            DoubleBuffered = true;
            SetStyle(ControlStyles.SupportsTransparentBackColor | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw | ControlStyles.UserPaint, true);
            BackColor = Color.Transparent;
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
            Cursor = Cursors.Hand;
            Size = new Size(76, 30);
        }

        protected override void OnMouseEnter(EventArgs e) { base.OnMouseEnter(e); _hovered = true; Invalidate(); }
        protected override void OnMouseLeave(EventArgs e) { base.OnMouseLeave(e); _hovered = false; Invalidate(); }

        protected override void OnClick(EventArgs e)
        {
            base.OnClick(e);
            AppLanguage.Toggle();
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (Width <= 0 || Height <= 0) return;
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            e.Graphics.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            var rect = new Rectangle(0, 0, Width - 1, Height - 1);
            if (rect.Width <= 0 || rect.Height <= 0) return;
            using var path = UiTheme.CreateRoundedRectPath(rect, 8);
            using var bg = new SolidBrush(_hovered ? UiTheme.HeaderBg : UiTheme.CardBg);
            using var border = new Pen(UiTheme.BorderColor, 1);
            e.Graphics.FillPath(bg, path);
            e.Graphics.DrawPath(border, path);

            int half = Width / 2;
            var leftRect = new Rectangle(2, 2, half - 3, Height - 4);
            var rightRect = new Rectangle(half + 1, 2, Width - half - 3, Height - 4);

            var activeRect = AppLanguage.IsEnglish ? rightRect : leftRect;
            using var activePath = UiTheme.CreateRoundedRectPath(activeRect, 6);
            using var activeBrush = new SolidBrush(UiTheme.AccentSoft);
            e.Graphics.FillPath(activeBrush, activePath);

            TextRenderer.DrawText(e.Graphics, "VI", Font, leftRect,
                AppLanguage.IsEnglish ? UiTheme.TextSecondary : UiTheme.AccentText,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);

            TextRenderer.DrawText(e.Graphics, "EN", Font, rightRect,
                AppLanguage.IsEnglish ? UiTheme.AccentText : UiTheme.TextSecondary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }
    }
}
