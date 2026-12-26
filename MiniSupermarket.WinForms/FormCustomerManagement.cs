using System.Net.Http;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCustomerManagement : Form, ILocalizableForm
    {
        public FormCustomerManagement()
        {
            InitializeComponent();
            txtRewardPoints.Text = "0";
            cboMembershipRank.SelectedIndex = 0;
        }

        private HttpClient GetAuthenticatedClient()
        {
            return ApiClientService.CreateClient();
        }

        private async void FormCustomerManagement_Load(object? sender, EventArgs e)
        {
            float dpiScale = DeviceDpi > 0 ? DeviceDpi / 96F : 1F;
            dgvCustomers.Columns.Clear();
            dgvCustomers.ColumnHeadersDefaultCellStyle.Padding = new Padding(6, 4, 6, 4);
            dgvCustomers.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            dgvCustomers.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dgvCustomers.ColumnHeadersHeight = Math.Max(54, (int)Math.Ceiling(54 * dpiScale));

            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CustomerId",
                DataPropertyName = "CustomerId",
                HeaderText = AppLanguage.T("cust.id"),
                FillWeight = 10,
                MinimumWidth = 68
            });
            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "CustomerName",
                DataPropertyName = "CustomerName",
                HeaderText = AppLanguage.T("cust.name"),
                FillWeight = 20,
                MinimumWidth = 120
            });
            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "PhoneNumber",
                DataPropertyName = "PhoneNumber",
                HeaderText = AppLanguage.T("cust.phone"),
                FillWeight = 15,
                MinimumWidth = 105
            });
            var colPoints = new DataGridViewTextBoxColumn
            {
                Name = "RewardPoints",
                DataPropertyName = "RewardPoints",
                HeaderText = AppLanguage.T("cust.points"),
                FillWeight = 13,
                MinimumWidth = 92
            };
            colPoints.DefaultCellStyle.Format = "N0";
            colPoints.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            dgvCustomers.Columns.Add(colPoints);
            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "MembershipRank",
                DataPropertyName = "MembershipRank",
                HeaderText = AppLanguage.T("cust.rank"),
                FillWeight = 16,
                MinimumWidth = 110
            });
            dgvCustomers.Columns.Add(new DataGridViewTextBoxColumn
            {
                Name = "Address",
                DataPropertyName = "Address",
                HeaderText = AppLanguage.T("cust.address"),
                FillWeight = 26,
                MinimumWidth = 180
            });

            bool isAdmin = string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase);
            btnDelete.IsDenied = !isAdmin;

            ApplyLanguage();
            await LoadCustomersAsync();
        }

        public void ApplyLanguage()
        {
            Text = AppLanguage.T("cust.title");
            lblTitle.Text = AppLanguage.T("cust.title");
            txtKeyword.PlaceholderText = AppLanguage.T("cust.search_placeholder");
            btnSearch.Text = AppLanguage.T("common.search");
            btnLoad.Text = AppLanguage.T("common.refresh");
            lblDetailTitle.Text = AppLanguage.T("cust.detail_title");
            lblCustomerId.Text = AppLanguage.T("cust.id");
            lblCustomerName.Text = AppLanguage.T("cust.name");
            lblPhoneNumber.Text = AppLanguage.T("cust.phone");
            lblRewardPoints.Text = AppLanguage.T("cust.points");
            lblMembershipRank.Text = AppLanguage.T("cust.rank");
            lblAddress.Text = AppLanguage.T("cust.address");
            btnAdd.Text = AppLanguage.T("common.add");
            btnUpdate.Text = AppLanguage.T("common.update");
            btnDelete.Text = AppLanguage.T("common.delete");
            btnClear.Text = AppLanguage.T("common.clear");

            if (dgvCustomers.Columns.Count > 0)
            {
                dgvCustomers.Columns["CustomerId"]!.HeaderText = AppLanguage.T("cust.id");
                dgvCustomers.Columns["CustomerName"]!.HeaderText = AppLanguage.T("cust.name");
                dgvCustomers.Columns["PhoneNumber"]!.HeaderText = AppLanguage.T("cust.phone");
                dgvCustomers.Columns["RewardPoints"]!.HeaderText = AppLanguage.T("cust.points");
                dgvCustomers.Columns["MembershipRank"]!.HeaderText = AppLanguage.T("cust.rank");
                dgvCustomers.Columns["Address"]!.HeaderText = AppLanguage.T("cust.address");
            }
        }

        private async Task LoadCustomersAsync()
        {
            try
            {
                var client = GetAuthenticatedClient();
                var customers = await client.GetFromJsonAsync<List<CustomerDto>>("customers");
                dgvCustomers.DataSource = customers;
                dgvCustomers.ClearSelection();
            }
            catch
            {
                MessageBox.Show(AppLanguage.T("err.connection"), AppLanguage.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtKeyword.Clear();
            await LoadCustomersAsync();
        }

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
                cboMembershipRank.SelectedItem = cboMembershipRank.Items.Contains(rank) ? rank : "Chuẩn";
            }
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            int.TryParse(txtRewardPoints.Text, out int points);
            var newCustomer = new
            {
                CustomerName = txtCustomerName.Text.Trim(),
                PhoneNumber = txtPhoneNumber.Text.Trim(),
                Address = txtAddress.Text.Trim(),
                RewardPoints = points,
                MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text
            };

            try
            {
                var client = GetAuthenticatedClient();
                var response = await client.PostAsJsonAsync("customers", newCustomer);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(AppLanguage.T("cust.added"), AppLanguage.T("common.notice"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string message = await ReadErrorMessageAsync(response);
                    MessageBox.Show(
                        string.IsNullOrWhiteSpace(message) ? AppLanguage.T("cust.add_failed") : message,
                        AppLanguage.T("common.warning"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch
            {
                MessageBox.Show(AppLanguage.T("err.connection"), AppLanguage.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show(AppLanguage.T("cust.select_edit"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
                MembershipRank = string.IsNullOrWhiteSpace(cboMembershipRank.Text) ? "Chuẩn" : cboMembershipRank.Text
            };

            try
            {
                var client = GetAuthenticatedClient();
                var response = await client.PutAsJsonAsync($"customers/{id}", updateCustomer);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(AppLanguage.T("cust.updated"), AppLanguage.T("common.notice"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadCustomersAsync();
                    ClearInputs();
                }
                else
                {
                    string message = await ReadErrorMessageAsync(response);
                    MessageBox.Show(
                        string.IsNullOrWhiteSpace(message) ? AppLanguage.T("cust.update_failed") : message,
                        AppLanguage.T("common.warning"),
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Warning);
                }
            }
            catch
            {
                MessageBox.Show(AppLanguage.T("err.connection"), AppLanguage.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (btnDelete.IsDenied)
            {
                MessageBox.Show(AppLanguage.T("err.denied"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtCustomerId.Text, out int id))
            {
                MessageBox.Show(AppLanguage.T("cust.select_delete"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string label = string.IsNullOrWhiteSpace(txtCustomerName.Text) ? $"#{id}" : txtCustomerName.Text.Trim();
            var confirm = MessageBox.Show(string.Format(AppLanguage.T("cust.confirm_delete"), label), AppLanguage.T("common.confirm"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    var client = GetAuthenticatedClient();
                    var response = await client.DeleteAsync($"customers/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show(AppLanguage.T("cust.deleted"), AppLanguage.T("common.notice"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadCustomersAsync();
                        ClearInputs();
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                    {
                        MessageBox.Show(AppLanguage.T("err.denied"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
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
        }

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
                var client = GetAuthenticatedClient();
                var result = await client.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCustomers.DataSource = result;
            }
            catch
            {
                MessageBox.Show(AppLanguage.T("err.connection"), AppLanguage.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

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
                // Bỏ qua nếu nội dung phản hồi không hợp lệ
            }

            return string.Empty;
        }

        private void ClearInputs()
        {
            txtCustomerId.Text = string.Empty;
            txtCustomerName.Text = string.Empty;
            txtPhoneNumber.Text = string.Empty;
            txtAddress.Text = string.Empty;
            txtRewardPoints.Text = "0";
            cboMembershipRank.SelectedIndex = 0;
            dgvCustomers.ClearSelection();
            txtCustomerName.Focus();
        }
    }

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
