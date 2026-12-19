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

            pnlSummaryCard = new RoundedPanel();
            lblSummaryTitle = new Label();
            lblSumDateKey = new Label();
            lblSumDateVal = new Label();
            lblSumStatusKey = new Label();
            lblSumStatusVal = new Label();
            lblSumAvgKey = new Label();
            lblSumAvgVal = new Label();
            lblSumOrdersKey = new Label();
            lblSumOrdersVal = new Label();
            lblSumBestKey = new Label();
            lblSumBestVal = new Label();

            pnlGuideCard = new RoundedPanel();
            lblGuideTitle = new Label();
            lblGuide1 = new Label();
            lblGuide2 = new Label();
            lblGuide3 = new Label();
            lblGuide4 = new Label();

            tlpRoot.SuspendLayout();
            pnlHeaderCard.SuspendLayout();
            tlpKpi.SuspendLayout();
            tlpBottom.SuspendLayout();
            pnlOrdersCard.SuspendLayout();
            pnlRevenueCard.SuspendLayout();
            pnlBestCard.SuspendLayout();
            pnlSummaryCard.SuspendLayout();
            pnlGuideCard.SuspendLayout();
            SuspendLayout();

            // Root layout: Header + 3 KPI Cards + Balanced 2-column Bottom Section
            tlpRoot.Dock = DockStyle.Fill;
            tlpRoot.ColumnCount = 1;
            tlpRoot.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpRoot.RowCount = 3;
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 96F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Absolute, 200F));
            tlpRoot.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpRoot.BackColor = UiTheme.WorkspaceBg;
            tlpRoot.Controls.Add(pnlHeaderCard, 0, 0);
            tlpRoot.Controls.Add(tlpKpi, 0, 1);
            tlpRoot.Controls.Add(tlpBottom, 0, 2);

            // Header & Date Filter Card (with Today / Yesterday quick buttons)
            pnlHeaderCard.Dock = DockStyle.Fill;
            pnlHeaderCard.Margin = new Padding(0, 0, 0, 14);
            pnlHeaderCard.Padding = new Padding(20, 14, 20, 14);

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

            // 3 KPI Cards (equal 33.3%)
            tlpKpi.Dock = DockStyle.Fill;
            tlpKpi.ColumnCount = 3;
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.34F));
            tlpKpi.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpKpi.RowCount = 1;
            tlpKpi.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpKpi.BackColor = UiTheme.WorkspaceBg;
            tlpKpi.Margin = new Padding(0, 0, 0, 14);

            // Card 1: Total Orders
            BuildKpiCard(pnlOrdersCard, lblOrdersHeading, lblOrdersSub, UiTheme.InfoText, UiTheme.InfoBg, new Padding(0, 0, 10, 0), out var tlpC1);
            lblTotalOrders.Dock = DockStyle.Fill;
            lblTotalOrders.Font = new Font("Segoe UI", 28F, FontStyle.Bold);
            lblTotalOrders.ForeColor = UiTheme.InfoText;
            lblTotalOrders.TextAlign = ContentAlignment.MiddleLeft;
            lblTotalOrders.Text = "0";
            tlpC1.Controls.Add(lblTotalOrders, 0, 1);
            tlpKpi.Controls.Add(pnlOrdersCard, 0, 0);

            // Card 2: Total Revenue
            BuildKpiCard(pnlRevenueCard, lblRevenueHeading, lblRevenueSub, UiTheme.AccentText, UiTheme.AccentSoft, new Padding(6, 0, 6, 0), out var tlpC2);
            lblTotalRevenue.Dock = DockStyle.Fill;
            lblTotalRevenue.Margin = new Padding(0, 10, 0, 10);
            lblTotalRevenue.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
            lblTotalRevenue.Text = "0 đ";
            tlpC2.Controls.Add(lblTotalRevenue, 0, 1);
            tlpKpi.Controls.Add(pnlRevenueCard, 1, 0);

            // Card 3: Best Seller
            BuildKpiCard(pnlBestCard, lblBestHeading, lblBestSub, UiTheme.SuccessText, UiTheme.SuccessBg, new Padding(10, 0, 0, 0), out var tlpC3);
            lblBestSeller.Dock = DockStyle.Fill;
            lblBestSeller.Font = new Font("Segoe UI", 16.5F, FontStyle.Bold);
            lblBestSeller.ForeColor = UiTheme.SuccessText;
            lblBestSeller.TextAlign = ContentAlignment.MiddleLeft;
            lblBestSeller.AutoEllipsis = true;
            lblBestSeller.Text = "—";
            tlpC3.Controls.Add(lblBestSeller, 0, 1);
            tlpKpi.Controls.Add(pnlBestCard, 2, 0);

            // Bottom 2-column Section: 58% Shift Summary / 42% Operational Checklist
            tlpBottom.Dock = DockStyle.Fill;
            tlpBottom.ColumnCount = 2;
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 58F));
            tlpBottom.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 42F));
            tlpBottom.RowCount = 1;
            tlpBottom.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            tlpBottom.BackColor = UiTheme.WorkspaceBg;
            tlpBottom.Margin = new Padding(0);
            tlpBottom.Controls.Add(pnlSummaryCard, 0, 0);
            tlpBottom.Controls.Add(pnlGuideCard, 1, 0);

            // Left Bottom Card: Shift Summary Table
            pnlSummaryCard.Dock = DockStyle.Fill;
            pnlSummaryCard.Margin = new Padding(0, 0, 10, 0);
            pnlSummaryCard.Padding = new Padding(22, 18, 22, 18);

            var tlpSummary = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 2,
                RowCount = 7,
                BackColor = UiTheme.CardBg
            };
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 48F));
            tlpSummary.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 52F));
            tlpSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            for (int i = 0; i < 5; i++)
            {
                tlpSummary.RowStyles.Add(new RowStyle(SizeType.Absolute, 42F));
            }
            tlpSummary.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblSummaryTitle.Dock = DockStyle.Fill;
            lblSummaryTitle.Font = UiTheme.FontSection;
            lblSummaryTitle.ForeColor = UiTheme.TextPrimary;
            lblSummaryTitle.TextAlign = ContentAlignment.MiddleLeft;
            tlpSummary.Controls.Add(lblSummaryTitle, 0, 0);
            tlpSummary.SetColumnSpan(lblSummaryTitle, 2);

            AddSummaryRow(tlpSummary, 1, lblSumDateKey, lblSumDateVal, UiTheme.TextPrimary);
            AddSummaryRow(tlpSummary, 2, lblSumStatusKey, lblSumStatusVal, UiTheme.SuccessText);
            AddSummaryRow(tlpSummary, 3, lblSumOrdersKey, lblSumOrdersVal, UiTheme.InfoText);
            AddSummaryRow(tlpSummary, 4, lblSumAvgKey, lblSumAvgVal, UiTheme.AccentText);
            AddSummaryRow(tlpSummary, 5, lblSumBestKey, lblSumBestVal, UiTheme.TextPrimary);

            pnlSummaryCard.Controls.Add(tlpSummary);

            // Right Bottom Card: End-of-Shift Checklist
            pnlGuideCard.Dock = DockStyle.Fill;
            pnlGuideCard.Margin = new Padding(6, 0, 0, 0);
            pnlGuideCard.Padding = new Padding(22, 18, 22, 18);

            var tlpGuide = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 6,
                BackColor = UiTheme.CardBg
            };
            tlpGuide.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            tlpGuide.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            for (int i = 0; i < 4; i++)
            {
                tlpGuide.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
            }
            tlpGuide.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            lblGuideTitle.Dock = DockStyle.Fill;
            lblGuideTitle.Font = UiTheme.FontSection;
            lblGuideTitle.ForeColor = UiTheme.TextPrimary;
            lblGuideTitle.TextAlign = ContentAlignment.MiddleLeft;
            tlpGuide.Controls.Add(lblGuideTitle, 0, 0);

            foreach (var (lbl, idx) in new[] { (lblGuide1, 1), (lblGuide2, 2), (lblGuide3, 3), (lblGuide4, 4) })
            {
                lbl.Dock = DockStyle.Fill;
                lbl.Font = UiTheme.FontBody;
                lbl.ForeColor = UiTheme.TextSecondary;
                lbl.TextAlign = ContentAlignment.MiddleLeft;
                lbl.Padding = new Padding(4, 2, 0, 2);
                tlpGuide.Controls.Add(lbl, 0, idx);
            }

            pnlGuideCard.Controls.Add(tlpGuide);

            // FormQuickReport
            AutoScaleMode = AutoScaleMode.Dpi;
            BackColor = UiTheme.WorkspaceBg;
            ClientSize = new Size(1160, 660);
            Controls.Add(tlpRoot);
            Font = UiTheme.FontBody;
            Name = "FormQuickReport";
            Text = "Báo cáo";
            Load += FormQuickReport_Load;

            pnlGuideCard.ResumeLayout(false);
            pnlSummaryCard.ResumeLayout(false);
            pnlBestCard.ResumeLayout(false);
            pnlRevenueCard.ResumeLayout(false);
            pnlOrdersCard.ResumeLayout(false);
            tlpBottom.ResumeLayout(false);
            tlpKpi.ResumeLayout(false);
            pnlHeaderCard.ResumeLayout(false);
            tlpRoot.ResumeLayout(false);
            ResumeLayout(false);
        }

        private static void AddSummaryRow(TableLayoutPanel tlp, int rowIndex, Label keyLabel, Label valLabel, Color valColor)
        {
            keyLabel.Dock = DockStyle.Fill;
            keyLabel.Font = UiTheme.FontBody;
            keyLabel.ForeColor = UiTheme.TextSecondary;
            keyLabel.TextAlign = ContentAlignment.MiddleLeft;
            keyLabel.BackColor = rowIndex % 2 == 1 ? UiTheme.HeaderBg : UiTheme.CardBg;
            keyLabel.Padding = new Padding(10, 0, 8, 0);

            valLabel.Dock = DockStyle.Fill;
            valLabel.Font = UiTheme.FontLabel;
            valLabel.ForeColor = valColor;
            valLabel.TextAlign = ContentAlignment.MiddleRight;
            valLabel.BackColor = rowIndex % 2 == 1 ? UiTheme.HeaderBg : UiTheme.CardBg;
            valLabel.Padding = new Padding(8, 0, 10, 0);
            valLabel.AutoEllipsis = true;
            valLabel.Text = "—";

            tlp.Controls.Add(keyLabel, 0, rowIndex);
            tlp.Controls.Add(valLabel, 1, rowIndex);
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
            card.Padding = new Padding(22, 18, 22, 18);

            inner = new TableLayoutPanel
            {
                Dock = DockStyle.Fill,
                ColumnCount = 1,
                RowCount = 3,
                BackColor = UiTheme.CardBg
            };
            inner.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
            inner.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
            inner.RowStyles.Add(new RowStyle(SizeType.Absolute, 26F));

            lblHeading.Dock = DockStyle.Left;
            lblHeading.AutoSize = true;
            lblHeading.Font = UiTheme.FontLabel;
            lblHeading.ForeColor = badgeFg;
            lblHeading.BackColor = badgeBg;
            lblHeading.Padding = new Padding(10, 4, 10, 4);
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

        private RoundedPanel pnlSummaryCard = null!;
        private Label lblSummaryTitle = null!;
        private Label lblSumDateKey = null!;
        private Label lblSumDateVal = null!;
        private Label lblSumStatusKey = null!;
        private Label lblSumStatusVal = null!;
        private Label lblSumOrdersKey = null!;
        private Label lblSumOrdersVal = null!;
        private Label lblSumAvgKey = null!;
        private Label lblSumAvgVal = null!;
        private Label lblSumBestKey = null!;
        private Label lblSumBestVal = null!;

        private RoundedPanel pnlGuideCard = null!;
        private Label lblGuideTitle = null!;
        private Label lblGuide1 = null!;
        private Label lblGuide2 = null!;
        private Label lblGuide3 = null!;
        private Label lblGuide4 = null!;
    }
}
