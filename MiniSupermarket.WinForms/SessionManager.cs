using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms
{
    // Lớp tĩnh lưu trữ phiên làm việc (JWT Token & thông tin người dùng) dùng chung cho toàn bộ các Form
    public static class SessionManager
    {
        public static string JwtToken { get; set; } = string.Empty;
        public static string CurrentUsername { get; set; } = string.Empty;
        public static string CurrentFullName { get; set; } = string.Empty;
        public static string CurrentRole { get; set; } = string.Empty;

        // Xóa dữ liệu phiên khi đăng xuất
        public static void Clear()
        {
            JwtToken = string.Empty;
            CurrentUsername = string.Empty;
            CurrentFullName = string.Empty;
            CurrentRole = string.Empty;
        }
    }

    // HttpClient dùng chung trỏ tới https://localhost:7123/api/ - tự gắn Bearer Token theo SessionManager
    public static class ApiClientService
    {
        public static string LastErrorMessage { get; private set; } = string.Empty;

        private static readonly HttpClient _http = new(new HttpClientHandler
        {
            ServerCertificateCustomValidationCallback = HttpClientHandler.DangerousAcceptAnyServerCertificateValidator
        })
        {
            BaseAddress = new Uri("https://localhost:7123/api/")
        };

        // Trả về HttpClient dùng chung (KHÔNG dispose). Header Authorization luôn đồng bộ với SessionManager.JwtToken
        public static HttpClient CreateClient()
        {
            _http.DefaultRequestHeaders.Authorization = string.IsNullOrEmpty(SessionManager.JwtToken)
                ? null
                : new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            return _http;
        }

        // Đăng nhập: lưu đủ Token, Username, FullName, Role vào SessionManager
        public static async Task<bool> LoginAsync(string username, string password)
        {
            LastErrorMessage = string.Empty;
            SessionManager.Clear();
            var client = CreateClient();
            var response = await client.PostAsJsonAsync("auth/login", new { Username = username, Password = password });
            var json = await response.Content.ReadAsStringAsync();

            if (response.IsSuccessStatusCode)
            {
                using var doc = JsonDocument.Parse(json);
                SessionManager.JwtToken = GetProp(doc.RootElement, "token");
                SessionManager.CurrentUsername = GetProp(doc.RootElement, "username");
                SessionManager.CurrentFullName = GetProp(doc.RootElement, "fullName");
                SessionManager.CurrentRole = GetProp(doc.RootElement, "role");
                return true;
            }

            LastErrorMessage = ExtractMessage(json);
            if (string.IsNullOrWhiteSpace(LastErrorMessage))
            {
                LastErrorMessage = "Sai tài khoản hoặc mật khẩu!";
            }

            return false;
        }

        // Đọc thông báo lỗi nghiệp vụ ("message" hoặc "errors") từ response của API
        public static async Task<string> ReadErrorAsync(HttpResponseMessage response)
        {
            var msg = ExtractMessage(await response.Content.ReadAsStringAsync());
            if (!string.IsNullOrWhiteSpace(msg)) return msg;

            return response.StatusCode switch
            {
                System.Net.HttpStatusCode.Unauthorized => "Phiên làm việc hết hạn hoặc chưa đăng nhập!",
                System.Net.HttpStatusCode.Forbidden => "Bạn không có quyền thực hiện thao tác này!",
                _ => $"Lỗi từ Server (HTTP {(int)response.StatusCode})."
            };
        }

        private static string GetProp(JsonElement root, string name)
        {
            foreach (var p in root.EnumerateObject())
            {
                if (string.Equals(p.Name, name, StringComparison.OrdinalIgnoreCase))
                {
                    return p.Value.ValueKind == JsonValueKind.String ? p.Value.GetString() ?? string.Empty : string.Empty;
                }
            }

            return string.Empty;
        }

        private static string ExtractMessage(string json)
        {
            try
            {
                using var doc = JsonDocument.Parse(json);
                if (doc.RootElement.ValueKind != JsonValueKind.Object) return string.Empty;

                var message = GetProp(doc.RootElement, "message");
                if (!string.IsNullOrWhiteSpace(message)) return message;

                foreach (var p in doc.RootElement.EnumerateObject())
                {
                    if (p.Name == "errors" && p.Value.ValueKind == JsonValueKind.Object)
                    {
                        var list = new List<string>();
                        foreach (var f in p.Value.EnumerateObject())
                        {
                            if (f.Value.ValueKind != JsonValueKind.Array) continue;
                            foreach (var item in f.Value.EnumerateArray())
                            {
                                var s = item.GetString();
                                if (!string.IsNullOrWhiteSpace(s)) list.Add(s);
                            }
                        }

                        return string.Join(Environment.NewLine, list);
                    }
                }
            }
            catch
            {
                // Body không phải JSON hợp lệ
            }

            return string.Empty;
        }
    }
}
