using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form
    {
        public FormUserManagement()
        {
            InitializeComponent();
            BindRoles("Cashier");
            chkIsActive.Checked = true;
        }

        private void BindRoles(string selectedValue)
        {
            cboRole.DisplayMember = "Text";
            cboRole.ValueMember = "Value";
            cboRole.DataSource = AppLanguage.GetRoleOptions();
            cboRole.SelectedValue = string.IsNullOrWhiteSpace(selectedValue) ? "Cashier" : selectedValue;
            if (cboRole.SelectedIndex < 0 && cboRole.Items.Count > 0)
            {
                cboRole.SelectedIndex = 0;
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

        // Tự động tải danh sách người dùng khi mở Form
        private async void FormUserManagement_Load(object? sender, EventArgs e)
        {
            menuBar.ApplyRoleState();
            ApplyLanguage();
            AppLanguage.LanguageChanged += ApplyLanguage;
            FormClosed += (_, _) => AppLanguage.LanguageChanged -= ApplyLanguage;
            UiTheme.AttachDeniedCursor(this);
            await LoadUsersAsync();
        }

        private void ApplyLanguage()
        {
            menuBar.RefreshLocalization();
            string roleDisplay = AppLanguage.FormatRole(SessionManager.CurrentRole);
            Text = AppLanguage.T("Users - Mini Supermarket", "Nhân viên - Siêu Thị Mini");
            lblTitle.Text = AppLanguage.T("Users", "Nhân viên");
            lblRoleBadge.Text = $"{AppLanguage.T("Role", "Vai trò")}: {roleDisplay}";
            lblUserId.Text = AppLanguage.T("ID", "Mã NV");
            lblUsername.Text = AppLanguage.T("Username", "Tên đăng nhập");
            lblRole.Text = AppLanguage.T("Role", "Vai trò");
            lblFullName.Text = AppLanguage.T("Full Name", "Họ và tên");
            chkIsActive.Text = AppLanguage.T("Active", "Đang hoạt động");
            lblPassword.Text = AppLanguage.T("Password", "Mật khẩu");
            txtPassword.PlaceholderText = AppLanguage.T("Password", "Mật khẩu");
            btnAdd.Text = AppLanguage.T("Add", "Thêm");
            btnUpdate.Text = AppLanguage.T("Update", "Sửa");
            btnDelete.Text = AppLanguage.T("Delete", "Xóa");
            btnLoad.Text = AppLanguage.T("Reset", "Làm mới");
            lblKeyword.Text = AppLanguage.T("Search", "Tìm");
            txtKeyword.PlaceholderText = AppLanguage.T("Search...", "Tìm kiếm...");
            btnSearch.Text = AppLanguage.T("Search", "Tìm");

            string currentRole = cboRole.SelectedValue?.ToString() ?? "Cashier";
            BindRoles(currentRole);
            FormatGridColumns();
        }

        // Đặt tiêu đề cột theo ngôn ngữ đang chọn cho DataGridView
        private void FormatGridColumns()
        {
            if (dgvUsers.Columns["UserId"] is DataGridViewColumn colId)
            {
                colId.HeaderText = AppLanguage.T("ID", "Mã NV");
                colId.FillWeight = 10;
            }
            if (dgvUsers.Columns["Username"] is DataGridViewColumn colUser)
            {
                colUser.HeaderText = AppLanguage.T("Username", "Tên đăng nhập");
                colUser.FillWeight = 22;
            }
            if (dgvUsers.Columns["FullName"] is DataGridViewColumn colName)
            {
                colName.HeaderText = AppLanguage.T("Full Name", "Họ và tên");
                colName.FillWeight = 34;
            }
            if (dgvUsers.Columns["Role"] is DataGridViewColumn colRole)
            {
                colRole.HeaderText = AppLanguage.T("Role", "Vai trò");
                colRole.FillWeight = 17;
            }
            if (dgvUsers.Columns["IsActive"] is DataGridViewColumn colActive)
            {
                colActive.HeaderText = AppLanguage.T("Active", "Đang hoạt động");
                colActive.FillWeight = 17;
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

        // Gọi API GET lấy danh sách người dùng đổ lên DataGridView
        private async Task LoadUsersAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var users = await client.GetFromJsonAsync<List<UserDto>>("users");
                dgvUsers.DataSource = users;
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
            await LoadUsersAsync();
        }

        // Khi click vào một dòng trên DataGridView: Đổ dữ liệu lên các control (để trống txtPassword)
        private void dgvUsers_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvUsers.Rows[e.RowIndex];
                txtUserId.Text = row.Cells["UserId"]?.Value?.ToString() ?? string.Empty;
                txtUsername.Text = row.Cells["Username"]?.Value?.ToString() ?? string.Empty;
                txtFullName.Text = row.Cells["FullName"]?.Value?.ToString() ?? string.Empty;

                string role = row.Cells["Role"]?.Value?.ToString() ?? "Cashier";
                cboRole.SelectedValue = role;
                if (cboRole.SelectedIndex < 0 && cboRole.Items.Count > 0)
                {
                    cboRole.SelectedIndex = 0;
                }

                if (bool.TryParse(row.Cells["IsActive"]?.Value?.ToString(), out bool isActive))
                {
                    chkIsActive.Checked = isActive;
                }
                else
                {
                    chkIsActive.Checked = true;
                }

                txtPassword.Text = string.Empty;
            }
        }

        // Nút THÊM MỚI (POST /api/users)
        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text)
                || string.IsNullOrWhiteSpace(txtPassword.Text)
                || string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập, Mật khẩu và Họ tên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newUser = new
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text,
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedValue?.ToString() ?? "Cashier",
                IsActive = chkIsActive.Checked
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PostAsJsonAsync("users", newUser);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm người dùng mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadUsersAsync();
                    ClearInputs();
                }
                else
                {
                    string serverMessage = await ReadErrorMessageAsync(response);
                    MessageBox.Show(
                        string.IsNullOrWhiteSpace(serverMessage) ? "Thêm người dùng thất bại!" : serverMessage,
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

        // Nút CẬP NHẬT (PUT /api/users/{id})
        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtUserId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn người dùng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var updateDto = new
            {
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedValue?.ToString() ?? "Cashier",
                IsActive = chkIsActive.Checked,
                Password = string.IsNullOrWhiteSpace(txtPassword.Text) ? null : txtPassword.Text
            };

            try
            {
                using var client = GetAuthenticatedClient();
                var response = await client.PutAsJsonAsync($"users/{id}", updateDto);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật người dùng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadUsersAsync();
                    ClearInputs();
                }
                else
                {
                    string serverMessage = await ReadErrorMessageAsync(response);
                    MessageBox.Show(
                        string.IsNullOrWhiteSpace(serverMessage) ? "Cập nhật người dùng thất bại!" : serverMessage,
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

        // Nút XÓA (DELETE /api/users/{id})
        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtUserId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn người dùng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa người dùng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using var client = GetAuthenticatedClient();
                    var response = await client.DeleteAsync($"users/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Xóa người dùng thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadUsersAsync();
                        ClearInputs();
                    }
                    else
                    {
                        string serverMessage = await ReadErrorMessageAsync(response);
                        MessageBox.Show(
                            string.IsNullOrWhiteSpace(serverMessage) ? "Xóa người dùng thất bại!" : serverMessage,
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
        }

        // Nút TÌM KIẾM theo Username hoặc Họ tên (GET /api/users/search?keyword=...)
        private async void btnSearch_Click(object? sender, EventArgs e)
        {
            string keyword = txtKeyword.Text.Trim();
            if (string.IsNullOrEmpty(keyword))
            {
                await LoadUsersAsync();
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var result = await client.GetFromJsonAsync<List<UserDto>>($"users/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvUsers.DataSource = result;
                FormatGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tìm thấy người dùng phù hợp: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
            txtUserId.Text = string.Empty;
            txtUsername.Text = string.Empty;
            txtPassword.Text = string.Empty;
            txtFullName.Text = string.Empty;
            cboRole.SelectedValue = "Cashier";
            chkIsActive.Checked = true;
        }
    }

    // DTO trung gian hứng dữ liệu JSON người dùng từ Server
    public class UserDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Cashier";
        public bool IsActive { get; set; }
    }
}
