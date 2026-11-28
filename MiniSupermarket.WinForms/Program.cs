namespace MiniSupermarket.WinForms;

internal static class Program
{
    [STAThread]
    private static void Main()
    {
        ApplicationConfiguration.Initialize();
        using var context = new ManagementApplicationContext();
        Application.Run(context);
    }
}
