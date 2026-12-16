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

        // Tạo một thẻ KPI: panel màu nền + nhãn tiêu đề nhỏ + nhãn giá trị lớn
        private static Panel MakeCard(Color color, string caption, Label valueLabel, string name, float fontSize)
        {
            var card = new Panel { BackColor = color, Dock = DockStyle.Fill, Margin = new Padding(8), Padding = new Padding(16) };
            var cap = new Label
            {
                Text = caption,
                Dock = DockStyle.Top,
                Height = 36,
                ForeColor = Color.White,
                Font = new Font("Segoe UI", 12F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleCenter
            };
            valueLabel.Name = name;
            valueLabel.Dock = DockStyle.Fill;
            valueLabel.ForeColor = Color.White;
            valueLabel.BackColor = color;
            valueLabel.Font = new Font("Segoe UI", fontSize, FontStyle.Bold);
            valueLabel.TextAlign = ContentAlignment.MiddleCenter;
            valueLabel.Text = "-";
            card.Controls.Add(valueLabel);
            card.Controls.Add(cap);
            return card;
        }

        private void InitializeComponent()
        {
            pnlFilter = new FlowLayoutPanel();
            lblDate = new Label();
            dtpReportDate = new DateTimePicker();
            btnRunReport = new Button();
            tlpCards = new TableLayoutPanel();
            lblTotalOrders = new Label();
            lblTotalRevenue = new Label();
            lblBestSeller = new Label();

            pnlFilter.SuspendLayout();
            tlpCards.SuspendLayout();
            SuspendLayout();

            // pnlFilter
            pnlFilter.BackColor = Color.White;
            pnlFilter.Controls.Add(lblDate);
            pnlFilter.Controls.Add(dtpReportDate);
            pnlFilter.Controls.Add(btnRunReport);
            pnlFilter.Dock = DockStyle.Top;
            pnlFilter.Height = 60;
            pnlFilter.Name = "pnlFilter";
            pnlFilter.Padding = new Padding(16, 14, 16, 0);

            lblDate.AutoSize = true;
            lblDate.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            lblDate.Margin = new Padding(0, 5, 8, 0);
            lblDate.Text = "Ngày báo cáo:";

            dtpReportDate.Font = new Font("Segoe UI", 10.5F);
            dtpReportDate.Format = DateTimePickerFormat.Custom;
            dtpReportDate.CustomFormat = "dd/MM/yyyy";
            dtpReportDate.Name = "dtpReportDate";
            dtpReportDate.Size = new Size(160, 25);
            dtpReportDate.Value = DateTime.Today;

            btnRunReport.BackColor = Color.FromArgb(37, 99, 235);
            btnRunReport.Cursor = Cursors.Hand;
            btnRunReport.FlatAppearance.BorderSize = 0;
            btnRunReport.FlatStyle = FlatStyle.Flat;
            btnRunReport.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            btnRunReport.ForeColor = Color.White;
            btnRunReport.Margin = new Padding(16, 0, 0, 0);
            btnRunReport.Name = "btnRunReport";
            btnRunReport.Size = new Size(140, 31);
            btnRunReport.Text = "Xem báo cáo";
            btnRunReport.UseVisualStyleBackColor = false;
            btnRunReport.Click += btnRunReport_Click;

            // tlpCards: 3 thẻ KPI
            tlpCards.ColumnCount = 3;
            for (int i = 0; i < 3; i++) tlpCards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 33.33F));
            tlpCards.Controls.Add(MakeCard(Color.FromArgb(37, 99, 235), "TỔNG SỐ HÓA ĐƠN", lblTotalOrders, "lblTotalOrders", 40F), 0, 0);
            tlpCards.Controls.Add(MakeCard(Color.FromArgb(22, 163, 74), "TỔNG DOANH THU", lblTotalRevenue, "lblTotalRevenue", 32F), 1, 0);
            tlpCards.Controls.Add(MakeCard(Color.FromArgb(234, 88, 12), "SẢN PHẨM BÁN CHẠY NHẤT", lblBestSeller, "lblBestSeller", 18F), 2, 0);
            tlpCards.Dock = DockStyle.Fill;
            tlpCards.Name = "tlpCards";
            tlpCards.Padding = new Padding(8, 24, 8, 24);
            tlpCards.RowCount = 1;
            tlpCards.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

            // FormQuickReport
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(244, 245, 247);
            ClientSize = new Size(1040, 640);
            Controls.Add(tlpCards);
            Controls.Add(pnlFilter);
            Name = "FormQuickReport";
            Text = "Báo cáo Doanh thu";
            Load += FormQuickReport_Load;

            tlpCards.ResumeLayout(false);
            pnlFilter.ResumeLayout(false);
            pnlFilter.PerformLayout();
            ResumeLayout(false);
        }

        private FlowLayoutPanel pnlFilter = null!;
        private Label lblDate = null!;
        private DateTimePicker dtpReportDate = null!;
        private Button btnRunReport = null!;
        private TableLayoutPanel tlpCards = null!;
        private Label lblTotalOrders = null!;
        private Label lblTotalRevenue = null!;
        private Label lblBestSeller = null!;
    }
}
