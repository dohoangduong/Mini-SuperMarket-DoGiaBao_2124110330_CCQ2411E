using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormProductManagement : Form, ILocalizableForm
    {
        private bool _loading;

        public FormProductManagement()
        {
            InitializeComponent();
        }

        private async void FormProductManagement_Load(object? sender, EventArgs e)
        {
            AddColumn("ProductId", AppLanguage.T("sales.col_code"), 8);
            AddColumn("Barcode", AppLanguage.T("prod.barcode"), 18);
            AddColumn("ProductName", AppLanguage.T("prod.name"), 34);
            AddColumn("Price", AppLanguage.T("sales.col_price"), 14, "N0");
            AddColumn("StockQuantity", AppLanguage.T("sales.col_stock"), 10, "N0");
            AddColumn("CategoryName", AppLanguage.T("prod.category"), 20);

            ApplyLanguage();
            await LoadCategoriesAsync();
            await LoadProductsAsync();
        }

        public void ApplyLanguage()
        {
            Text = AppLanguage.T("prod.title");
            lblTitle.Text = AppLanguage.T("prod.title");
            txtSearchBarcode.PlaceholderText = AppLanguage.T("prod.search_placeholder");
            btnSearch.Text = AppLanguage.T("common.search");
            btnLoad.Text = AppLanguage.T("common.refresh");
            lblDetailTitle.Text = AppLanguage.T("prod.detail_title");
            lblId.Text = AppLanguage.T("prod.id");
            lblBarcode.Text = AppLanguage.T("prod.barcode");
            lblProductName.Text = AppLanguage.T("prod.name");
            lblPrice.Text = AppLanguage.T("prod.price");
            lblStock.Text = AppLanguage.T("prod.stock");
            lblCategory.Text = AppLanguage.T("prod.category");
            btnAdd.Text = AppLanguage.T("common.add");
            btnUpdate.Text = AppLanguage.T("common.update");
            btnDelete.Text = AppLanguage.T("common.delete");
            btnClear.Text = AppLanguage.T("common.clear");

            if (dgvProducts.Columns.Count > 0)
            {
                dgvProducts.Columns["ProductId"]!.HeaderText = AppLanguage.T("sales.col_code");
                dgvProducts.Columns["Barcode"]!.HeaderText = AppLanguage.T("prod.barcode");
                dgvProducts.Columns["ProductName"]!.HeaderText = AppLanguage.T("prod.name");
                dgvProducts.Columns["Price"]!.HeaderText = AppLanguage.T("sales.col_price");
                dgvProducts.Columns["StockQuantity"]!.HeaderText = AppLanguage.T("sales.col_stock");
                dgvProducts.Columns["CategoryName"]!.HeaderText = AppLanguage.T("prod.category");
            }
        }

        private void AddColumn(string prop, string header, float weight, string? format = null)
        {
            var col = new DataGridViewTextBoxColumn
            {
                Name = prop,
                DataPropertyName = prop,
                HeaderText = header,
                FillWeight = weight
            };
            if (format != null)
            {
                col.DefaultCellStyle.Format = format;
                col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            }
            dgvProducts.Columns.Add(col);
        }

        private async Task LoadCategoriesAsync()
        {
            try
            {
                _loading = true;
                var cats = await ApiClientService.CreateClient().GetFromJsonAsync<List<CategoryDto>>("categories") ?? new();

                var filter = new List<CategoryDto> { new() { CategoryId = 0, CategoryName = AppLanguage.T("common.all") } };
                filter.AddRange(cats);
                cboFilterCategory.DisplayMember = "CategoryName";
                cboFilterCategory.ValueMember = "CategoryId";
                cboFilterCategory.DataSource = filter;

                cboCategory.DisplayMember = "CategoryName";
                cboCategory.ValueMember = "CategoryId";
                cboCategory.DataSource = new List<CategoryDto>(cats);
                _loading = false;
            }
            catch
            {
                _loading = false;
                MessageBox.Show(AppLanguage.T("err.connection"), AppLanguage.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task LoadProductsAsync()
        {
            try
            {
                string url = "products?search=" + Uri.EscapeDataString(txtSearchBarcode.Text.Trim());
                if (cboFilterCategory.SelectedValue is int cid && cid > 0)
                {
                    url += "&categoryId=" + cid;
                }

                var list = await ApiClientService.CreateClient().GetFromJsonAsync<List<ProductDto>>(url) ?? new();
                _loading = true;
                dgvProducts.DataSource = list.Select(p => new ProductRow(p)).ToList();
                dgvProducts.ClearSelection();
                _loading = false;
            }
            catch
            {
                _loading = false;
                MessageBox.Show(AppLanguage.T("err.connection"), AppLanguage.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSearch_Click(object? sender, EventArgs e) => await LoadProductsAsync();

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtSearchBarcode.Clear();
            if (cboFilterCategory.Items.Count > 0) cboFilterCategory.SelectedIndex = 0;
            await LoadCategoriesAsync();
            await LoadProductsAsync();
        }

        private async void txtSearchBarcode_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                await LoadProductsAsync();
            }
        }

        private void dgvProducts_SelectionChanged(object? sender, EventArgs e)
        {
            if (_loading || dgvProducts.CurrentRow?.DataBoundItem is not ProductRow row) return;

            txtId.Text = row.ProductId.ToString();
            txtBarcode.Text = row.Barcode;
            txtProductName.Text = row.ProductName;
            nudPrice.Value = Math.Clamp(row.Price, nudPrice.Minimum, nudPrice.Maximum);
            nudStock.Value = Math.Clamp(row.StockQuantity, (int)nudStock.Minimum, (int)nudStock.Maximum);
            cboCategory.SelectedValue = row.CategoryId;
        }

        private bool ValidateInputs()
        {
            if (string.IsNullOrWhiteSpace(txtBarcode.Text) || string.IsNullOrWhiteSpace(txtProductName.Text))
            {
                MessageBox.Show(AppLanguage.T("prod.validate_required"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cboCategory.SelectedValue is not int)
            {
                MessageBox.Show(AppLanguage.T("prod.validate_category"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            return true;
        }

        private object BuildPayload(int id) => new
        {
            ProductId = id,
            Barcode = txtBarcode.Text.Trim(),
            ProductName = txtProductName.Text.Trim(),
            Price = nudPrice.Value,
            StockQuantity = (int)nudStock.Value,
            CategoryId = (int)cboCategory.SelectedValue!
        };

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (!ValidateInputs()) return;
            try
            {
                var response = await ApiClientService.CreateClient().PostAsJsonAsync("products", BuildPayload(0));
                await HandleResultAsync(response, AppLanguage.T("prod.added"));
            }
            catch
            {
                MessageBox.Show(AppLanguage.T("err.connection"), AppLanguage.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show(AppLanguage.T("prod.select_edit"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs()) return;
            try
            {
                var response = await ApiClientService.CreateClient().PutAsJsonAsync($"products/{id}", BuildPayload(id));
                await HandleResultAsync(response, AppLanguage.T("prod.updated"));
            }
            catch
            {
                MessageBox.Show(AppLanguage.T("err.connection"), AppLanguage.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show(AppLanguage.T("prod.select_delete"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string label = string.IsNullOrWhiteSpace(txtProductName.Text) ? $"#{id}" : txtProductName.Text.Trim();
            if (MessageBox.Show(string.Format(AppLanguage.T("prod.confirm_delete"), label), AppLanguage.T("common.confirm"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                var response = await ApiClientService.CreateClient().DeleteAsync($"products/{id}");
                await HandleResultAsync(response, AppLanguage.T("prod.deleted"));
            }
            catch
            {
                MessageBox.Show(AppLanguage.T("err.connection"), AppLanguage.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task HandleResultAsync(HttpResponseMessage response, string successMessage)
        {
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show(successMessage, AppLanguage.T("common.notice"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                await LoadProductsAsync();
            }
            else
            {
                MessageBox.Show(await ApiClientService.ReadErrorAsync(response), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnClear_Click(object? sender, EventArgs e) => ClearInputs();

        private void ClearInputs()
        {
            txtId.Clear();
            txtBarcode.Clear();
            txtProductName.Clear();
            nudPrice.Value = 0;
            nudStock.Value = 0;
            if (cboCategory.Items.Count > 0) cboCategory.SelectedIndex = 0;
            dgvProducts.ClearSelection();
            txtBarcode.Focus();
        }
    }

    // Dữ liệu sản phẩm
    public class ProductDto
    {
        public int ProductId { get; set; }
        public string Barcode { get; set; } = string.Empty;
        public string ProductName { get; set; } = string.Empty;
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public CategoryDto? Category { get; set; }
    }

    // Dòng hiển thị trên bảng sản phẩm
    public class ProductRow
    {
        public ProductRow(ProductDto p)
        {
            ProductId = p.ProductId;
            Barcode = p.Barcode;
            ProductName = p.ProductName;
            Price = p.Price;
            StockQuantity = p.StockQuantity;
            CategoryId = p.CategoryId;
            CategoryName = p.Category?.CategoryName ?? string.Empty;
        }

        public int ProductId { get; set; }
        public string Barcode { get; set; }
        public string ProductName { get; set; }
        public decimal Price { get; set; }
        public int StockQuantity { get; set; }
        public int CategoryId { get; set; }
        public string CategoryName { get; set; }
    }
}
