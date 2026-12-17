using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormCategoryManagement : Form
    {
        public FormCategoryManagement()
        {
            InitializeComponent();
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

        // Phân quyền giao diện và tự động tải danh sách nhóm hàng khi mở Form
        private async void FormCategoryManagement_Load(object? sender, EventArgs e)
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
            await LoadDataAsync();
        }

        private void ApplyLanguage()
        {
            menuBar.RefreshLocalization();
            string roleDisplay = AppLanguage.FormatRole(SessionManager.CurrentRole);
            Text = AppLanguage.T("Categories - Mini Supermarket", "Nhóm hàng hóa - Siêu Thị Mini");
            lblTitle.Text = AppLanguage.T("Categories", "Nhóm hàng hóa");
            lblRoleBadge.Text = $"{AppLanguage.T("Role", "Vai trò")}: {roleDisplay}";
            lblId.Text = AppLanguage.T("ID", "Mã");
            lblCategoryName.Text = AppLanguage.T("Name", "Tên nhóm");
            lblDescription.Text = AppLanguage.T("Description", "Mô tả");
            btnAdd.Text = AppLanguage.T("Add", "Thêm");
            btnUpdate.Text = AppLanguage.T("Update", "Sửa");
            btnDelete.Text = AppLanguage.T("Delete", "Xóa");
            btnLoad.Text = AppLanguage.T("Reset", "Làm mới");
            lblKeyword.Text = AppLanguage.T("Search", "Tìm");
            txtKeyword.PlaceholderText = AppLanguage.T("Search...", "Tìm kiếm...");
            btnSearch.Text = AppLanguage.T("Search", "Tìm");
            FormatGridColumns();
        }

        // Đặt tiêu đề cột theo ngôn ngữ đang chọn cho DataGridView
        private void FormatGridColumns()
        {
            if (dgvCategories.Columns["CategoryId"] is DataGridViewColumn colId)
            {
                colId.HeaderText = AppLanguage.T("ID", "Mã");
                colId.FillWeight = 14;
            }
            if (dgvCategories.Columns["CategoryName"] is DataGridViewColumn colName)
            {
                colName.HeaderText = AppLanguage.T("Category Name", "Tên nhóm hàng");
                colName.FillWeight = 36;
            }
            if (dgvCategories.Columns["Description"] is DataGridViewColumn colDesc)
            {
                colDesc.HeaderText = AppLanguage.T("Description", "Mô tả");
                colDesc.FillWeight = 50;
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

        // Gọi API GET lấy danh sách nhóm hàng và đổ lên DataGridView
        private async Task LoadDataAsync()
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var categories = await client.GetFromJsonAsync<List<CategoryDto>>("categories");
                dgvCategories.DataSource = categories;
                FormatGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi quyền truy cập hoặc mất kết nối: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút Tải lại dữ liệu
        private async void btnLoad_Click(object? sender, EventArgs e)
        {
            await LoadDataAsync();
        }

        // Khi click vào một dòng trên DataGridView: Đưa dữ liệu lên các ô nhập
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

        // Nút THÊM MỚI (POST /api/categories)
        private async void btnAdd_Click(object? sender, EventArgs e)
        {
            try
            {
                using var client = GetAuthenticatedClient();
                var newCat = new
                {
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                var response = await client.PostAsJsonAsync("categories", newCat);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Thêm mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Thêm mới thất bại! Vui lòng kiểm tra tên nhóm hàng hoặc quyền truy cập.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút CẬP NHẬT (PUT /api/categories/{id})
        private async void btnUpdate_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần sửa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using var client = GetAuthenticatedClient();
                var updateCat = new
                {
                    CategoryId = id,
                    CategoryName = txtCategoryName.Text.Trim(),
                    Description = txtDescription.Text.Trim()
                };

                var response = await client.PutAsJsonAsync($"categories/{id}", updateCat);
                if (response.IsSuccessStatusCode)
                {
                    MessageBox.Show("Cập nhật thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    await LoadDataAsync();
                    ClearInputs();
                }
                else
                {
                    MessageBox.Show("Cập nhật thất bại!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        // Nút XÓA (DELETE /api/categories/{id})
        private async void btnDelete_Click(object? sender, EventArgs e)
        {
            if (!int.TryParse(txtId.Text, out int id))
            {
                MessageBox.Show("Vui lòng chọn nhóm hàng cần xóa!", "Cảnh báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var confirm = MessageBox.Show($"Bạn có chắc muốn xóa nhóm hàng ID = {id}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
            if (confirm == DialogResult.Yes)
            {
                try
                {
                    using var client = GetAuthenticatedClient();
                    var response = await client.DeleteAsync($"categories/{id}");
                    if (response.IsSuccessStatusCode)
                    {
                        MessageBox.Show("Xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        await LoadDataAsync();
                        ClearInputs();
                    }
                    else if (response.StatusCode == System.Net.HttpStatusCode.Forbidden)
                    {
                        MessageBox.Show("Bạn không có quyền xóa nhóm hàng! Chỉ Admin mới được phép.", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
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

        // Nút TÌM KIẾM (GET /api/categories/search?keyword=...)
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
                using var client = GetAuthenticatedClient();
                var result = await client.GetFromJsonAsync<List<CategoryDto>>($"categories/search?keyword={Uri.EscapeDataString(keyword)}");
                dgvCategories.DataSource = result;
                FormatGridColumns();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Không tìm thấy kết quả phù hợp: " + ex.Message, "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }

        // Xóa trắng các ô nhập liệu
        private void ClearInputs()
        {
            txtId.Text = string.Empty;
            txtCategoryName.Text = string.Empty;
            txtDescription.Text = string.Empty;
        }
    }

    // DTO trung gian hứng dữ liệu JSON trả về từ Server
    public class CategoryDto
    {
        public int CategoryId { get; set; }
        public string CategoryName { get; set; } = string.Empty;
        public string? Description { get; set; }
    }
}
