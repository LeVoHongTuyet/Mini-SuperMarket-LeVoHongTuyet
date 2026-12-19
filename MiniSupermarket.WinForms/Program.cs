namespace MiniSupermarket.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();

        while (true)
        {
            using var login = new FormLogin();
            if (login.ShowDialog() != DialogResult.OK) return;
            using var shell = new FormMainShell();
            Application.Run(shell);
            ApiClientService.Logout();
            if (!shell.LoggedOut) return;
        }
    }
}
