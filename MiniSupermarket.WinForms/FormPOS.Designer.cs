namespace MiniSupermarket.WinForms
{
    partial class FormPOS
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
            tlpMain = new TableLayoutPanel();
            tlpLeft = new TableLayoutPanel();
            pnlScanCard = new RoundedPanel();
            pnlCatalogCard = new RoundedPanel();
            pnlInvoiceCard = new RoundedPanel();

            lblScanTitle = new Label();
            txtBarcode = new RoundedTextBox();
            txtQuickSearch = new RoundedTextBox();
            btnQuickSearch = UiTheme.CreateSecondaryButton("Tìm kiếm");

            lblCatalogTitle = new Label();
            lblCatalogHint = new Label();
            dgvCatalog = new DataGridView();

            lblInvoiceTitle = new Label();
            lblItemCount = new Label();
            dgvCart = new DataGridView();

            lblCustomerLabel = new Label();
            txtCustomerPhone = new RoundedTextBox();
            lblCustomerName = new Label();

            lblTotalCaption = new Label();
            lblTotalAmount = new AmountPill();

            lblCashCaption = new Label();
            txtCashReceived = new RoundedTextBox();
            btnCashExact = CreateQuickCashButton("Vừa đủ");
            btnCash50k = CreateQuickCashButton("50.000");
            btnCash100k = CreateQuickCashButton("100.000");
            btnCash200k = CreateQuickCashButton("200.000");
            btnCash500k = CreateQuickCashButton("500.000");
            lblChange = new Label();

            btnCheckout = UiTheme.CreatePrimaryButton("Thanh toán (F9)");
            btnClearCart = UiTheme.CreateSecondaryButton("Hủy giỏ (Esc)");

            tlpMain.SuspendLayout();
            tlpLeft.SuspendLayout();
            pnlScanCard.SuspendLayout();
            pnlCatalogCard.SuspendLayout();
            pnlInvoiceCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvCatalog).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).BeginInit();
            SuspendLayout();

            // Root 2-column layout: 62% Left / 38% Right
            tlpMain.Dock = DockStyle.Fill;
            tlpMain.ColumnCount = 2;
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
            tlpMain.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
            tlpMain.RowCount = 1;
            tlpMain.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpMain.BackColor = UiTheme.WorkspaceBg;
            tlpMain.Controls.Add(tlpLeft, 0, 0);
            tlpMain.Controls.Add(pnlInvoiceCard, 1, 0);

            // Left column: Scan card (top) + Quick catalog card (fill)
            tlpLeft.Dock = DockStyle.Fill;
            tlpLeft.ColumnCount = 1;
            tlpLeft.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpLeft.RowCount = 2;
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Absolute, 114F));
            tlpLeft.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpLeft.Margin = new Padding(0, 0, 12, 0);
            tlpLeft.BackColor = UiTheme.WorkspaceBg;
            tlpLeft.Controls.Add(pnlScanCard, 0, 0);
            tlpLeft.Controls.Add(pnlCatalogCard, 0, 1);

            // --- Scan & Quick Search Card ---
            pnlScanCard.Dock = DockStyle.Fill;
            pnlScanCard.Margin = new Padding(0, 0, 0, 12);
            pnlScanCard.Padding = new Padding(16, 12, 16, 12);

            var tlpScan = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 3,
                RowCount = 2,
                BackColor = UiTheme.CardBg
            };
            tlpScan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
            tlpScan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 40F));
            tlpScan.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 14F));
            tlpScan.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpScan.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblScanTitle.Dock = DockStyle.Fill;
            lblScanTitle.Font = UiTheme.FontSection;
            lblScanTitle.ForeColor = UiTheme.TextPrimary;
            lblScanTitle.TextAlign = ContentAlignment.MiddleLeft;
            tlpScan.Controls.Add(lblScanTitle, 0, 0);
            tlpScan.SetColumnSpan(lblScanTitle, 3);

            txtBarcode.Dock = DockStyle.Fill;
            txtBarcode.Margin = new Padding(0, 8, 8, 2);
            txtBarcode.KeyDown += txtBarcode_KeyDown;
            tlpScan.Controls.Add(txtBarcode, 0, 1);

            txtQuickSearch.Dock = DockStyle.Fill;
            txtQuickSearch.Margin = new Padding(0, 8, 8, 2);
            txtQuickSearch.KeyDown += txtQuickSearch_KeyDown;
            tlpScan.Controls.Add(txtQuickSearch, 1, 1);

            btnQuickSearch.Dock = DockStyle.Fill;
            btnQuickSearch.Margin = new Padding(0, 8, 0, 2);
            btnQuickSearch.Click += btnQuickSearch_Click;
            tlpScan.Controls.Add(btnQuickSearch, 2, 1);

            pnlScanCard.Controls.Add(tlpScan);

            // --- Quick Product Catalog Card ---
            pnlCatalogCard.Dock = DockStyle.Fill;
            pnlCatalogCard.Margin = new Padding(0);
            pnlCatalogCard.Padding = new Padding(16, 14, 16, 14);

            var tlpCatalog = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = UiTheme.CardBg
            };
            tlpCatalog.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCatalog.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpCatalog.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpCatalog.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblCatalogTitle.Dock = DockStyle.Fill;
            lblCatalogTitle.Font = UiTheme.FontSection;
            lblCatalogTitle.ForeColor = UiTheme.TextPrimary;
            lblCatalogTitle.TextAlign = ContentAlignment.MiddleLeft;
            tlpCatalog.Controls.Add(lblCatalogTitle, 0, 0);

            lblCatalogHint.Dock = DockStyle.Fill;
            lblCatalogHint.Font = UiTheme.FontSmall;
            lblCatalogHint.ForeColor = UiTheme.TextSecondary;
            lblCatalogHint.TextAlign = ContentAlignment.TopLeft;
            lblCatalogHint.UseMnemonic = false;
            tlpCatalog.Controls.Add(lblCatalogHint, 0, 1);

            UiTheme.StyleDataGridView(dgvCatalog);
            dgvCatalog.AutoGenerateColumns = false;
            dgvCatalog.ReadOnly = true;
            dgvCatalog.Dock = DockStyle.Fill;
            dgvCatalog.Margin = new Padding(0, 8, 0, 0);
            dgvCatalog.CellDoubleClick += dgvCatalog_CellDoubleClick;
            dgvCatalog.KeyDown += dgvCatalog_KeyDown;
            tlpCatalog.Controls.Add(dgvCatalog, 0, 2);

            pnlCatalogCard.Controls.Add(tlpCatalog);

            // --- Right Column: Invoice Card ---
            pnlInvoiceCard.Dock = DockStyle.Fill;
            pnlInvoiceCard.Margin = new Padding(0);
            pnlInvoiceCard.Padding = new Padding(18, 14, 18, 16);

            var tlpInvoice = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                BackColor = UiTheme.CardBg
            };
            tlpInvoice.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpInvoice.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));   // 0: Header
            tlpInvoice.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));   // 1: Cart grid
            tlpInvoice.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));   // 2: Loyalty customer
            tlpInvoice.RowStyles.Add(new RowStyle(SizeType.Absolute, 82F));   // 3: Total Amount Pill (19pt)
            tlpInvoice.RowStyles.Add(new RowStyle(SizeType.Absolute, 144F));  // 4: Cash + Quick Denominations + Large Change (16pt)
            tlpInvoice.RowStyles.Add(new RowStyle(SizeType.Absolute, 52F));   // 5: Actions

            // Row 0: Invoice Header
            var tlpInvHeader = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = UiTheme.CardBg
            };
            tlpInvHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
            tlpInvHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));

            lblInvoiceTitle.Dock = DockStyle.Fill;
            lblInvoiceTitle.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            lblInvoiceTitle.ForeColor = UiTheme.TextPrimary;
            lblInvoiceTitle.TextAlign = ContentAlignment.MiddleLeft;
            tlpInvHeader.Controls.Add(lblInvoiceTitle, 0, 0);

            lblItemCount.Dock = DockStyle.Fill;
            lblItemCount.Font = UiTheme.FontLabel;
            lblItemCount.ForeColor = UiTheme.AccentText;
            lblItemCount.TextAlign = ContentAlignment.MiddleRight;
            tlpInvHeader.Controls.Add(lblItemCount, 1, 0);
            tlpInvoice.Controls.Add(tlpInvHeader, 0, 0);

            // Row 1: Cart Grid
            UiTheme.StyleDataGridView(dgvCart);
            dgvCart.AutoGenerateColumns = false;
            dgvCart.Dock = DockStyle.Fill;
            dgvCart.Margin = new Padding(0, 6, 0, 8);
            dgvCart.CellEndEdit += dgvCart_CellEndEdit;
            dgvCart.CellContentClick += dgvCart_CellContentClick;
            dgvCart.KeyDown += dgvCart_KeyDown;
            tlpInvoice.Controls.Add(dgvCart, 0, 1);

            // Row 2: Loyalty Customer
            var tlpCust = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = UiTheme.CardBg,
                Margin = new Padding(0, 2, 0, 6)
            };
            tlpCust.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCust.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpCust.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpCust.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblCustomerLabel.Dock = DockStyle.Fill;
            lblCustomerLabel.Font = UiTheme.FontLabel;
            lblCustomerLabel.ForeColor = UiTheme.TextSecondary;
            lblCustomerLabel.TextAlign = ContentAlignment.MiddleLeft;
            tlpCust.Controls.Add(lblCustomerLabel, 0, 0);

            txtCustomerPhone.Dock = DockStyle.Fill;
            txtCustomerPhone.Margin = new Padding(0, 2, 0, 2);
            txtCustomerPhone.KeyDown += txtCustomerPhone_KeyDown;
            tlpCust.Controls.Add(txtCustomerPhone, 0, 1);

            lblCustomerName.Dock = DockStyle.Fill;
            lblCustomerName.Font = new Font("Segoe UI", 8.8F, FontStyle.Bold);
            lblCustomerName.ForeColor = UiTheme.InfoText;
            lblCustomerName.TextAlign = ContentAlignment.MiddleLeft;
            lblCustomerName.AutoEllipsis = true;
            lblCustomerName.UseMnemonic = false;
            tlpCust.Controls.Add(lblCustomerName, 0, 2);
            tlpInvoice.Controls.Add(tlpCust, 0, 2);

            // Row 3: Total Amount Pill
            var tlpTotal = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 2,
                BackColor = UiTheme.CardBg
            };
            tlpTotal.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTotal.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpTotal.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblTotalCaption.Dock = DockStyle.Fill;
            lblTotalCaption.Font = UiTheme.FontLabel;
            lblTotalCaption.ForeColor = UiTheme.TextSecondary;
            lblTotalCaption.TextAlign = ContentAlignment.MiddleLeft;
            tlpTotal.Controls.Add(lblTotalCaption, 0, 0);

            lblTotalAmount.Dock = DockStyle.Fill;
            lblTotalAmount.Margin = new Padding(0, 4, 0, 4);
            lblTotalAmount.Font = new Font("Segoe UI", 19F, FontStyle.Bold);
            tlpTotal.Controls.Add(lblTotalAmount, 0, 1);
            tlpInvoice.Controls.Add(tlpTotal, 0, 3);

            // Row 4: Cash Received + Quick Cash Denominations + Large Change
            var tlpCash = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 4,
                BackColor = UiTheme.CardBg
            };
            tlpCash.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpCash.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
            tlpCash.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
            tlpCash.RowStyles.Add(new RowStyle(SizeType.Absolute, 38F));
            tlpCash.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblCashCaption.Dock = DockStyle.Fill;
            lblCashCaption.Font = UiTheme.FontLabel;
            lblCashCaption.ForeColor = UiTheme.TextSecondary;
            lblCashCaption.TextAlign = ContentAlignment.MiddleLeft;
            tlpCash.Controls.Add(lblCashCaption, 0, 0);

            txtCashReceived.Dock = DockStyle.Fill;
            txtCashReceived.TextAlign = HorizontalAlignment.Right;
            txtCashReceived.InnerTextBox.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            txtCashReceived.Margin = new Padding(0, 2, 0, 2);
            txtCashReceived.TextChanged += txtCashReceived_TextChanged;
            tlpCash.Controls.Add(txtCashReceived, 0, 1);

            var tlpQuickCash = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 5,
                RowCount = 1,
                BackColor = UiTheme.CardBg,
                Margin = new Padding(0, 4, 0, 2)
            };
            for (int i = 0; i < 5; i++)
            {
                tlpQuickCash.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 20F));
            }
            tlpQuickCash.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            btnCashExact.FillColor = UiTheme.AccentSoft;
            btnCashExact.HoverColor = Color.FromArgb(254, 232, 204);
            btnCashExact.TextColor = UiTheme.AccentText;
            btnCashExact.BorderColor = Color.FromArgb(245, 198, 144);
            btnCashExact.Click += (_, _) => SetQuickCash(_total);
            btnCash50k.Click += (_, _) => SetQuickCash(50_000m);
            btnCash100k.Click += (_, _) => SetQuickCash(100_000m);
            btnCash200k.Click += (_, _) => SetQuickCash(200_000m);
            btnCash500k.Click += (_, _) => SetQuickCash(500_000m);

            var quickButtons = new[] { btnCashExact, btnCash50k, btnCash100k, btnCash200k, btnCash500k };
            for (int i = 0; i < quickButtons.Length; i++)
            {
                quickButtons[i].Dock = DockStyle.Fill;
                quickButtons[i].Margin = new Padding(i == 0 ? 0 : 4, 0, 0, 0);
                tlpQuickCash.Controls.Add(quickButtons[i], i, 0);
            }
            tlpCash.Controls.Add(tlpQuickCash, 0, 2);

            lblChange.Dock = DockStyle.Fill;
            lblChange.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
            lblChange.ForeColor = UiTheme.SuccessText;
            lblChange.TextAlign = ContentAlignment.MiddleRight;
            tlpCash.Controls.Add(lblChange, 0, 3);
            tlpInvoice.Controls.Add(tlpCash, 0, 4);

            // Row 5: Checkout & Clear Actions
            var tlpActions = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 1,
                BackColor = UiTheme.CardBg,
                Margin = new Padding(0, 6, 0, 0)
            };
            tlpActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
            tlpActions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));

            btnClearCart.Dock = DockStyle.Fill;
            btnClearCart.Margin = new Padding(0, 0, 8, 0);
            btnClearCart.Click += btnClearCart_Click;
            tlpActions.Controls.Add(btnClearCart, 0, 0);

            btnCheckout.Dock = DockStyle.Fill;
            btnCheckout.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnCheckout.Margin = new Padding(0);
            btnCheckout.Click += btnCheckout_Click;
            tlpActions.Controls.Add(btnCheckout, 1, 0);
            tlpInvoice.Controls.Add(tlpActions, 0, 5);

            pnlInvoiceCard.Controls.Add(tlpInvoice);

            // FormPOS
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = UiTheme.WorkspaceBg;
            ClientSize = new Size(1200, 660);
            Controls.Add(tlpMain);
            Font = UiTheme.FontBody;
            Name = "FormPOS";
            Text = "Bán hàng";
            Load += FormPOS_Load;

            ((System.ComponentModel.ISupportInitialize)dgvCatalog).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvCart).EndInit();
            pnlInvoiceCard.ResumeLayout(false);
            pnlCatalogCard.ResumeLayout(false);
            pnlScanCard.ResumeLayout(false);
            tlpLeft.ResumeLayout(false);
            tlpMain.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static RoundedButton CreateQuickCashButton(string text) => new()
        {
            Text = text,
            FillColor = UiTheme.HeaderBg,
            HoverColor = UiTheme.AccentSoft,
            TextColor = UiTheme.TextPrimary,
            BorderColor = UiTheme.BorderColor,
            CornerRadius = 6,
            Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
            Cursor = Cursors.Hand
        };

        private TableLayoutPanel tlpMain = null!;
        private TableLayoutPanel tlpLeft = null!;
        private RoundedPanel pnlScanCard = null!;
        private RoundedPanel pnlCatalogCard = null!;
        private RoundedPanel pnlInvoiceCard = null!;

        private Label lblScanTitle = null!;
        private RoundedTextBox txtBarcode = null!;
        private RoundedTextBox txtQuickSearch = null!;
        private RoundedButton btnQuickSearch = null!;

        private Label lblCatalogTitle = null!;
        private Label lblCatalogHint = null!;
        private DataGridView dgvCatalog = null!;

        private Label lblInvoiceTitle = null!;
        private Label lblItemCount = null!;
        private DataGridView dgvCart = null!;

        private Label lblCustomerLabel = null!;
        private RoundedTextBox txtCustomerPhone = null!;
        private Label lblCustomerName = null!;

        private Label lblTotalCaption = null!;
        private AmountPill lblTotalAmount = null!;

        private Label lblCashCaption = null!;
        private RoundedTextBox txtCashReceived = null!;
        private RoundedButton btnCashExact = null!;
        private RoundedButton btnCash50k = null!;
        private RoundedButton btnCash100k = null!;
        private RoundedButton btnCash200k = null!;
        private RoundedButton btnCash500k = null!;
        private Label lblChange = null!;

        private RoundedButton btnCheckout = null!;
        private RoundedButton btnClearCart = null!;
    }
}
