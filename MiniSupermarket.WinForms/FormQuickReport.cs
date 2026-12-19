using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form, ILocalizableForm
    {
        private int _lastOrders;
        private decimal _lastRevenue;
        private string _lastBest = string.Empty;

        public FormQuickReport()
        {
            InitializeComponent();
        }

        private async void FormQuickReport_Load(object? sender, EventArgs e)
        {
            ApplyLanguage();
            await RunReportAsync();
        }

        public void ApplyLanguage()
        {
            Text = AppLanguage.T("nav.reports");
            lblTitle.Text = AppLanguage.T("rep.title");
            lblSubtitle.Text = AppLanguage.T("rep.subtitle");
            lblDate.Text = AppLanguage.T("rep.date_label");
            btnToday.Text = AppLanguage.T("rep.today");
            btnYesterday.Text = AppLanguage.T("rep.yesterday");
            btnRunReport.Text = AppLanguage.T("rep.view");

            lblOrdersHeading.Text = AppLanguage.T("rep.total_orders");
            lblOrdersSub.Text = AppLanguage.T("rep.total_orders_sub");
            lblRevenueHeading.Text = AppLanguage.T("rep.total_revenue");
            lblRevenueSub.Text = AppLanguage.T("rep.total_revenue_sub");
            lblBestHeading.Text = AppLanguage.T("rep.best_seller");
            lblBestSub.Text = AppLanguage.T("rep.best_seller_sub");

            lblSummaryTitle.Text = AppLanguage.T("rep.summary_title");
            lblSumDateKey.Text = AppLanguage.T("rep.sum_date");
            lblSumStatusKey.Text = AppLanguage.T("rep.sum_status");
            lblSumOrdersKey.Text = AppLanguage.T("rep.sum_orders");
            lblSumAvgKey.Text = AppLanguage.T("rep.sum_avg");
            lblSumBestKey.Text = AppLanguage.T("rep.sum_best");

            lblGuideTitle.Text = AppLanguage.T("rep.guide_title");
            lblGuide1.Text = "•  " + AppLanguage.T("rep.guide_1");
            lblGuide2.Text = "•  " + AppLanguage.T("rep.guide_2");
            lblGuide3.Text = "•  " + AppLanguage.T("rep.guide_3");
            lblGuide4.Text = "•  " + AppLanguage.T("rep.guide_4");

            RenderSummary();
        }

        private async void btnToday_Click(object? sender, EventArgs e)
        {
            dtpReportDate.Value = DateTime.Today;
            await RunReportAsync();
        }

        private async void btnYesterday_Click(object? sender, EventArgs e)
        {
            dtpReportDate.Value = DateTime.Today.AddDays(-1);
            await RunReportAsync();
        }

        private async void btnRunReport_Click(object? sender, EventArgs e) => await RunReportAsync();

        private async Task RunReportAsync()
        {
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(AppLanguage.T("err.denied"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            btnRunReport.Enabled = false;
            try
            {
                string date = dtpReportDate.Value.ToString("yyyy-MM-dd");
                var response = await ApiClientService.CreateClient().GetAsync($"orders/quick-report?date={date}");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(await ApiClientService.ReadErrorAsync(response), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                int orders = 0;
                decimal revenue = 0;
                string best = string.Empty;
                foreach (var p in doc.RootElement.EnumerateObject())
                {
                    if (p.Name.Equals("totalOrders", StringComparison.OrdinalIgnoreCase)) orders = p.Value.GetInt32();
                    else if (p.Name.Equals("totalRevenue", StringComparison.OrdinalIgnoreCase)) revenue = p.Value.GetDecimal();
                    else if (p.Name.Equals("bestSeller", StringComparison.OrdinalIgnoreCase)) best = p.Value.GetString() ?? string.Empty;
                }

                _lastOrders = orders;
                _lastRevenue = revenue;
                _lastBest = best;
                RenderSummary();
            }
            catch
            {
                MessageBox.Show(AppLanguage.T("err.connection"), AppLanguage.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRunReport.Enabled = true;
            }
        }

        private void RenderSummary()
        {
            string cur = AppLanguage.T("common.currency");
            string bestDisplay = string.IsNullOrWhiteSpace(_lastBest) ? AppLanguage.T("common.none") : _lastBest;
            decimal avg = _lastOrders > 0 ? Math.Round(_lastRevenue / _lastOrders, 0) : 0m;

            lblTotalOrders.Text = _lastOrders.ToString("N0");
            lblTotalRevenue.Text = $"{_lastRevenue:N0} {cur}";
            lblBestSeller.Text = bestDisplay;

            lblSumDateVal.Text = dtpReportDate.Value.ToString("dd/MM/yyyy");
            lblSumStatusVal.Text = _lastOrders > 0 ? AppLanguage.T("rep.sum_status_ok") : AppLanguage.T("rep.sum_status_empty");
            lblSumStatusVal.ForeColor = _lastOrders > 0 ? UiTheme.SuccessText : UiTheme.TextSecondary;
            lblSumOrdersVal.Text = $"{_lastOrders:N0} {AppLanguage.T("rep.orders_unit")}";
            lblSumAvgVal.Text = $"{avg:N0} {cur}";
            lblSumBestVal.Text = bestDisplay;
        }
    }
}
