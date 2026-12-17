namespace MiniSupermarket.WinForms
{
    public enum UiLang
    {
        English,
        Vietnamese
    }

    // Mục hiển thị cho ComboBox: giữ nguyên Value gốc cho API/DB, chỉ đổi Text theo ngôn ngữ UI
    public sealed class ComboOption
    {
        public string Value { get; }
        public string Text { get; }

        public ComboOption(string value, string text)
        {
            Value = value;
            Text = text;
        }
    }

    // Bộ chuyển đổi ngôn ngữ UI nhẹ (Mặc định: English), tự động cập nhật mọi Form đang mở
    public static class AppLanguage
    {
        public static UiLang Current { get; private set; } = UiLang.English;

        public static event Action? LanguageChanged;

        public static void Set(UiLang lang)
        {
            if (Current == lang) return;
            Current = lang;
            LanguageChanged?.Invoke();
        }

        public static string T(string en, string vi) => Current == UiLang.English ? en : vi;

        public static string FormatRole(string? role)
        {
            if (string.Equals(role, "Admin", StringComparison.OrdinalIgnoreCase))
            {
                return T("Admin", "Quản lý");
            }

            if (string.Equals(role, "Cashier", StringComparison.OrdinalIgnoreCase))
            {
                return T("Cashier", "Thu ngân");
            }

            return string.IsNullOrWhiteSpace(role) ? "-" : role;
        }

        public static List<ComboOption> GetMembershipRankOptions() => new()
        {
            new ComboOption("Chuẩn", T("Standard", "Chuẩn")),
            new ComboOption("Bạc", T("Silver", "Bạc")),
            new ComboOption("Vàng", T("Gold", "Vàng")),
            new ComboOption("Bạch Kim", T("Platinum", "Bạch Kim"))
        };

        public static List<ComboOption> GetRoleOptions() => new()
        {
            new ComboOption("Admin", T("Admin", "Quản lý")),
            new ComboOption("Cashier", T("Cashier", "Thu ngân"))
        };
    }
}
