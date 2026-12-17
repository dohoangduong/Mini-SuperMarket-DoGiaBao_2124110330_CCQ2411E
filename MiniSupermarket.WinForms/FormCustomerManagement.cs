using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form
    {
        public FormCustomerManagement()
        {
            InitializeComponent();
            txtRewardPoints.Text = "0";
            BindMembershipRanks("Chuẩn");
        }

        private void BindMembershipRanks(string selectedValue)
        {
            cboMembershipRank.DisplayMember = "Text";
            cboMembershipRank.ValueMember = "Value";
            cboMembershipRank.DataSource = AppLanguage.GetMembershipRankOptions();
            cboMembershipRank.SelectedValue = string.IsNullOrWhiteSpace(selectedValue) ? "Chuẩn" : selectedValue;
            if (cboMembershipRank.SelectedIndex < 0 && cboMembershipRank.Items.Count > 0)
            {
                cboMembershipRank.SelectedIndex = 0;
            }
        }

        // Cấu hình HttpClient có gắn kèm Bearer Token từ SessionManager
        private HttpClient GetAuthenticatedClient()
        {
            var client = new HttpClient(new HttpClientHandler
            {
                ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
            })
            {
                BaseAddress = new Uri("https://localhost:7123/api/")
            };

            if (!string.IsNullOrEmpty(SessionManager.JwtToken))
            {
                client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            }

            return client;
        }

        // Phân quyền giao diện và tự động tải danh sách khách hàng khi mở Form
        private async void FormCustomerManagement_Load(object? sender, EventArgs e)
        {
            menuBar.ApplyRoleState();

            if (SessionManager.CurrentRole != "Admin")
            {
                UiTheme.ApplyDisabledStyle(btnDelete);
            }

            ApplyLanguage();
            AppLanguage.LanguageChanged += ApplyLanguage;
            FormClosed += (_, _) => AppLanguage.LanguageChanged -= ApplyLanguage;
            UiTheme.AttachDeniedCursor(this);
            await LoadCustomersAsync();
        }

        private void ApplyLanguage()
        {
            menuBar.RefreshLocalization();
            string roleDisplay = AppLanguage.FormatRole(SessionManager.CurrentRole);
            Text = AppLanguage.T("Customers - Mini Supermarket", "Khách hàng - Siêu Thị Mini");
            lblTitle.Text = AppLanguage.T("Customers", "Khách hàng");
            lblRoleBadge.Text = $"{AppLanguage.T("Role", "Vai trò")}: {roleDisplay}";
            lblCustomerId.Text = AppLanguage.T("ID", "Mã KH");
            lblCustomerName.Text = AppLanguage.T("Name", "Tên khách hàng");
            lblPhoneNumber.Text = AppLanguage.T("Phone", "Số điện thoại");
            lblRewardPoints.Text = AppLanguage.T("Points", "Điểm");
            lblMembershipRank.Text = AppLanguage.T("Tier", "Hạng thẻ");
            lblAddress.Text = AppLanguage.T("Address", "Địa chỉ");
            btnAdd.Text = AppLanguage.T("Add", "Thêm");
            btnUpdate.Text = AppLanguage.T("Update", "Sửa");
            btnDelete.Text = AppLanguage.T("Delete", "Xóa");
            btnLoad.Text = AppLanguage.T("Reset", "Làm mới");
            lblKeyword.Text = AppLanguage.T("Search", "Tìm");
            txtKeyword.PlaceholderText = AppLanguage.T("Search...", "Tìm kiếm...");
            btnSearch.Text = AppLanguage.T("Search", "Tìm");

            string currentRank = cboMembershipRank.SelectedValue?.ToString() ?? "Chuẩn";
            BindMembershipRanks(currentRank);
            FormatGridColumns();
        }

        // Đặt tiêu đề cột theo ngôn ngữ đang chọn cho DataGridView
        private void FormatGridColumns()
        {
            if (dgvCustomers.Columns["CustomerId"] is DataGridViewColumn colId)
            {
                colId.HeaderText = AppLanguage.T("ID", "Mã KH");
                colId.FillWeight = 9;
            }
            if (dgvCustomers.Columns["CustomerName"] is DataGridViewColumn colName)
            {
                colName.HeaderText = AppLanguage.T("Customer Name", "Tên khách hàng");
                colName.FillWeight = 22;
            }
            if (dgvCustomers.Columns["PhoneNumber"] is DataGridViewColumn colPhone)
            {
                colPhone.HeaderText = AppLanguage.T("Phone", "Số điện thoại");
                colPhone.FillWeight = 16;
            }
            if (dgvCustomers.Columns["Address"] is DataGridViewColumn colAddr)
            {
                colAddr.HeaderText = AppLanguage.T("Address", "Địa chỉ");
                colAddr.FillWeight = 27;
            }
            if (dgvCustomers.Columns["RewardPoints"] is DataGridViewColumn colPoints)
            {
                colPoints.HeaderText = AppLanguage.T("Points", "Điểm");
                colPoints.FillWeight = 13;
                colPoints.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                colPoints.DefaultCellStyle.Format = "N0";
            }
            if (dgvCustomers.Columns["MembershipRank"] is DataGridViewColumn colRank)
            {
                colRank.HeaderText = AppLanguage.T("Tier", "Hạng thẻ");
                colRank.FillWeight = 13;
            }
        }

        // Hỗ trợ nhấn Enter tại ô tìm kiếm
        private void txtKeyword_KeyDown(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                btnSearch.PerformClick();
            }
        }

        // Gọi API GET lấy danh sách khách hàng đổ lên DataGridView
        private async Task LoadCustomersAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var customers = await client.GetFromJsonAsync<List<CustomerDto>>("customers");
                dgvCustomers.DataSource = customers;
                FormatGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút Tải lại danh sách
        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            await LoadCustomersAsync();
        }

        // Khi click vào một dòng trên DataGridView: Hiển thị đủ 6 trường lên controls
        private void dgvCustomers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCustomers.Rows[e.RowIndex];
                txtCustomerId.Text = row.Cells["CustomerId"]?.Value?.ToString() ?? string.Empty;
                txtCustomerName.Text = row.Cells["CustomerName"]?.Value?.ToString() ?? string.Empty;
                txtPhoneNumber.Text = row.Cells["PhoneNumber"]?.Value?.ToString() ?? string.Empty;
                txtAddress.Text = row.Cells["Address"]?.Value?.ToString() ?? string.Empty;
                txtRewardPoints.Text = row.Cells["RewardPoints"]?.Value?.ToString() ?? "0";

                string rank = row.Cells["MembershipRank"]?.Value?.ToString() ?? "Chuẩn";
                cboMembershipRank.SelectedValue = rank;
                if (cboMembershipRank.SelectedIndex < 0 && cboMembershipRank.Items.Count > 0)
                {
                    cboMembershipRank.SelectedIndex = 0;
                }
            }
        }

        // Nút THÊM MỚI (POST /api/customers)
        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            int.TryParse(txtRewardPoints.Text, out int points);
            var newCustomer = new
            {
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = cboMembershipRank.SelectedValue?.ToString() ?? "Chuẩn"
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PostAsJsonAsync("customers", newCustomer);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm khách hàng mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string serverMessage = await ReadErrorMessageAsync(response);
                    MessageBox.Show(
                        string.IsNullOrWhiteSpace(serverMessage)
                            ? "Thêm mới thất bại! Kiểm tra lại thông tin hoặc số điện thoại bị trùng."
                            : serverMessage,
                        "Cảnh báo",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút CẬP NHẬT (PUT /api/customers/{id})
        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            int.TryParse(txtRewardPoints.Text, out int points);
            var updateCustomer = new
            {
                CustomerId = id,
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = cboMembershipRank.SelectedValue?.ToString() ?? "Chuẩn"
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PutAsJsonAsync($"customers/{id}", updateCustomer);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string serverMessage = await ReadErrorMessageAsync(response);
                    MessageBox.Show(
                        string.IsNullOrWhiteSpace(serverMessage) ? "Cập nhật thất bại!" : serverMessage,
                        "Lỗi",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút XÓA (DELETE /api/customers/{id} - Chỉ Admin)
        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn khách hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa khách hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using var client = GetAuthenticatedClient();
                    var response = await client.DeleteAsync($"customers/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Xóa khách hàng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadCustomersAsync();
                        ClearInputs();
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                    {
                        MessageBox.Show("Bạn không có quyền xóa khách hàng! Chỉ Admin mới được phép.", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                    else
                    {
                        MessageBox.Show("Xóa thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        // Nút TÌM KIẾM theo Tên hoặc Số điện thoại (GET /api/customers/search?keyword=...)
        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadCustomersAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var result = await client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCustomers.DataSource = result;
                FormatGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tìm thấy khách hàng phù hợp: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Đọc thông báo lỗi từ field "message" hoặc danh sách "errors" (Data Annotations)
        private static async Task<string> ReadErrorMessageAsync(HttpResponseMessage response)
        {
            try
            {
                string body = await response.Content.ReadAsStringAsync();
                using var doc = JsonDocument.Parse(body);
                if (doc.RootElement.TryGetProperty("message", out var msg))
                {
                    return msg.GetString() ?? string.Empty;
                }

                if (doc.RootElement.TryGetProperty("errors", out var errors) && errors.ValueKind == JsonValueKind.Object)
                {
                    var messages = new List<string>();
                    foreach (var prop in errors.EnumerateObject())
                    {
                        if (prop.Value.ValueKind == JsonValueKind.Array)
                        {
                            foreach (var item in prop.Value.EnumerateArray())
                            {
                                var text = item.GetString();
                                if (!string.IsNullOrWhiteSpace(text))
                                {
                                    messages.Add(text);
                                }
                            }
                        }
                    }

                    return string.Join(Environment.NewLine, messages);
                }
            }
            catch
            {
                // Bỏ qua nếu body không phải JSON hợp lệ
            }

            return string.Empty;
        }

        // Xóa trắng các ô nhập liệu và đưa giá trị mặc định về ban đầu
        private void ClearInputs()
        {
            txtCustomerId.Text = string.Empty;
            txtCustomerName.Text = string.Empty;
            txtPhoneNumber.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtRewardPoints.Text = "0";
            cboMembershipRank.SelectedValue = "Chuẩn";
        }
    }

    // DTO trung gian hứng dữ liệu JSON trả về từ Server
    public class CustomerDto
    {
        public int CustomerId { get; set; }
        public string CustomerName { get; set; } = string.Empty;
        public string PhoneNumber { get; set; } = string.Empty;
        public string? Address { get; set; }
        public int RewardPoints { get; set; }
        public string MembershipRank { get; set; } = "Chuẩn";
    }
}
