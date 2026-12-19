using System.ComponentModel;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormPOS : Form, ILocalizableForm
    {
        private readonly BindingList<CartItem> _cart = new();
        private List<ProductDto> _catalog = new();
        private string? _customerPhone;
        private decimal _total;

        public FormPOS()
        {
            InitializeComponent();
        }

        private async void FormPOS_Load(object? sender, EventArgs e)
        {
            SetupCatalogColumns();
            SetupCartColumns();
            dgvCart.DataSource = _cart;
            ApplyLanguage();
            RefreshTotals();
            await LoadCatalogAsync();
            txtBarcode.Focus();
        }

        public void ApplyLanguage()
        {
            Text = AppLanguage.T("nav.sales");
            lblScanTitle.Text = AppLanguage.T("sales.barcode_title");
            txtBarcode.PlaceholderText = AppLanguage.T("sales.barcode_placeholder");
            txtQuickSearch.PlaceholderText = AppLanguage.T("sales.quick_search_placeholder");
            btnQuickSearch.Text = AppLanguage.T("common.search");
            lblCatalogTitle.Text = AppLanguage.T("sales.catalog_title");
            lblCatalogHint.Text = AppLanguage.T("sales.catalog_hint");
            lblInvoiceTitle.Text = AppLanguage.T("sales.invoice_title");
            lblCustomerLabel.Text = AppLanguage.T("sales.customer_label");
            txtCustomerPhone.PlaceholderText = AppLanguage.T("sales.customer_placeholder");
            if (_customerPhone == null)
            {
                lblCustomerName.Text = AppLanguage.T("sales.walkin");
            }
            lblTotalCaption.Text = AppLanguage.T("sales.total_label");
            lblCashCaption.Text = AppLanguage.T("sales.cash_label");
            txtCashReceived.PlaceholderText = AppLanguage.T("sales.cash_placeholder");
            btnCashExact.Text = AppLanguage.T("sales.exact_cash");
            btnCheckout.Text = AppLanguage.T("sales.checkout");
            btnClearCart.Text = AppLanguage.T("sales.clear_cart");

            if (dgvCatalog.Columns.Count > 0)
            {
                dgvCatalog.Columns["Barcode"]!.HeaderText = AppLanguage.T("sales.col_barcode");
                dgvCatalog.Columns["ProductName"]!.HeaderText = AppLanguage.T("sales.col_name");
                dgvCatalog.Columns["Price"]!.HeaderText = AppLanguage.T("sales.col_price");
                dgvCatalog.Columns["StockQuantity"]!.HeaderText = AppLanguage.T("sales.col_stock");
                if (dgvCatalog.Columns["AddAction"] is DataGridViewButtonColumn addCol)
                {
                    addCol.Text = AppLanguage.T("sales.add_btn");
                }
            }

            if (dgvCart.Columns.Count > 0)
            {
                dgvCart.Columns["ProductName"]!.HeaderText = AppLanguage.T("sales.col_name");
                dgvCart.Columns["UnitPrice"]!.HeaderText = AppLanguage.T("sales.col_price");
                dgvCart.Columns["Quantity"]!.HeaderText = AppLanguage.T("sales.col_qty");
                dgvCart.Columns["LineTotal"]!.HeaderText = AppLanguage.T("sales.col_total");
            }

            RefreshTotals();
        }

        private void SetupCatalogColumns()
        {
            dgvCatalog.Columns.Clear();
            AddColumn(dgvCatalog, "Barcode", AppLanguage.T("sales.col_barcode"), 20, true);
            AddColumn(dgvCatalog, "ProductName", AppLanguage.T("sales.col_name"), 40, true);
            AddColumn(dgvCatalog, "Price", AppLanguage.T("sales.col_price"), 16, true, "N0");
            AddColumn(dgvCatalog, "StockQuantity", AppLanguage.T("sales.col_stock"), 10, true, "N0");

            var btnAddCol = new DataGridViewButtonColumn
            {
                Name = "AddAction",
                HeaderText = "",
                Text = AppLanguage.T("sales.add_btn"),
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = 86
            };
            btnAddCol.DefaultCellStyle.BackColor = UiTheme.Accent;
            btnAddCol.DefaultCellStyle.ForeColor = Color.White;
            btnAddCol.DefaultCellStyle.SelectionBackColor = UiTheme.AccentHover;
            btnAddCol.DefaultCellStyle.SelectionForeColor = Color.White;
            btnAddCol.DefaultCellStyle.Font = UiTheme.FontButton;
            btnAddCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvCatalog.Columns.Add(btnAddCol);
        }

        private void SetupCartColumns()
        {
            dgvCart.Columns.Clear();
            AddColumn(dgvCart, "ProductName", AppLanguage.T("sales.col_name"), 36, true);
            AddColumn(dgvCart, "UnitPrice", AppLanguage.T("sales.col_price"), 18, true, "N0");

            dgvCart.Columns.Add(CreateCartActionColumn("BtnMinus", "-", 32, UiTheme.HeaderBg, UiTheme.TextPrimary));

            var qtyCol = new DataGridViewTextBoxColumn
            {
                Name = "Quantity",
                DataPropertyName = "Quantity",
                HeaderText = AppLanguage.T("sales.col_qty"),
                FillWeight = 12,
                ReadOnly = false
            };
            qtyCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            qtyCol.DefaultCellStyle.Font = UiTheme.FontLabel;
            dgvCart.Columns.Add(qtyCol);

            dgvCart.Columns.Add(CreateCartActionColumn("BtnPlus", "+", 32, UiTheme.AccentSoft, UiTheme.AccentText));

            var totalCol = new DataGridViewTextBoxColumn
            {
                Name = "LineTotal",
                DataPropertyName = "LineTotal",
                HeaderText = AppLanguage.T("sales.col_total"),
                FillWeight = 22,
                ReadOnly = true
            };
            totalCol.DefaultCellStyle.Format = "N0";
            totalCol.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            totalCol.DefaultCellStyle.Font = UiTheme.FontLabel;
            dgvCart.Columns.Add(totalCol);

            dgvCart.Columns.Add(CreateCartActionColumn("BtnRemove", "X", 32, UiTheme.DangerBg, UiTheme.DangerText));
        }

        private static DataGridViewButtonColumn CreateCartActionColumn(string name, string text, int width, Color backColor, Color foreColor)
        {
            var col = new DataGridViewButtonColumn
            {
                Name = name,
                HeaderText = "",
                Text = text,
                UseColumnTextForButtonValue = true,
                FlatStyle = FlatStyle.Flat,
                AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
                Width = width
            };
            col.DefaultCellStyle.BackColor = backColor;
            col.DefaultCellStyle.ForeColor = foreColor;
            col.DefaultCellStyle.SelectionBackColor = backColor;
            col.DefaultCellStyle.SelectionForeColor = foreColor;
            col.DefaultCellStyle.Font = UiTheme.FontLabel;
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            col.DefaultCellStyle.Padding = new Padding(0);
            return col;
        }

        private static void AddColumn(DataGridView grid, string prop, string header, float weight, bool readOnly, string? format = null)
        {
            var col = new DataGridViewTextBoxColumn
            {
                Name = prop,
                DataPropertyName = prop,
                HeaderText = header,
                FillWeight = weight,
                ReadOnly = readOnly
            };
            if (format != null)
            {
                col.DefaultCellStyle.Format = format;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            grid.Columns.Add(col);
        }

        private async Task LoadCatalogAsync()
        {
            try
            {
                string search = txtQuickSearch.Text.Trim();
                string url = string.IsNullOrEmpty(search)
                    ? "products"
                    : "products?search=" + Uri.EscapeDataString(search);

                _catalog = await ApiClientService.CreateClient().GetFromJsonAsync<List<ProductDto>>(url) ?? new();
                dgvCatalog.DataSource = _catalog;
                dgvCatalog.ClearSelection();
            }
            catch
            {
                // Bỏ qua nếu tạm mất kết nối khi tải danh mục gợi ý
            }
        }

        private async void btnQuickSearch_Click(object? sender, EventArgs e) => await LoadCatalogAsync();

        private async void txtQuickSearch_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await LoadCatalogAsync();
            }
        }

        private void dgvCatalog_CellDoubleClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _catalog.Count) return;
            AddToCart(_catalog[e.RowIndex]);
        }

        private void dgvCatalog_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _catalog.Count) return;
            if (dgvCatalog.Columns[e.ColumnIndex].Name == "AddAction")
            {
                AddToCart(_catalog[e.RowIndex]);
            }
        }

        private void dgvCart_CellContentClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _cart.Count) return;
            string colName = dgvCart.Columns[e.ColumnIndex].Name;
            var item = _cart[e.RowIndex];

            if (colName == "BtnMinus")
            {
                if (item.Quantity <= 1)
                {
                    _cart.RemoveAt(e.RowIndex);
                }
                else
                {
                    item.Quantity--;
                    _cart.ResetBindings();
                }
                RefreshTotals();
            }
            else if (colName == "BtnPlus")
            {
                if (item.Quantity + 1 > item.StockQuantity)
                {
                    MessageBox.Show(
                        string.Format(AppLanguage.T("sales.out_of_stock"), item.ProductName, item.StockQuantity),
                        AppLanguage.T("common.warning"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                    return;
                }
                item.Quantity++;
                _cart.ResetBindings();
                RefreshTotals();
            }
            else if (colName == "BtnRemove")
            {
                _cart.RemoveAt(e.RowIndex);
                RefreshTotals();
            }
        }

        private void SetQuickCash(decimal amount)
        {
            txtCashReceived.Text = amount > 0 ? amount.ToString("N0") : string.Empty;
            UpdateChange();
        }

        // Phím tắt: F9 Thanh toán, F2 Mã vạch, F3 SĐT, Esc Hủy giỏ
        protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
        {
            switch (keyData)
            {
                case Keys.F9:
                    btnCheckout.PerformClick();
                    return true;
                case Keys.F2:
                    txtBarcode.Focus();
                    txtBarcode.SelectAll();
                    return true;
                case Keys.F3:
                    txtCustomerPhone.Focus();
                    txtCustomerPhone.SelectAll();
                    return true;
                case Keys.Escape:
                    btnClearCart.PerformClick();
                    return true;
            }

            return base.ProcessCmdKey(ref msg, keyData);
        }

        // Enter ở ô mã vạch: tra sản phẩm và thêm vào giỏ
        private async void txtBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;

            string barcode = txtBarcode.Text.Trim();
            if (barcode.Length == 0) return;

            try
            {
                var response = await ApiClientService.CreateClient().GetAsync($"products/barcode/{Uri.EscapeDataString(barcode)}");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(AppLanguage.T("sales.not_found"), AppLanguage.T("common.notice"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                    if (product != null) AddToCart(product);
                }
            }
            catch
            {
                MessageBox.Show(AppLanguage.T("err.connection"), AppLanguage.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                txtBarcode.Clear();
                txtBarcode.Focus();
            }
        }

        private void AddToCart(ProductDto product)
        {
            var item = _cart.FirstOrDefault(c => c.ProductId == product.ProductId);
            int newQty = (item?.Quantity ?? 0) + 1;

            if (newQty > product.StockQuantity)
            {
                MessageBox.Show(
                    string.Format(AppLanguage.T("sales.out_of_stock"), product.ProductName, product.StockQuantity),
                    AppLanguage.T("common.warning"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                return;
            }

            if (item == null)
            {
                _cart.Add(new CartItem
                {
                    ProductId = product.ProductId,
                    ProductName = product.ProductName,
                    UnitPrice = product.Price,
                    Quantity = 1,
                    StockQuantity = product.StockQuantity
                });
            }
            else
            {
                item.Quantity = newQty;
                _cart.ResetBindings();
            }

            RefreshTotals();
        }

        private void dgvCart_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _cart.Count) return;
            var item = _cart[e.RowIndex];

            if (item.Quantity <= 0)
            {
                item.Quantity = 1;
                MessageBox.Show(AppLanguage.T("sales.invalid_qty"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (item.Quantity > item.StockQuantity)
            {
                MessageBox.Show(
                    string.Format(AppLanguage.T("sales.out_of_stock"), item.ProductName, item.StockQuantity),
                    AppLanguage.T("common.warning"),
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning);
                item.Quantity = item.StockQuantity;
            }

            _cart.ResetBindings();
            RefreshTotals();
        }

        private void dgvCart_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Delete && dgvCart.CurrentRow != null && !dgvCart.IsCurrentCellInEditMode)
            {
                _cart.RemoveAt(dgvCart.CurrentRow.Index);
                RefreshTotals();
                e.Handled = true;
            }
        }

        private void RefreshTotals()
        {
            _total = _cart.Sum(c => c.LineTotal);
            int count = _cart.Sum(c => c.Quantity);
            lblItemCount.Text = string.Format(AppLanguage.T("sales.items_count"), count);
            lblTotalAmount.Text = $"{_total:N0} {AppLanguage.T("common.currency")}";
            UpdateChange();
        }

        private void txtCashReceived_TextChanged(object? sender, EventArgs e) => UpdateChange();

        private static decimal ParseMoney(string s)
        {
            string digits = new string(s.Where(char.IsDigit).ToArray());
            return decimal.TryParse(digits, out var v) ? v : 0m;
        }

        private void UpdateChange()
        {
            decimal cash = ParseMoney(txtCashReceived.Text);
            decimal change = cash - _total;
            string cur = AppLanguage.T("common.currency");
            lblChange.Text = change >= 0
                ? $"{AppLanguage.T("sales.change_label")}: {change:N0} {cur}"
                : $"{AppLanguage.T("sales.short_label")}: {-change:N0} {cur}";
            lblChange.ForeColor = change >= 0 ? UiTheme.SuccessText : UiTheme.DangerText;
        }

        private async void txtCustomerPhone_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await LookupCustomerAsync();
            txtBarcode.Focus();
        }

        private async Task LookupCustomerAsync()
        {
            string phone = txtCustomerPhone.Text.Trim();
            _customerPhone = null;
            lblCustomerName.Text = AppLanguage.T("sales.walkin");
            if (phone.Length == 0) return;

            try
            {
                var response = await ApiClientService.CreateClient().GetAsync($"customers/phone/{Uri.EscapeDataString(phone)}");
                if (response.IsSuccessStatusCode)
                {
                    var c = await response.Content.ReadFromJsonAsync<CustomerDto>();
                    if (c != null)
                    {
                        _customerPhone = c.PhoneNumber;
                        lblCustomerName.Text = string.Format(AppLanguage.T("sales.points_fmt"), c.CustomerName, c.MembershipRank, c.RewardPoints.ToString("N0"));
                    }
                }
                else if (response.StatusCode != HttpStatusCode.NotFound)
                {
                    MessageBox.Show(await ApiClientService.ReadErrorAsync(response), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch
            {
                MessageBox.Show(AppLanguage.T("err.connection"), AppLanguage.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show(AppLanguage.T("sales.empty_cart"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBarcode.Focus();
                return;
            }

            decimal cash = ParseMoney(txtCashReceived.Text);
            if (cash < _total)
            {
                MessageBox.Show(AppLanguage.T("sales.insufficient_cash"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCashReceived.Focus();
                return;
            }

            if (txtCustomerPhone.Text.Trim().Length > 0 && _customerPhone == null)
            {
                await LookupCustomerAsync();
            }

            var payload = new
            {
                CashierUsername = SessionManager.CurrentUsername,
                CustomerPhone = _customerPhone,
                Items = _cart.Select(c => new { c.ProductId, c.Quantity, c.UnitPrice }).ToList()
            };

            btnCheckout.Enabled = false;
            try
            {
                var response = await ApiClientService.CreateClient().PostAsJsonAsync("orders/checkout", payload);
                if (response.IsSuccessStatusCode)
                {
                    using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                    string orderId = "";
                    foreach (var p in doc.RootElement.EnumerateObject())
                    {
                        if (p.Name.Equals("orderId", StringComparison.OrdinalIgnoreCase)) orderId = p.Value.ToString();
                    }

                    MessageBox.Show(
                        string.Format(AppLanguage.T("sales.success"), orderId, _total.ToString("N0"), (cash - _total).ToString("N0")),
                        AppLanguage.T("common.notice"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                    ResetCart();
                    await LoadCatalogAsync();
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
                btnCheckout.Enabled = true;
            }
        }

        private void btnClearCart_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0 && txtCustomerPhone.Text.Length == 0)
            {
                txtBarcode.Focus();
                return;
            }

            var confirm = MessageBox.Show(AppLanguage.T("sales.clear_confirm"), AppLanguage.T("common.confirm"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                ResetCart();
            }
        }

        private void ResetCart()
        {
            _cart.Clear();
            txtCustomerPhone.Clear();
            txtCashReceived.Clear();
            _customerPhone = null;
            lblCustomerName.Text = AppLanguage.T("sales.walkin");
            RefreshTotals();
            txtBarcode.Focus();
        }
    }

    // Dòng hàng trong hóa đơn bán hàng
    public class CartItem
    {
        public int ProductId { get; set; }
        public string ProductName { get; set; } = string.Empty;
        public decimal UnitPrice { get; set; }
        public int Quantity { get; set; }
        public int StockQuantity { get; set; }
        public decimal LineTotal => UnitPrice * Quantity;
    }
}
