using System.Net.Http;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form, ILocalizableForm
    {
        public FormCategoryManagement()
        {
            InitializeComponent();
        }

        private HttpClient GetAuthenticatedClient()
        {
            return ApiClientService.CreateClient();
        }

        private async void FormCategoryManagement_Load(object? sender, EventArgs e)
        {
            dgvCategories.Columns.Clear();
            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn { Name = "CategoryId", DataPropertyName = "CategoryId", HeaderText = AppLanguage.T("cat.id"), FillWeight = 15 });
            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn { Name = "CategoryName", DataPropertyName = "CategoryName", HeaderText = AppLanguage.T("cat.name"), FillWeight = 35 });
            dgvCategories.Columns.Add(new DataGridViewTextBoxColumn { Name = "Description", DataPropertyName = "Description", HeaderText = AppLanguage.T("cat.desc"), FillWeight = 50 });

            string role = (SessionManager.CurrentRole ?? string.Empty).Trim().ToUpperInvariant();
            bool canDelete = role == "ADMIN" || role == "WAREHOUSE";
            btnDelete.IsDenied = !canDelete;

            ApplyLanguage();
            await LoadDataAsync();
        }

        public void ApplyLanguage()
        {
            Text = AppLanguage.T("cat.title");
            lblTitle.Text = AppLanguage.T("cat.title");
            txtKeyword.PlaceholderText = AppLanguage.T("cat.search_placeholder");
            btnSearch.Text = AppLanguage.T("common.search");
            btnLoad.Text = AppLanguage.T("common.refresh");
            lblDetailTitle.Text = AppLanguage.T("cat.detail_title");
            lblId.Text = AppLanguage.T("cat.id");
            lblCategoryName.Text = AppLanguage.T("cat.name");
            lblDescription.Text = AppLanguage.T("cat.desc");
            btnAdd.Text = AppLanguage.T("common.add");
            btnUpdate.Text = AppLanguage.T("common.update");
            btnDelete.Text = AppLanguage.T("common.delete");
            btnClear.Text = AppLanguage.T("common.clear");

            if (dgvCategories.Columns.Count > 0)
            {
                dgvCategories.Columns["CategoryId"]!.HeaderText = AppLanguage.T("cat.id");
                dgvCategories.Columns["CategoryName"]!.HeaderText = AppLanguage.T("cat.name");
                dgvCategories.Columns["Description"]!.HeaderText = AppLanguage.T("cat.desc");
            }
        }

        private async Task LoadDataAsync()
        {
            try
            {
                var client = GetAuthenticatedClient();
                var categories = await client.GetFromJsonAsync<List<CategoryDto>>("categories");
                dgvCategories.DataSource = categories;
                dgvCategories.ClearSelection();
            }
            catch
            {
                MessageBox.Show(AppLanguage.T("err.connection"), AppLanguage.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            txtKeyword.Clear();
            await LoadDataAsync();
        }

        private void dgvCategories_CellClick(object? sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                DataGridViewRow row = dgvCategories.Rows[e.RowIndex];
                txtId.Text = row.Cells["CategoryId"]?.Value?.ToString() ?? string.Empty;
                txtCategoryName.Text = row.Cells["CategoryName"]?.Value?.ToString() ?? string.Empty;
                txtDescription.Text = row.Cells["Description"]?.Value?.ToString() ?? string.Empty;
            }
        }

        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtCategoryName.Text))
            {
                MessageBox.Show(AppLanguage.T("cat.validate_name"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var client = GetAuthenticatedClient();
                var newCat = new
                {
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                var response = await client.PostAsJsonAsync("categories", newCat);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(AppLanguage.T("cat.added"), AppLanguage.T("common.notice"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show(AppLanguage.T("cat.add_failed"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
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
                MessageBox.Show(AppLanguage.T("cat.select_edit"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                var client = GetAuthenticatedClient();
                var updateCat = new
                {
                    CategoryId = id,
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                var response = await client.PutAsJsonAsync($"categories/{id}", updateCat);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show(AppLanguage.T("cat.updated"), AppLanguage.T("common.notice"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                    ClearInputs();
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

        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (btnDelete.IsDenied)
            {
                MessageBox.Show(AppLanguage.T("err.denied"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show(AppLanguage.T("cat.select_delete"), AppLanguage.T("common.warning"), MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string label = string.IsNullOrWhiteSpace(txtCategoryName.Text) ? $"#{id}" : txtCategoryName.Text.Trim();
            var confirm = MessageBox.Show(string.Format(AppLanguage.T("cat.confirm_delete"), label), AppLanguage.T("common.confirm"), MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    var client = GetAuthenticatedClient();
                    var response = await client.DeleteAsync($"categories/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show(AppLanguage.T("cat.deleted"), AppLanguage.T("common.notice"), MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadDataAsync();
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
                await LoadDataAsync();
                return;
            }

            try
            {
                var client = GetAuthenticatedClient();
                var result = await client.GetFromJsonAsync<List<CategoryDto>>($"categories/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCategories.DataSource = result;
            }
            catch
            {
                MessageBox.Show(AppLanguage.T("err.connection"), AppLanguage.T("common.error"), MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void ClearInputs()
        {
            txtId.Text = string.Empty;
            txtCategoryName.Text = string.Empty;
            txtDescription.Text = string.Empty;
            dgvCategories.ClearSelection();
            txtCategoryName.Focus();
        }
    }

    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
