using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form, ILocalizableForm
    {
        private List<QuickReportOrderDto> _orders = new();
        private List<CashierRevenueRowDto> _cashierRows = new();
        private decimal _cashierGrandTotal;
        private bool _showingCashierTab;

        public FormQuickReport()
        {
            InitializeComponent();
        }

        private async void FormQuickReport_Load(object? sender, EventArgs e)
        {
            bool isAdmin = string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase);
            btnCancelOrder.IsDenied = !isAdmin;

            SetupColumns();
            SwitchReportTab(showCashierRevenue: false);
            ApplyLanguage();
            await RunReportAsync();
        }

        private void SetupColumns()
        {
            dgvOrders.Columns.Clear();
            AddCol(dgvOrders, "OrderId", AppLanguage.T("rep.col_order_id"), 10, DataGridViewContentAlignment.MiddleCenter);
            AddCol(dgvOrders, "TimeDisplay", AppLanguage.T("rep.col_time"), 10, DataGridViewContentAlignment.MiddleCenter);
            AddCol(dgvOrders, "CashierName", AppLanguage.T("rep.col_cashier"), 18);
            AddCol(dgvOrders, "CustomerName", AppLanguage.T("rep.col_customer"), 20);
            AddCol(dgvOrders, "ItemCount", AppLanguage.T("rep.col_items"), 10, DataGridViewContentAlignment.MiddleRight, "N0");
            AddCol(dgvOrders, "TotalAmount", AppLanguage.T("rep.col_total"), 16, DataGridViewContentAlignment.MiddleRight, "N0");
            AddCol(dgvOrders, "Status", AppLanguage.T("rep.col_status"), 16, DataGridViewContentAlignment.MiddleCenter);

            dgvOrderItems.Columns.Clear();
            AddCol(dgvOrderItems, "ProductName", AppLanguage.T("rep.col_product"), 44);
            AddCol(dgvOrderItems, "Quantity", AppLanguage.T("rep.col_qty"), 12, DataGridViewContentAlignment.MiddleRight, "N0");
            AddCol(dgvOrderItems, "UnitPrice", AppLanguage.T("rep.col_price"), 21, DataGridViewContentAlignment.MiddleRight, "N0");
            AddCol(dgvOrderItems, "LineTotal", AppLanguage.T("rep.col_line_total"), 23, DataGridViewContentAlignment.MiddleRight, "N0");

            dgvCashierRevenue.Columns.Clear();
            AddCol(dgvCashierRevenue, "CashierUsername", AppLanguage.T("rep.col_cashier_acc"), 30);
            AddCol(dgvCashierRevenue, "TotalOrders", AppLanguage.T("rep.col_cashier_orders"), 20, DataGridViewContentAlignment.MiddleRight, "N0");
            AddCol(dgvCashierRevenue, "TotalRevenue", AppLanguage.T("rep.col_cashier_rev"), 28, DataGridViewContentAlignment.MiddleRight, "N0");
            AddCol(dgvCashierRevenue, "TotalPointsAwarded", AppLanguage.T("rep.col_cashier_pts"), 22, DataGridViewContentAlignment.MiddleRight, "N0");
        }

        private static void AddCol(
            DataGridView grid,
            string prop,
            string header,
            float weight,
            DataGridViewContentAlignment align = DataGridViewContentAlignment.MiddleLeft,
            string? format = null)
        {
            var col = new DataGridViewTextBoxColumn
            {
                Name = prop,
                DataPropertyName = prop,
                HeaderText = header,
                FillWeight = weight,
                ReadOnly = true
            };
            col.DefaultCellStyle.Alignment = align;
            if (format != null) col.DefaultCellStyle.Format = format;
            grid.Columns.Add(col);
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

            btnTabDailyOrders.Text = AppLanguage.T("rep.tab_daily");
            btnTabCashierRevenue.Text = AppLanguage.T("rep.tab_cashier");
            btnCancelOrder.Text = AppLanguage.T("rep.cancel_btn");

            lblOrderListTitle.Text = AppLanguage.T("rep.orders_title");
            lblOrderListHint.Text = AppLanguage.T("rep.orders_hint");
            lblOrderDetailTitle.Text = AppLanguage.T("rep.detail_title");

            lblCashierRevTitle.Text = AppLanguage.T("rep.cashier_title");
            lblCashierRevSub.Text = AppLanguage.T("rep.cashier_sub");
            UpdateCashierGrandTotalLabel();

            if (dgvOrders.Columns.Count > 0)
            {
                dgvOrders.Columns["OrderId"]!.HeaderText = AppLanguage.T("rep.col_order_id");
                dgvOrders.Columns["TimeDisplay"]!.HeaderText = AppLanguage.T("rep.col_time");
                dgvOrders.Columns["CashierName"]!.HeaderText = AppLanguage.T("rep.col_cashier");
                dgvOrders.Columns["CustomerName"]!.HeaderText = AppLanguage.T("rep.col_customer");
                dgvOrders.Columns["ItemCount"]!.HeaderText = AppLanguage.T("rep.col_items");
                dgvOrders.Columns["TotalAmount"]!.HeaderText = AppLanguage.T("rep.col_total");
                dgvOrders.Columns["Status"]!.HeaderText = AppLanguage.T("rep.col_status");
            }

            if (dgvOrderItems.Columns.Count > 0)
            {
                dgvOrderItems.Columns["ProductName"]!.HeaderText = AppLanguage.T("rep.col_product");
                dgvOrderItems.Columns["Quantity"]!.HeaderText = AppLanguage.T("rep.col_qty");
                dgvOrderItems.Columns["UnitPrice"]!.HeaderText = AppLanguage.T("rep.col_price");
                dgvOrderItems.Columns["LineTotal"]!.HeaderText = AppLanguage.T("rep.col_line_total");
            }

            if (dgvCashierRevenue.Columns.Count > 0)
            {
                dgvCashierRevenue.Columns["CashierUsername"]!.HeaderText = AppLanguage.T("rep.col_cashier_acc");
                dgvCashierRevenue.Columns["TotalOrders"]!.HeaderText = AppLanguage.T("rep.col_cashier_orders");
                dgvCashierRevenue.Columns["TotalRevenue"]!.HeaderText = AppLanguage.T("rep.col_cashier_rev");
                dgvCashierRevenue.Columns["TotalPointsAwarded"]!.HeaderText = AppLanguage.T("rep.col_cashier_pts");
            }

            UpdateSelectedOrderDetail();
        }

        private void btnTabDailyOrders_Click(object? sender, EventArgs e) => SwitchReportTab(showCashierRevenue: false);

        private void btnTabCashierRevenue_Click(object? sender, EventArgs e) => SwitchReportTab(showCashierRevenue: true);

        private void SwitchReportTab(bool showCashierRevenue)
        {
            _showingCashierTab = showCashierRevenue;
            StyleTabButton(btnTabDailyOrders, active: !_showingCashierTab);
            StyleTabButton(btnTabCashierRevenue, active: _showingCashierTab);
            pnlCashierRevenueCard.Visible = _showingCashierTab;
            tlpBottom.Visible = !_showingCashierTab;
        }

        private static void StyleTabButton(RoundedButton btn, bool active)
        {
            btn.FillColor = active ? UiTheme.Accent : UiTheme.CardBg;
            btn.HoverColor = active ? UiTheme.AccentHover : UiTheme.HeaderBg;
            btn.TextColor = active ? Color.White : UiTheme.TextPrimary;
            btn.BorderColor = active ? UiTheme.Accent : UiTheme.InputBorder;
            btn.Invalidate();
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
            string role = (SessionManager.CurrentRole ?? string.Empty).Trim().ToUpperInvariant();
            if (role != "ADMIN" && role != "CASHIER")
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

                var report = await response.Content.ReadFromJsonAsync<QuickReportResponseDto>();
                if (report != null)
                {
                    string cur = AppLanguage.T("common.currency");
                    lblTotalOrders.Text = report.TotalOrders.ToString("N0");
                    lblTotalRevenue.Text = $"{report.TotalRevenue:N0} {cur}";
                    lblBestSeller.Text = string.IsNullOrWhiteSpace(report.BestSeller) ? AppLanguage.T("common.none") : report.BestSeller;

                    _orders = report.Orders ?? new();
                    dgvOrders.DataSource = _orders;
                    if (_orders.Count > 0)
                    {
                        dgvOrders.Rows[0].Selected = true;
                    }
                    UpdateSelectedOrderDetail();
                }

                await LoadCashierRevenueAsync();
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

        private async Task LoadCashierRevenueAsync()
        {
            var response = await ApiClientService.CreateClient().GetAsync("reports/revenue-by-cashier");
            if (!response.IsSuccessStatusCode) return;

            var payload = await response.Content.ReadFromJsonAsync<CashierRevenueReportResponseDto>();
            if (payload == null) return;

            _cashierRows = payload.Data ?? new();
            _cashierGrandTotal = payload.GrandTotalRevenue;
            dgvCashierRevenue.DataSource = _cashierRows;
            UpdateCashierGrandTotalLabel();
        }

        private void UpdateCashierGrandTotalLabel()
        {
            lblCashierGrandTotal.Text = string.Format(
                AppLanguage.T("rep.cashier_grand_fmt"),
                _cashierGrandTotal.ToString("N0"),
                _cashierRows.Count);
        }

        private async void btnCancelOrder_Click(object? sender, EventArgs e)
        {
            bool isAdmin = string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase);
            if (btnCancelOrder.IsDenied || !isAdmin)
            {
                MessageBox.Show(AppLanguage.T("err.denied"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (dgvOrders.CurrentRow?.DataBoundItem is not QuickReportOrderDto order)
            {
                MessageBox.Show(AppLanguage.T("rep.cancel_select"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show(
                string.Format(AppLanguage.T("rep.cancel_confirm"), order.OrderId, order.TotalAmount.ToString("N0")),
                AppLanguage.T("common.confirm"),
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (confirm != DialogResult.Yes) return;

            btnCancelOrder.Enabled = false;
            try
            {
                var response = await ApiClientService.CreateClient().DeleteAsync($"checkout/cancel/{order.OrderId}");
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(
                        string.Format(AppLanguage.T("rep.cancel_done"), order.OrderId),
                        AppLanguage.T("common.notice"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    await RunReportAsync();
                }
                else
                {
                    MessageBox.Show(await ApiClientService.ReadErrorAsync(response), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch
            {
                MessageBox.Show(AppLanguage.T("err.connection"), AppLanguage.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnCancelOrder.Enabled = true;
            }
        }

        private void dgvOrders_SelectionChanged(object? sender, EventArgs e) => UpdateSelectedOrderDetail();

        private void UpdateSelectedOrderDetail()
        {
            if (dgvOrders.CurrentRow?.DataBoundItem is QuickReportOrderDto order)
            {
                var lineItems = (order.OrderDetails != null && order.OrderDetails.Count > 0)
                    ? order.OrderDetails
                    : (order.Items ?? new());
                lblOrderDetailSub.Text = string.Format(AppLanguage.T("rep.detail_selected"), order.OrderId, order.ItemCount);
                dgvOrderItems.DataSource = lineItems;
            }
            else
            {
                lblOrderDetailSub.Text = AppLanguage.T("rep.detail_empty");
                dgvOrderItems.DataSource = new List<QuickReportItemDto>();
            }
        }
    }

    public class QuickReportResponseDto
    {
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public string BestSeller { get; set; } = string.Empty;
        public List<QuickReportOrderDto> Orders { get; set; } = new();
    }

    public class QuickReportOrderDto
    {
        public int OrderId { get; set; }
        public DateTime OrderDate { get; set; }
        public string TimeDisplay => OrderDate.ToString("HH:mm");
        public string CashierName { get; set; } = string.Empty;
        public string CustomerName { get; set; } = string.Empty;
        public int ItemCount { get; set; }
        public decimal TotalAmount { get; set; }
        public string Status { get; set; } = string.Empty;
        public List<QuickReportItemDto> OrderDetails { get; set; } = new();
        public List<QuickReportItemDto> Items { get; set; } = new();
    }

    public class QuickReportItemDto
    {
        public int OrderDetailId { get; set; }
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public int Quantity { get; set; }
        public decimal UnitPrice { get; set; }
        public decimal LineTotal { get; set; }
    }

    public class CashierRevenueReportResponseDto
    {
        public bool Success { get; set; }
        public int TotalCashiers { get; set; }
        public decimal GrandTotalRevenue { get; set; }
        public List<CashierRevenueRowDto> Data { get; set; } = new();
    }

    public class CashierRevenueRowDto
    {
        public string CashierUsername { get; set; } = string.Empty;
        public int TotalOrders { get; set; }
        public decimal TotalRevenue { get; set; }
        public int TotalPointsAwarded { get; set; }
    }
}
