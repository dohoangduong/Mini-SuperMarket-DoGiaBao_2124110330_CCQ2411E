using System.Drawing.Drawing2D;

namespace MiniSupermarket.WinForms
{
    partial class FormLogin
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
            tlpRoot = new TableLayoutPanel();
            pnlLeft = new Panel();
            pnlRight = new Panel();
            btnLang = new LanguageToggleButton();
            lblHeading = new Label();
            lblSubheading = new Label();
            lblUser = new Label();
            txtUser = new RoundedTextBox();
            lblPass = new Label();
            txtPass = new RoundedTextBox();
            btnLogin = UiTheme.CreatePrimaryButton("Đăng nhập");
            lblError = new Label();

            tlpRoot.SuspendLayout();
            pnlRight.SuspendLayout();
            SuspendLayout();

            // tlpRoot: 42% left / 58% right
            tlpRoot.ColumnCount = 2;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpRoot.RowCount = 1;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.Margin = new Padding(0);
            tlpRoot.Padding = new Padding(0);
            tlpRoot.Controls.Add(pnlLeft, 0, 0);
            tlpRoot.Controls.Add(pnlRight, 1, 0);

            // pnlLeft: flat #1E242B warm charcoal, custom-painted crisp brand panel
            pnlLeft.BackColor = UiTheme.CharcoalBg;
            pnlLeft.Dock = DockStyle.Fill;
            pnlLeft.Margin = new Padding(0);
            UiTheme.EnableDoubleBuffering(pnlLeft);
            pnlLeft.Paint += pnlLeft_Paint;

            // pnlRight: flat #FFFFFF
            pnlRight.BackColor = UiTheme.CardBg;
            pnlRight.Dock = DockStyle.Fill;
            pnlRight.Margin = new Padding(0);
            pnlRight.Padding = new Padding(44, 24, 44, 28);

            // Inner layout for right column
            var tlpForm = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 9,
                BackColor = UiTheme.CardBg
            };
            tlpForm.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));  // 0: Lang toggle
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));  // 1: Heading
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 30F));  // 2: Subheading
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));  // 3: lblUser
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));  // 4: txtUser
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));  // 5: lblPass
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));  // 6: txtPass
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Absolute, 56F));  // 7: btnLogin
            tlpForm.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));  // 8: lblError

            // Row 0: Language toggle aligned right
            var pnlLangRow = new Panel { Dock = DockStyle.Fill, BackColor = UiTheme.CardBg };
            btnLang.Anchor = AnchorStyles.Top | AnchorStyles.Right;
            btnLang.Location = new Point(pnlLangRow.Width - btnLang.Width, 0);
            pnlLangRow.Controls.Add(btnLang);
            pnlLangRow.Resize += (_, _) => btnLang.Left = pnlLangRow.Width - btnLang.Width;
            tlpForm.Controls.Add(pnlLangRow, 0, 0);

            // Row 1: Heading
            lblHeading.Dock = DockStyle.Fill;
            lblHeading.Font = new Font("Segoe UI", 16.5F, FontStyle.Bold);
            lblHeading.ForeColor = UiTheme.TextPrimary;
            lblHeading.TextAlign = ContentAlignment.BottomLeft;
            tlpForm.Controls.Add(lblHeading, 0, 1);

            // Row 2: Subheading
            lblSubheading.Dock = DockStyle.Fill;
            lblSubheading.Font = UiTheme.FontBody;
            lblSubheading.ForeColor = UiTheme.TextSecondary;
            lblSubheading.TextAlign = ContentAlignment.TopLeft;
            lblSubheading.Margin = new Padding(0, 2, 0, 8);
            tlpForm.Controls.Add(lblSubheading, 0, 2);

            // Row 3: lblUser
            lblUser.Dock = DockStyle.Fill;
            lblUser.Font = UiTheme.FontLabel;
            lblUser.ForeColor = UiTheme.TextPrimary;
            lblUser.TextAlign = ContentAlignment.BottomLeft;
            lblUser.Margin = new Padding(0, 4, 0, 4);
            tlpForm.Controls.Add(lblUser, 0, 3);

            // Row 4: txtUser
            txtUser.Dock = DockStyle.Top;
            txtUser.Height = 42;
            txtUser.Margin = new Padding(0, 2, 0, 6);
            txtUser.TabIndex = 0;
            txtUser.KeyDown += Input_KeyDown;
            tlpForm.Controls.Add(txtUser, 0, 4);

            // Row 5: lblPass
            lblPass.Dock = DockStyle.Fill;
            lblPass.Font = UiTheme.FontLabel;
            lblPass.ForeColor = UiTheme.TextPrimary;
            lblPass.TextAlign = ContentAlignment.BottomLeft;
            lblPass.Margin = new Padding(0, 2, 0, 4);
            tlpForm.Controls.Add(lblPass, 0, 5);

            // Row 6: txtPass
            txtPass.Dock = DockStyle.Top;
            txtPass.Height = 42;
            txtPass.IsPassword = true;
            txtPass.Margin = new Padding(0, 2, 0, 8);
            txtPass.TabIndex = 1;
            txtPass.KeyDown += Input_KeyDown;
            tlpForm.Controls.Add(txtPass, 0, 6);

            // Row 7: btnLogin
            btnLogin.Dock = DockStyle.Top;
            btnLogin.Height = 44;
            btnLogin.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnLogin.Margin = new Padding(0, 8, 0, 0);
            btnLogin.TabIndex = 2;
            btnLogin.Click += btnLogin_Click;
            tlpForm.Controls.Add(btnLogin, 0, 7);

            // Row 8: Inline error message
            lblError.Dock = DockStyle.Fill;
            lblError.Font = new Font("Segoe UI", 9F, FontStyle.Regular);
            lblError.ForeColor = UiTheme.DangerText;
            lblError.TextAlign = ContentAlignment.TopLeft;
            lblError.Padding = new Padding(0, 8, 0, 0);
            lblError.Text = string.Empty;
            tlpForm.Controls.Add(lblError, 0, 8);

            pnlRight.Controls.Add(tlpForm);

            // FormLogin
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = UiTheme.CardBg;
            ClientSize = new Size(820, 480);
            Controls.Add(tlpRoot);
            Font = UiTheme.FontBody;
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "FormLogin";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Đăng nhập — Siêu thị Mini";

            pnlRight.ResumeLayout(false);
            tlpRoot.ResumeLayout(false);
            ResumeLayout(false);
        }

        private TableLayoutPanel tlpRoot = null!;
        private Panel pnlLeft = null!;
        private Panel pnlRight = null!;
        private LanguageToggleButton btnLang = null!;
        private Label lblHeading = null!;
        private Label lblSubheading = null!;
        private Label lblUser = null!;
        private RoundedTextBox txtUser = null!;
        private Label lblPass = null!;
        private RoundedTextBox txtPass = null!;
        private RoundedButton btnLogin = null!;
        private Label lblError = null!;
    }
}
