namespace MiniSupermarket.WinForms
{
    public static class SessionManager
    {
        // Lưu trữ JWT Token nhận về từ Server
        public static string JwtToken { get; set; } = string.Empty;

        public static string CurrentUsername { get; set; } = string.Empty;
        public static string CurrentRole { get; set; } = string.Empty;
    }
}
