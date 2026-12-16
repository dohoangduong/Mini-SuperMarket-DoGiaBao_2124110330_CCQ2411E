using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form
    {
        public FormUserManagement()
        {
            InitializeComponent();
            cboRole.SelectedItem = "Cashier";
        }

        private async void FormUserManagement_Load(object? sender, EventArgs e)
        {
            AddColumn("UserId", "Mã TK", 8);
            AddColumn("Username", "Tên đăng nhập", 22);
            AddColumn("FullName", "Họ và tên", 30);
            AddColumn("Role", "Vai trò", 16);
            AddColumn("IsActive", "Đang hoạt động", 14, true);
            await LoadUsersAsync();
        }

        private void AddColumn(string prop, string header, float weight, bool isBool = false)
        {
            DataGridViewColumn col = isBool ? new DataGridViewCheckBoxColumn() : new DataGridViewTextBoxColumn();
            col.Name = prop;
            col.DataPropertyName = prop;
            col.HeaderText = header;
            col.FillWeight = weight;
            dgvUsers.Columns.Add(col);
        }

        private async Task LoadUsersAsync()
        {
            try
            {
                var users = await ApiClientService.CreateClient().GetFromJsonAsync<List<UserDto>>("users");
                dgvUsers.DataSource = users;
                dgvUsers.ClearSelection();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Tô đỏ nhạt các tài khoản đang bị khóa
        private void dgvUsers_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                if (row.DataBoundItem is UserDto u && !u.IsActive)
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(254, 226, 226);
                }
            }
        }

        private void dgvUsers_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow?.DataBoundItem is not UserDto u || !dgvUsers.CurrentRow.Selected) return;

            txtUserId.Text = u.UserId.ToString();
            txtUsername.Text = u.Username;
            txtFullName.Text = u.FullName;
            cboRole.SelectedItem = cboRole.Items.Contains(u.Role) ? u.Role : "Cashier";
            txtPassword.Clear();
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            ClearInputs();
            await LoadUsersAsync();
        }

        // POST /api/users
        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text) || string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show("Vui lòng nhập đầy đủ Tên đăng nhập, Mật khẩu và Họ tên!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newUser = new
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text,
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.Text,
                IsActive = true
            };

            try
            {
                var response = await ApiClientService.CreateClient().PostAsJsonAsync("users", newUser);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm người dùng mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    await LoadUsersAsync();
                }
                else
                {
                    MessageBox.Show(await ApiClientService.ReadErrorAsync(response), "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // PUT /api/users/{UserId}/reset-password
        private async void btnResetPassword_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id)) return;

            if (MessageBox.Show($"Đặt lại mật khẩu của '{txtUsername.Text}' về 123456?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            await CallActionAsync($"users/{id}/reset-password", "Đã đặt lại mật khẩu về 123456!");
        }

        // PUT /api/users/{UserId}/toggle-lock
        private async void btnToggleLock_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id)) return;

            if (string.Equals(txtUsername.Text, SessionManager.CurrentUsername, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Không thể tự khóa tài khoản của chính mình!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show($"Đảo trạng thái khóa/mở khóa của '{txtUsername.Text}'?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            await CallActionAsync($"users/{id}/toggle-lock", "Đã cập nhật trạng thái tài khoản!");
            await LoadUsersAsync();
        }

        private async Task CallActionAsync(string url, string successMessage)
        {
            try
            {
                var response = await ApiClientService.CreateClient().PutAsync(url, null);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(successMessage, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                }
                else
                {
                    MessageBox.Show(await ApiClientService.ReadErrorAsync(response), "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private bool TryGetSelectedId(out int id)
        {
            if (int.TryParse(txtUserId.Text, out id)) return true;

            MessageBox.Show("Vui lòng chọn một tài khoản trên danh sách!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void ClearInputs()
        {
            txtUserId.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtFullName.Clear();
            cboRole.SelectedItem = "Cashier";
            dgvUsers.ClearSelection();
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
