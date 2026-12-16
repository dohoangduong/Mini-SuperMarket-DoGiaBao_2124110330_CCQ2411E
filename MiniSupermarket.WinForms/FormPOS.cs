using System.ComponentModel;
using System.Net;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormPOS : Form
    {
        private readonly BindingList<CartItem> _cart = new();
        private string? _customerPhone; // chỉ có giá trị khi tra cứu được khách hàng thân thiết
        private decimal _total;

        public FormPOS()
        {
            InitializeComponent();
        }

        private void FormPOS_Load(object? sender, EventArgs e)
        {
            AddColumn("ProductId", "Mã SP", 12, true);
            AddColumn("ProductName", "Tên Sản Phẩm", 40, true);
            AddColumn("UnitPrice", "Đơn Giá", 16, true, "N0");
            AddColumn("Quantity", "SL", 10, false);
            AddColumn("LineTotal", "Thành Tiền", 18, true, "N0");
            dgvCart.DataSource = _cart;
            txtBarcode.Focus();
        }

        private void AddColumn(string prop, string header, float weight, bool readOnly, string? format = null)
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
            dgvCart.Columns.Add(col);
        }

        // Phím tắt: F9 Thanh toán, F2 Barcode, F3 SĐT, Esc Hủy giỏ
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
                    MessageBox.Show(await ApiClientService.ReadErrorAsync(response), "Không tìm thấy sản phẩm", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
                else
                {
                    var product = await response.Content.ReadFromJsonAsync<ProductDto>();
                    if (product != null) AddToCart(product);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                MessageBox.Show($"Sản phẩm '{product.ProductName}' chỉ còn {product.StockQuantity} trong kho!", "Vượt quá tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            }

            RefreshTotals();
        }

        // Sửa số lượng trực tiếp trên lưới
        private void dgvCart_CellEndEdit(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0 || e.RowIndex >= _cart.Count) return;
            var item = _cart[e.RowIndex];

            if (item.Quantity <= 0)
            {
                item.Quantity = 1;
                MessageBox.Show("Số lượng phải lớn hơn 0!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (item.Quantity > item.StockQuantity)
            {
                MessageBox.Show($"Sản phẩm '{item.ProductName}' chỉ còn {item.StockQuantity} trong kho!", "Vượt quá tồn kho", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
            lblTotalAmount.Text = $"{_total:N0} đ";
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
            lblChange.Text = change >= 0 ? $"Tiền thừa: {change:N0} đ" : $"Còn thiếu: {-change:N0} đ";
            lblChange.ForeColor = change >= 0 ? Color.FromArgb(22, 163, 74) : Color.FromArgb(220, 38, 38);
        }

        // Enter ở ô SĐT: tra cứu khách hàng thân thiết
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
            lblCustomerName.Text = "Khách vãng lai";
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
                        lblCustomerName.Text = $"{c.CustomerName} - Hạng {c.MembershipRank} - {c.RewardPoints:N0} điểm";
                    }
                }
                else if (response.StatusCode != HttpStatusCode.NotFound)
                {
                    MessageBox.Show(await ApiClientService.ReadErrorAsync(response), "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnCheckout_Click(object? sender, EventArgs e)
        {
            if (_cart.Count == 0)
            {
                MessageBox.Show("Giỏ hàng đang trống!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtBarcode.Focus();
                return;
            }

            decimal cash = ParseMoney(txtCashReceived.Text);
            if (cash < _total)
            {
                MessageBox.Show("Tiền khách đưa chưa đủ để thanh toán!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtCashReceived.Focus();
                return;
            }

            // Tra cứu lại SĐT nếu người dùng vừa nhập mà chưa nhấn Enter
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

                    MessageBox.Show($"Thanh toán thành công! Mã hóa đơn: {orderId}\nTổng tiền: {_total:N0} đ\nTiền thừa: {cash - _total:N0} đ",
                        "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ResetCart();
                }
                else
                {
                    MessageBox.Show(await ApiClientService.ReadErrorAsync(response), "Thanh toán thất bại", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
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

            var confirm = MessageBox.Show("Bạn có chắc muốn hủy toàn bộ giỏ hàng?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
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
            lblCustomerName.Text = "Khách vãng lai";
            RefreshTotals();
            txtBarcode.Focus();
        }
    }

    // Dòng hàng trong giỏ POS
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
