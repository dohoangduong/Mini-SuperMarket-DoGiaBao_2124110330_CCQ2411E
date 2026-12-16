namespace MiniSupermarket.WinForms
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Vòng đời: Login -> MainShell. Đăng xuất quay lại Login; đóng MainShell thì thoát hẳn ứng dụng.
            while (true)
            {
                using (var login = new FormLogin())
                {
                    if (login.ShowDialog() != DialogResult.OK)
                    {
                        break;
                    }
                }

                using var shell = new FormMainShell();
                Application.Run(shell);

                if (!shell.IsLoggingOut)
                {
                    break;
                }
            }
        }
    }
}
