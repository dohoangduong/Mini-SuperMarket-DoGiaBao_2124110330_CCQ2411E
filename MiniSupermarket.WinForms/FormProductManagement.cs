using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormProductManagement : Form
    {
        private bool _loading;

        public FormProductManagement()
        {
            InitializeComponent();
        }

        private async void FormProductManagement_Load(object? sender, EventArgs e)
        {
            AddColumn("ProductId", "Mã SP", 8);
            AddColumn("Barcode", "Mã vạch", 18);
            AddColumn("ProductName", "Tên sản phẩm", 34);
            AddColumn("Price", "Đơn giá", 14, "N0");
            AddColumn("StockQuantity", "Tồn kho", 10, "N0");
            AddColumn("CategoryName", "Nhóm hàng", 20);

            await LoadCategoriesAsync();
            await LoadProductsAsync();
        }

        private void AddColumn(string prop, string header, float weight, string? format = null)
        {
            var col = new DataGridViewTextBoxColumn { Name = prop, DataPropertyName = prop, HeaderText = header, FillWeight = weight };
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
                var cats = await ApiClientService.CreateClient().GetFromJsonAsync<List<CategoryDto>>("categories") ?? new();

                var filter = new List<CategoryDto> { new() { CategoryId = 0, CategoryName = "-- Tất cả --" } };
                filter.AddRange(cats);
                cboFilterCategory.DisplayMember = "CategoryName";
                cboFilterCategory.ValueMember = "CategoryId";
                cboFilterCategory.DataSource = filter;

                cboCategory.DataSource = new List<CategoryDto>(cats);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tải được danh sách nhóm hàng: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
            catch (Exception ex)
            {
                _loading = false;
                MessageBox.Show("Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnSearch_Click(object? sender, EventArgs e) => await LoadProductsAsync();

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtSearchBarcode.Clear();
            cboFilterCategory.SelectedIndex = 0;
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
                MessageBox.Show("Vui lòng nhập Mã vạch và Tên sản phẩm!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return false;
            }

            if (cboCategory.SelectedValue is not int)
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                await HandleResultAsync(response, "Thêm sản phẩm thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!ValidateInputs()) return;
            try
            {
                var response = await ApiClientService.CreateClient().PutAsJsonAsync($"products/{id}", BuildPayload(id));
                await HandleResultAsync(response, "Cập nhật sản phẩm thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn sản phẩm cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Bạn có chắc muốn xóa sản phẩm ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                var response = await ApiClientService.CreateClient().DeleteAsync($"products/{id}");
                await HandleResultAsync(response, "Xóa sản phẩm thành công!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async Task HandleResultAsync(HttpResponseMessage response, string successMessage)
        {
            if (response.IsSuccessStatusCode)
            {
                MessageBox.Show(successMessage, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                ClearInputs();
                await LoadProductsAsync();
            }
            else
            {
                MessageBox.Show(await ApiClientService.ReadErrorAsync(response), "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

    // DTO sản phẩm từ API (kèm Category.CategoryName)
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

    // Dòng hiển thị trên lưới sản phẩm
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
