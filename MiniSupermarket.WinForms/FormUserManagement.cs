using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormUserManagement : Form, ILocalizableForm
    {
        private sealed record RoleOption(string Value, string Label)
        {
            public override string ToString() => Label;
        }

        public FormUserManagement()
        {
            InitializeComponent();
            BindRoleOptions("Cashier");
        }

        private void BindRoleOptions(string selectedRoleValue)
        {
            var options = new List<RoleOption>
            {
                new("Admin", AppLanguage.TranslateRole("Admin")),
                new("Cashier", AppLanguage.TranslateRole("Cashier")),
                new("Warehouse", AppLanguage.TranslateRole("Warehouse"))
            };
            cboRole.DisplayMember = nameof(RoleOption.Label);
            cboRole.ValueMember = nameof(RoleOption.Value);
            cboRole.DataSource = options;
            cboRole.SelectedValue = options.Any(o => o.Value.Equals(selectedRoleValue, StringComparison.OrdinalIgnoreCase))
                ? options.First(o => o.Value.Equals(selectedRoleValue, StringComparison.OrdinalIgnoreCase)).Value
                : "Cashier";
        }

        private async void FormUserManagement_Load(object? sender, EventArgs e)
        {
            dgvUsers.Columns.Clear();
            AddColumn("UserId", AppLanguage.T("staff.id"), 10);
            AddColumn("Username", AppLanguage.T("staff.username"), 22);
            AddColumn("FullName", AppLanguage.T("staff.fullname"), 30);
            AddColumn("Role", AppLanguage.T("staff.role"), 18);
            AddColumn("IsActive", AppLanguage.T("staff.status"), 20);

            ApplyLanguage();
            await LoadUsersAsync();
        }

        public void ApplyLanguage()
        {
            string currentRole = cboRole.SelectedValue?.ToString() ?? "Cashier";
            BindRoleOptions(currentRole);

            Text = AppLanguage.T("staff.title");
            lblTitle.Text = AppLanguage.T("staff.title");
            btnLoad.Text = AppLanguage.T("common.refresh");
            lblDetailTitle.Text = AppLanguage.T("staff.detail_title");
            lblUserId.Text = AppLanguage.T("staff.id");
            lblUsername.Text = AppLanguage.T("staff.username");
            lblPassword.Text = AppLanguage.T("staff.password");
            lblFullName.Text = AppLanguage.T("staff.fullname");
            lblRole.Text = AppLanguage.T("staff.role");
            btnAdd.Text = AppLanguage.T("common.add");
            btnClear.Text = AppLanguage.T("common.clear");
            btnResetPassword.Text = AppLanguage.T("staff.reset_pass");
            btnToggleLock.Text = AppLanguage.T("staff.toggle_lock");

            if (dgvUsers.Columns.Count > 0)
            {
                dgvUsers.Columns["UserId"]!.HeaderText = AppLanguage.T("staff.id");
                dgvUsers.Columns["Username"]!.HeaderText = AppLanguage.T("staff.username");
                dgvUsers.Columns["FullName"]!.HeaderText = AppLanguage.T("staff.fullname");
                dgvUsers.Columns["Role"]!.HeaderText = AppLanguage.T("staff.role");
                dgvUsers.Columns["IsActive"]!.HeaderText = AppLanguage.T("staff.status");
                dgvUsers.Refresh();
            }
        }

        private void AddColumn(string prop, string header, float weight)
        {
            var col = new DataGridViewTextBoxColumn
            {
                Name = prop,
                DataPropertyName = prop,
                HeaderText = header,
                FillWeight = weight
            };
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
            catch
            {
                MessageBox.Show(AppLanguage.T("err.connection"), AppLanguage.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void dgvUsers_CellFormatting(object? sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            string colName = dgvUsers.Columns[e.ColumnIndex].Name;

            if (colName == "Role" && e.Value is string roleVal)
            {
                e.Value = AppLanguage.TranslateRole(roleVal);
                e.FormattingApplied = true;
            }
            else if (colName == "IsActive" && e.Value is bool active)
            {
                e.Value = active ? AppLanguage.T("staff.active") : AppLanguage.T("staff.locked");
                e.CellStyle!.ForeColor = active ? UiTheme.SuccessText : UiTheme.DangerText;
                e.CellStyle.Font = UiTheme.FontLabel;
                e.FormattingApplied = true;
            }
        }

        private void dgvUsers_DataBindingComplete(object? sender, DataGridViewBindingCompleteEventArgs e)
        {
            foreach (DataGridViewRow row in dgvUsers.Rows)
            {
                if (row.DataBoundItem is UserDto u && !u.IsActive)
                {
                    row.DefaultCellStyle.BackColor = UiTheme.DangerBg;
                }
            }
        }

        private void dgvUsers_SelectionChanged(object? sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow?.DataBoundItem is not UserDto u || !dgvUsers.CurrentRow.Selected) return;

            txtUserId.Text = u.UserId.ToString();
            txtUsername.Text = u.Username;
            txtFullName.Text = u.FullName;
            cboRole.SelectedValue = u.Role;
            txtPassword.Clear();
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            ClearInputs();
            await LoadUsersAsync();
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtUsername.Text) || string.IsNullOrWhiteSpace(txtPassword.Text) || string.IsNullOrWhiteSpace(txtFullName.Text))
            {
                MessageBox.Show(AppLanguage.T("staff.validate_required"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var newUser = new
            {
                Username = txtUsername.Text.Trim(),
                Password = txtPassword.Text,
                FullName = txtFullName.Text.Trim(),
                Role = cboRole.SelectedValue?.ToString() ?? "Cashier",
                IsActive = true
            };

            try
            {
                var response = await ApiClientService.CreateClient().PostAsJsonAsync("users", newUser);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(AppLanguage.T("staff.added"), AppLanguage.T("common.notice"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    ClearInputs();
                    await LoadUsersAsync();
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
        }

        private async void btnResetPassword_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id)) return;

            if (MessageBox.Show(string.Format(AppLanguage.T("staff.reset_confirm"), txtUsername.Text), AppLanguage.T("common.confirm"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            await CallActionAsync($"users/{id}/reset-password", AppLanguage.T("staff.reset_done"));
        }

        private async void btnToggleLock_Click(object? sender, EventArgs e)
        {
            if (!TryGetSelectedId(out int id)) return;

            if (string.Equals(txtUsername.Text, SessionManager.CurrentUsername, StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show(AppLanguage.T("staff.self_lock"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (MessageBox.Show(string.Format(AppLanguage.T("staff.lock_confirm"), txtUsername.Text), AppLanguage.T("common.confirm"), MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes)
            {
                return;
            }

            await CallActionAsync($"users/{id}/toggle-lock", AppLanguage.T("staff.lock_done"));
            await LoadUsersAsync();
        }

        private async Task CallActionAsync(string url, string successMessage)
        {
            try
            {
                var response = await ApiClientService.CreateClient().PutAsync(url, null);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(successMessage, AppLanguage.T("common.notice"), MessageBoxButtons.OK, MessageBoxIcon.Information);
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
        }

        private bool TryGetSelectedId(out int id)
        {
            if (int.TryParse(txtUserId.Text, out id)) return true;

            MessageBox.Show(AppLanguage.T("staff.select_one"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return false;
        }

        private void ClearInputs()
        {
            txtUserId.Clear();
            txtUsername.Clear();
            txtPassword.Clear();
            txtFullName.Clear();
            cboRole.SelectedValue = "Cashier";
            dgvUsers.ClearSelection();
            txtUsername.Focus();
        }
    }

    public class UserDto
    {
        public int UserId { get; set; }
        public string Username { get; set; } = string.Empty;
        public string FullName { get; set; } = string.Empty;
        public string Role { get; set; } = "Cashier";
        public bool IsActive { get; set; }
    }
}
