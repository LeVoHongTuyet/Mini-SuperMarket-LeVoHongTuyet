namespace MiniSupermarket.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Thay đổi Form khởi chạy đầu tiên là FormLogin thay vì Form quản lý
        using var loginForm = new FormLogin();
        if (loginForm.ShowDialog() != DialogResult.OK)
        {
            return;
        }

        // Sau khi đăng nhập thành công, giữ luồng chuyển giữa hai form quản lý hiện có
        using var context = new ManagementApplicationContext();
        Application.Run(context);
    }
}
