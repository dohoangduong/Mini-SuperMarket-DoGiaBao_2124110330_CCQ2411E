namespace MiniSupermarket.WinForms
{
    partial class FormQuickReport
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
            pnlHeaderCard = new RoundedPanel();
            tlpKpi = new TableLayoutPanel();
            tlpTabs = new TableLayoutPanel();
            pnlTabHost = new Panel();
            tlpBottom = new TableLayoutPanel();

            lblTitle = new Label();
            lblSubtitle = new Label();
            lblDate = new Label();
            dtpReportDate = new DateTimePicker();
            btnToday = UiTheme.CreateSecondaryButton("Hôm nay");
            btnYesterday = UiTheme.CreateSecondaryButton("Hôm qua");
            btnRunReport = UiTheme.CreatePrimaryButton("Xem báo cáo");

            pnlOrdersCard = new RoundedPanel();
            lblOrdersHeading = new Label();
            lblTotalOrders = new Label();
            lblOrdersSub = new Label();

            pnlRevenueCard = new RoundedPanel();
            lblRevenueHeading = new Label();
            lblTotalRevenue = new AmountPill();
            lblRevenueSub = new Label();

            pnlBestCard = new RoundedPanel();
            lblBestHeading = new Label();
            lblBestSeller = new Label();
            lblBestSub = new Label();

            btnTabDailyOrders = UiTheme.CreatePrimaryButton("Đơn hàng trong ngày");
            btnTabCashierRevenue = UiTheme.CreateSecondaryButton("Doanh thu theo thu ngân");

            pnlOrderListCard = new RoundedPanel();
            lblOrderListTitle = new Label();
            lblOrderListHint = new Label();
            btnCancelOrder = UiTheme.CreateDangerButton("Hủy đơn & Hoàn kho");
            dgvOrders = new DataGridView();

            pnlOrderDetailCard = new RoundedPanel();
            lblOrderDetailTitle = new Label();
            lblOrderDetailSub = new Label();
            dgvOrderItems = new DataGridView();

            pnlCashierRevenueCard = new RoundedPanel();
            lblCashierRevTitle = new Label();
            lblCashierRevSub = new Label();
            lblCashierGrandTotal = new Label();
            dgvCashierRevenue = new DataGridView();

            tlpRoot.SuspendLayout();
            pnlHeaderCard.SuspendLayout();
            tlpKpi.SuspendLayout();
            tlpTabs.SuspendLayout();
            pnlTabHost.SuspendLayout();
            tlpBottom.SuspendLayout();
            pnlOrdersCard.SuspendLayout();
            pnlRevenueCard.SuspendLayout();
            pnlBestCard.SuspendLayout();
            pnlOrderListCard.SuspendLayout();
            pnlOrderDetailCard.SuspendLayout();
            pnlCashierRevenueCard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).BeginInit();
            ((System.ComponentModel.ISupportInitialize)dgvCashierRevenue).BeginInit();
            SuspendLayout();

            // Root: Header (88px) + 3 KPI Cards (148px) + Tab Switcher (46px) + Content Area (100%)
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.RowCount = 4;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 88F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 148F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.BackColor = UiTheme.WorkspaceBg;
            tlpRoot.Controls.Add(pnlHeaderCard, 0, 0);
            tlpRoot.Controls.Add(tlpKpi, 0, 1);
            tlpRoot.Controls.Add(tlpTabs, 0, 2);
            tlpRoot.Controls.Add(pnlTabHost, 0, 3);

            // Header & Date Filter Card
            pnlHeaderCard.Dock = DockStyle.Fill;
            pnlHeaderCard.Margin = new Padding(0, 0, 0, 10);
            pnlHeaderCard.Padding = new Padding(20, 10, 20, 10);

            var tlpHeader = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 6,
                RowCount = 2,
                BackColor = UiTheme.CardBg
            };
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 10F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 15F));
            tlpHeader.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 13F));
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 58F));
            tlpHeader.RowStyles.Add(new RowStyle(SizeType.Percent, 42F));

            lblTitle.Dock = DockStyle.Fill;
            lblTitle.Font = UiTheme.FontTitle;
            lblTitle.ForeColor = UiTheme.TextPrimary;
            lblTitle.TextAlign = ContentAlignment.BottomLeft;
            tlpHeader.Controls.Add(lblTitle, 0, 0);

            lblSubtitle.Dock = DockStyle.Fill;
            lblSubtitle.Font = UiTheme.FontBody;
            lblSubtitle.ForeColor = UiTheme.TextSecondary;
            lblSubtitle.TextAlign = ContentAlignment.TopLeft;
            lblSubtitle.UseMnemonic = false;
            tlpHeader.Controls.Add(lblSubtitle, 0, 1);

            btnToday.Dock = DockStyle.Fill;
            btnToday.Margin = new Padding(4, 8, 4, 8);
            btnToday.Click += btnToday_Click;
            tlpHeader.Controls.Add(btnToday, 1, 0);
            tlpHeader.SetRowSpan(btnToday, 2);

            btnYesterday.Dock = DockStyle.Fill;
            btnYesterday.Margin = new Padding(4, 8, 8, 8);
            btnYesterday.Click += btnYesterday_Click;
            tlpHeader.Controls.Add(btnYesterday, 2, 0);
            tlpHeader.SetRowSpan(btnYesterday, 2);

            lblDate.Dock = DockStyle.Fill;
            lblDate.Font = UiTheme.FontLabel;
            lblDate.ForeColor = UiTheme.TextSecondary;
            lblDate.TextAlign = ContentAlignment.MiddleRight;
            tlpHeader.Controls.Add(lblDate, 3, 0);
            tlpHeader.SetRowSpan(lblDate, 2);

            dtpReportDate.Dock = DockStyle.Fill;
            dtpReportDate.Format = DateTimePickerFormat.Short;
            dtpReportDate.Font = new Font("Segoe UI", 10.5F);
            dtpReportDate.Margin = new Padding(6, 12, 8, 10);
            tlpHeader.Controls.Add(dtpReportDate, 4, 0);
            tlpHeader.SetRowSpan(dtpReportDate, 2);

            btnRunReport.Dock = DockStyle.Fill;
            btnRunReport.Margin = new Padding(0, 8, 0, 8);
            btnRunReport.Click += btnRunReport_Click;
            tlpHeader.Controls.Add(btnRunReport, 5, 0);
            tlpHeader.SetRowSpan(btnRunReport, 2);

            pnlHeaderCard.Controls.Add(tlpHeader);

            // 3 KPI Cards
            tlpKpi.Dock = DockStyle.Fill;
            tlpKpi.ColumnCount = 3;
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpKpi.RowCount = 1;
            tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKpi.BackColor = UiTheme.WorkspaceBg;
            tlpKpi.Margin = new Padding(0, 0, 0, 8);

            BuildKpiCard(pnlOrdersCard, lblOrdersHeading, lblOrdersSub, UiTheme.InfoText, UiTheme.InfoBg, new Padding(0, 0, 8, 0), out var tlpC1);
            lblTotalOrders.Dock = DockStyle.Fill;
            lblTotalOrders.Font = new Font("Segoe UI", 24F, FontStyle.Bold);
            lblTotalOrders.ForeColor = UiTheme.InfoText;
            lblTotalOrders.TextAlign = ContentAlignment.MiddleLeft;
            lblTotalOrders.Text = "0";
            tlpC1.Controls.Add(lblTotalOrders, 0, 1);
            tlpKpi.Controls.Add(pnlOrdersCard, 0, 0);

            BuildKpiCard(pnlRevenueCard, lblRevenueHeading, lblRevenueSub, UiTheme.AccentText, UiTheme.AccentSoft, new Padding(4, 0, 4, 0), out var tlpC2);
            lblTotalRevenue.Dock = DockStyle.Fill;
            lblTotalRevenue.Margin = new Padding(0, 6, 0, 6);
            lblTotalRevenue.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            lblTotalRevenue.Text = "0 đ";
            tlpC2.Controls.Add(lblTotalRevenue, 0, 1);
            tlpKpi.Controls.Add(pnlRevenueCard, 1, 0);

            BuildKpiCard(pnlBestCard, lblBestHeading, lblBestSub, UiTheme.SuccessText, UiTheme.SuccessBg, new Padding(8, 0, 0, 0), out var tlpC3);
            lblBestSeller.Dock = DockStyle.Fill;
            lblBestSeller.Font = new Font("Segoe UI", 14.5F, FontStyle.Bold);
            lblBestSeller.ForeColor = UiTheme.SuccessText;
            lblBestSeller.TextAlign = ContentAlignment.MiddleLeft;
            lblBestSeller.AutoEllipsis = true;
            lblBestSeller.UseMnemonic = false;
            lblBestSeller.Text = "—";
            tlpC3.Controls.Add(lblBestSeller, 0, 1);
            tlpKpi.Controls.Add(pnlBestCard, 2, 0);

            // Segmented Tab Switcher (Đơn hàng trong ngày | Doanh thu theo thu ngân)
            tlpTabs.Dock = DockStyle.Fill;
            tlpTabs.ColumnCount = 3;
            tlpTabs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 210F));
            tlpTabs.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 224F));
            tlpTabs.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpTabs.RowCount = 1;
            tlpTabs.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpTabs.BackColor = UiTheme.WorkspaceBg;
            tlpTabs.Margin = new Padding(0, 0, 0, 8);

            btnTabDailyOrders.Dock = DockStyle.Fill;
            btnTabDailyOrders.Margin = new Padding(0, 0, 8, 0);
            btnTabDailyOrders.Click += btnTabDailyOrders_Click;
            tlpTabs.Controls.Add(btnTabDailyOrders, 0, 0);

            btnTabCashierRevenue.Dock = DockStyle.Fill;
            btnTabCashierRevenue.Margin = new Padding(0);
            btnTabCashierRevenue.Click += btnTabCashierRevenue_Click;
            tlpTabs.Controls.Add(btnTabCashierRevenue, 1, 0);

            // Tab Host Panel
            pnlTabHost.Dock = DockStyle.Fill;
            pnlTabHost.BackColor = UiTheme.WorkspaceBg;
            pnlTabHost.Margin = new Padding(0);
            pnlTabHost.Controls.Add(pnlCashierRevenueCard);
            pnlTabHost.Controls.Add(tlpBottom);

            // Tab 1: Shift Handover Reconciliation (65% Orders List / 35% Order Details)
            tlpBottom.Dock = DockStyle.Fill;
            tlpBottom.ColumnCount = 2;
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 65F));
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 35F));
            tlpBottom.RowCount = 1;
            tlpBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBottom.BackColor = UiTheme.WorkspaceBg;
            tlpBottom.Margin = new Padding(0);
            tlpBottom.Controls.Add(pnlOrderListCard, 0, 0);
            tlpBottom.Controls.Add(pnlOrderDetailCard, 1, 0);

            // Left Card: Orders List + Cancel & Restock Button (Manager only)
            pnlOrderListCard.Dock = DockStyle.Fill;
            pnlOrderListCard.Margin = new Padding(0, 0, 10, 0);
            pnlOrderListCard.Padding = new Padding(16, 12, 16, 14);

            var tlpOrders = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                BackColor = UiTheme.CardBg
            };
            tlpOrders.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpOrders.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 186F));
            tlpOrders.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));
            tlpOrders.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpOrders.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblOrderListTitle.Dock = DockStyle.Fill;
            lblOrderListTitle.Font = UiTheme.FontSection;
            lblOrderListTitle.ForeColor = UiTheme.TextPrimary;
            lblOrderListTitle.TextAlign = ContentAlignment.MiddleLeft;
            tlpOrders.Controls.Add(lblOrderListTitle, 0, 0);

            lblOrderListHint.Dock = DockStyle.Fill;
            lblOrderListHint.Font = UiTheme.FontSmall;
            lblOrderListHint.ForeColor = UiTheme.TextSecondary;
            lblOrderListHint.TextAlign = ContentAlignment.TopLeft;
            tlpOrders.Controls.Add(lblOrderListHint, 0, 1);

            btnCancelOrder.Dock = DockStyle.Fill;
            btnCancelOrder.Margin = new Padding(8, 2, 0, 4);
            btnCancelOrder.Click += btnCancelOrder_Click;
            tlpOrders.Controls.Add(btnCancelOrder, 1, 0);
            tlpOrders.SetRowSpan(btnCancelOrder, 2);

            UiTheme.StyleDataGridView(dgvOrders);
            dgvOrders.AutoGenerateColumns = false;
            dgvOrders.ReadOnly = true;
            dgvOrders.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvOrders.Dock = DockStyle.Fill;
            dgvOrders.Margin = new Padding(0, 8, 0, 0);
            dgvOrders.SelectionChanged += dgvOrders_SelectionChanged;
            tlpOrders.Controls.Add(dgvOrders, 0, 2);
            tlpOrders.SetColumnSpan(dgvOrders, 2);
            pnlOrderListCard.Controls.Add(tlpOrders);

            // Right Card: Selected Order Item Details
            pnlOrderDetailCard.Dock = DockStyle.Fill;
            pnlOrderDetailCard.Margin = new Padding(0);
            pnlOrderDetailCard.Padding = new Padding(16, 12, 16, 14);

            var tlpDetail = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = UiTheme.CardBg
            };
            tlpDetail.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpDetail.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblOrderDetailTitle.Dock = DockStyle.Fill;
            lblOrderDetailTitle.Font = UiTheme.FontSection;
            lblOrderDetailTitle.ForeColor = UiTheme.TextPrimary;
            lblOrderDetailTitle.TextAlign = ContentAlignment.MiddleLeft;
            tlpDetail.Controls.Add(lblOrderDetailTitle, 0, 0);

            lblOrderDetailSub.Dock = DockStyle.Fill;
            lblOrderDetailSub.Font = UiTheme.FontSmall;
            lblOrderDetailSub.ForeColor = UiTheme.AccentText;
            lblOrderDetailSub.TextAlign = ContentAlignment.TopLeft;
            lblOrderDetailSub.UseMnemonic = false;
            tlpDetail.Controls.Add(lblOrderDetailSub, 0, 1);

            UiTheme.StyleDataGridView(dgvOrderItems);
            dgvOrderItems.AutoGenerateColumns = false;
            dgvOrderItems.ReadOnly = true;
            dgvOrderItems.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvOrderItems.Dock = DockStyle.Fill;
            dgvOrderItems.Margin = new Padding(0, 8, 0, 0);
            tlpDetail.Controls.Add(dgvOrderItems, 0, 2);
            pnlOrderDetailCard.Controls.Add(tlpDetail);

            // Tab 2: Revenue by Cashier Card
            pnlCashierRevenueCard.Dock = DockStyle.Fill;
            pnlCashierRevenueCard.Margin = new Padding(0);
            pnlCashierRevenueCard.Padding = new Padding(18, 12, 18, 14);
            pnlCashierRevenueCard.Visible = false;

            var tlpCashier = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 3,
                BackColor = UiTheme.CardBg
            };
            tlpCashier.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 68F));
            tlpCashier.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 32F));
            tlpCashier.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));
            tlpCashier.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
            tlpCashier.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblCashierRevTitle.Dock = DockStyle.Fill;
            lblCashierRevTitle.Font = UiTheme.FontSection;
            lblCashierRevTitle.ForeColor = UiTheme.TextPrimary;
            lblCashierRevTitle.TextAlign = ContentAlignment.MiddleLeft;
            tlpCashier.Controls.Add(lblCashierRevTitle, 0, 0);

            lblCashierRevSub.Dock = DockStyle.Fill;
            lblCashierRevSub.Font = UiTheme.FontSmall;
            lblCashierRevSub.ForeColor = UiTheme.TextSecondary;
            lblCashierRevSub.TextAlign = ContentAlignment.TopLeft;
            tlpCashier.Controls.Add(lblCashierRevSub, 0, 1);

            lblCashierGrandTotal.Dock = DockStyle.Fill;
            lblCashierGrandTotal.Font = UiTheme.FontLabel;
            lblCashierGrandTotal.ForeColor = UiTheme.AccentText;
            lblCashierGrandTotal.BackColor = UiTheme.AccentSoft;
            lblCashierGrandTotal.TextAlign = ContentAlignment.MiddleCenter;
            lblCashierGrandTotal.Margin = new Padding(8, 4, 0, 6);
            tlpCashier.Controls.Add(lblCashierGrandTotal, 1, 0);
            tlpCashier.SetRowSpan(lblCashierGrandTotal, 2);

            UiTheme.StyleDataGridView(dgvCashierRevenue);
            dgvCashierRevenue.AutoGenerateColumns = false;
            dgvCashierRevenue.ReadOnly = true;
            dgvCashierRevenue.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.False;
            dgvCashierRevenue.Dock = DockStyle.Fill;
            dgvCashierRevenue.Margin = new Padding(0, 8, 0, 0);
            tlpCashier.Controls.Add(dgvCashierRevenue, 0, 2);
            tlpCashier.SetColumnSpan(dgvCashierRevenue, 2);
            pnlCashierRevenueCard.Controls.Add(tlpCashier);

            // FormQuickReport
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = UiTheme.WorkspaceBg;
            ClientSize = new Size(1180, 680);
            Controls.Add(tlpRoot);
            Font = UiTheme.FontBody;
            Name = "FormQuickReport";
            Text = "Báo cáo";
            Load += FormQuickReport_Load;

            ((System.ComponentModel.ISupportInitialize)dgvCashierRevenue).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrderItems).EndInit();
            ((System.ComponentModel.ISupportInitialize)dgvOrders).EndInit();
            pnlCashierRevenueCard.ResumeLayout(false);
            pnlOrderDetailCard.ResumeLayout(false);
            pnlOrderListCard.ResumeLayout(false);
            pnlBestCard.ResumeLayout(false);
            pnlRevenueCard.ResumeLayout(false);
            pnlOrdersCard.ResumeLayout(false);
            tlpBottom.ResumeLayout(false);
            pnlTabHost.ResumeLayout(false);
            tlpTabs.ResumeLayout(false);
            tlpKpi.ResumeLayout(false);
            pnlHeaderCard.ResumeLayout(false);
            tlpRoot.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void BuildKpiCard(
            RoundedPanel card,
            Label lblHeading,
            Label lblSub,
            Color badgeFg,
            Color badgeBg,
            Padding margin,
            out TableLayoutPanel inner)
        {
            card.Dock = DockStyle.Fill;
            card.Margin = margin;
            card.Padding = new Padding(18, 12, 18, 10);

            inner = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = UiTheme.CardBg
            };
            inner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
            inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));

            lblHeading.Dock = DockStyle.Left;
            lblHeading.AutoSize = true;
            lblHeading.Font = UiTheme.FontLabel;
            lblHeading.ForeColor = badgeFg;
            lblHeading.BackColor = badgeBg;
            lblHeading.Padding = new Padding(10, 3, 10, 3);
            lblHeading.TextAlign = ContentAlignment.MiddleLeft;
            inner.Controls.Add(lblHeading, 0, 0);

            lblSub.Dock = DockStyle.Fill;
            lblSub.Font = UiTheme.FontSmall;
            lblSub.ForeColor = UiTheme.TextSecondary;
            lblSub.TextAlign = ContentAlignment.BottomLeft;
            inner.Controls.Add(lblSub, 0, 2);

            card.Controls.Add(inner);
        }

        private TableLayoutPanel tlpRoot = null!;
        private RoundedPanel pnlHeaderCard = null!;
        private TableLayoutPanel tlpKpi = null!;
        private TableLayoutPanel tlpTabs = null!;
        private Panel pnlTabHost = null!;
        private TableLayoutPanel tlpBottom = null!;

        private Label lblTitle = null!;
        private Label lblSubtitle = null!;
        private Label lblDate = null!;
        private DateTimePicker dtpReportDate = null!;
        private RoundedButton btnToday = null!;
        private RoundedButton btnYesterday = null!;
        private RoundedButton btnRunReport = null!;

        private RoundedPanel pnlOrdersCard = null!;
        private Label lblOrdersHeading = null!;
        private Label lblTotalOrders = null!;
        private Label lblOrdersSub = null!;

        private RoundedPanel pnlRevenueCard = null!;
        private Label lblRevenueHeading = null!;
        private AmountPill lblTotalRevenue = null!;
        private Label lblRevenueSub = null!;

        private RoundedPanel pnlBestCard = null!;
        private Label lblBestHeading = null!;
        private Label lblBestSeller = null!;
        private Label lblBestSub = null!;

        private RoundedButton btnTabDailyOrders = null!;
        private RoundedButton btnTabCashierRevenue = null!;

        private RoundedPanel pnlOrderListCard = null!;
        private Label lblOrderListTitle = null!;
        private Label lblOrderListHint = null!;
        private RoundedButton btnCancelOrder = null!;
        private DataGridView dgvOrders = null!;

        private RoundedPanel pnlOrderDetailCard = null!;
        private Label lblOrderDetailTitle = null!;
        private Label lblOrderDetailSub = null!;
        private DataGridView dgvOrderItems = null!;

        private RoundedPanel pnlCashierRevenueCard = null!;
        private Label lblCashierRevTitle = null!;
        private Label lblCashierRevSub = null!;
        private Label lblCashierGrandTotal = null!;
        private DataGridView dgvCashierRevenue = null!;
    }
}
