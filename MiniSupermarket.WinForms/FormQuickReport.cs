using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    public partial class FormQuickReport : Form
    {
        public FormQuickReport()
        {
            InitializeComponent();
        }

        private async void FormQuickReport_Load(object? sender, EventArgs e) => await RunReportAsync();

        private async void btnRunReport_Click(object? sender, EventArgs e) => await RunReportAsync();

        // GET /api/orders/quick-report?date=yyyy-MM-dd
        private async Task RunReportAsync()
        {
            if (!string.Equals(SessionManager.CurrentRole, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Bạn không có quyền xem dữ liệu tài chính của siêu thị!", "Từ chối truy cập", MessageBoxButtons.OK, MessageBoxIcon.Stop);
                return;
            }

            btnRunReport.Enabled = false;
            try
            {
                string date = dtpReportDate.Value.ToString("yyyy-MM-dd");
                var response = await ApiClientService.CreateClient().GetAsync($"orders/quick-report?date={date}");
                if (!response.IsSuccessStatusCode)
                {
                    MessageBox.Show(await ApiClientService.ReadErrorAsync(response), "Không tải được báo cáo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                using var doc = JsonDocument.Parse(await response.Content.ReadAsStringAsync());
                int orders = 0;
                decimal revenue = 0;
                string best = "Không có";
                foreach (var p in doc.RootElement.EnumerateObject())
                {
                    if (p.Name.Equals("totalOrders", StringComparison.OrdinalIgnoreCase)) orders = p.Value.GetInt32();
                    else if (p.Name.Equals("totalRevenue", StringComparison.OrdinalIgnoreCase)) revenue = p.Value.GetDecimal();
                    else if (p.Name.Equals("bestSeller", StringComparison.OrdinalIgnoreCase)) best = p.Value.GetString() ?? "Không có";
                }

                lblTotalOrders.Text = orders.ToString("N0");
                lblTotalRevenue.Text = $"{revenue:N0} đ";
                lblBestSeller.Text = best;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi kết nối Server: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
            finally
            {
                btnRunReport.Enabled = true;
            }
        }
    }
}
