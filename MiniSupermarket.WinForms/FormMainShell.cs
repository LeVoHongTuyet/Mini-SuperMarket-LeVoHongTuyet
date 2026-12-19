namespace MiniSupermarket.WinForms;

public sealed class FormMainShell : Form
{
    readonly Panel panelMainContent = new() { Dock = DockStyle.Fill, AutoScroll = true };
    readonly Label lblTitle = new() { Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
        Font = new Font("Segoe UI", 14, FontStyle.Bold) };
    Form? active;
    Button? selected;
    public bool LoggedOut { get; private set; }

    public FormMainShell()
    {
        Text = "Mộc Garden • Hệ thống quản lý bán lẻ và tồn kho";
        Size = new Size(1280, 720);
        MinimumSize = new Size(1024, 640);
        StartPosition = FormStartPosition.CenterScreen;
        Font = new Font("Segoe UI", 10);
        BackColor = GardenTheme.Canvas;
        ForeColor = GardenTheme.Ink;
        var sidebar = new Panel { Dock = DockStyle.Left, Width = 260, BackColor = GardenTheme.Nav, Padding = new Padding(12) };
        var header = new Panel { Dock = DockStyle.Top, Height = 68, BackColor = Color.White, Padding = new Padding(22, 0, 22, 0) };
        var role = SessionManager.CurrentRole;
        var username = SessionManager.CurrentUsername;
        header.Controls.Add(lblTitle);
        var profile = new Panel { Dock = DockStyle.Right, Width = Math.Clamp(TextRenderer.MeasureText(username, GardenTheme.Strong).Width + 60, 134, 265) };
        profile.Controls.Add(new Label { Text = username, Font = GardenTheme.Strong, AutoEllipsis = true,
            Location = new Point(50, 11), Size = new Size(profile.Width - 50, 23) });
        profile.Controls.Add(new Label { Text = role, ForeColor = GardenTheme.Muted,
            Location = new Point(50, 34), Size = new Size(profile.Width - 50, 23) });
        profile.Paint += (_, e) =>
        {
            e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
            using var brush = new SolidBrush(GardenTheme.Mint);
            var circle = new Rectangle(0, 14, 39, 39);
            e.Graphics.FillEllipse(brush, circle);
            TextRenderer.DrawText(e.Graphics, username[..Math.Min(2, username.Length)].ToUpperInvariant(),
                GardenTheme.Strong, circle, GardenTheme.Green, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        };
        header.Controls.Add(profile);
        Controls.Add(panelMainContent);
        Controls.Add(header);
        Controls.Add(sidebar);
        var logo = new Label { Dock = DockStyle.Top, Height = 56, Text = "Mộc Garden", Padding = new Padding(52, 0, 0, 0),
            TextAlign = ContentAlignment.MiddleLeft, Font = lblTitle.Font, ForeColor = Color.White };
        logo.Paint += (_, e) => GardenTheme.DrawLeaf(e.Graphics, new Rectangle(6, 8, 39, 39));
        sidebar.Controls.Add(logo);
        sidebar.Controls.Add(new Label { Text = "ĐIỀU HƯỚNG", Location = new Point(24, 92), AutoSize = true,
            Font = new Font("Segoe UI Semibold", 8.5f), ForeColor = Color.FromArgb(155, 193, 180) });

        int y = 122;
        void MenuItem(string icon, string title, string otherRole, Func<Form> create, string initialRole = "")
        {
            bool Allowed() => SessionManager.CurrentRole == "Admin" || SessionManager.CurrentRole == otherRole;
            if (!Allowed()) return;
            var button = MakeButton(icon, title);
            button.Top = y;
            y += 50;
            sidebar.Controls.Add(button);
            void Open()
            {
                if (!Allowed()) { MessageBox.Show("Bạn không có quyền truy cập chức năng này."); return; }
                if (selected == button || active is { Enabled: false }) return;
                if (active is FormPOS pos && !pos.CanLeave()) return;
                active?.Dispose();
                if (selected != null) selected.BackColor = sidebar.BackColor;
                selected = button;
                selected.BackColor = GardenTheme.Green;
                lblTitle.Text = title;
                active = create();
                active.TopLevel = false;
                active.FormBorderStyle = FormBorderStyle.None;
                GardenTheme.Apply(active);
                active.Dock = DockStyle.Fill;
                panelMainContent.Controls.Add(active);
                active.Show();
            }
            button.Click += (_, _) => Open();
            if (role == initialRole) Load += (_, _) => Open();
        }
        MenuItem("\uE7BF", "Bán hàng (POS)", "Cashier", () => new FormPOS(), "Cashier");
        MenuItem("\uE8FD", "Quản lý danh mục", "Warehouse", () => new FormCategoryManagement(), "Admin");
        MenuItem("\uE7B8", "Sản phẩm và kho", "Warehouse", () => new FormProductManagement(), "Warehouse");
        MenuItem("\uE716", "Quản lý khách hàng", "Cashier", () => new FormCustomerManagement());
        MenuItem("\uE9D2", "Báo cáo doanh thu", "Admin", () => new FormQuickReport());
        MenuItem("\uE77B", "Quản trị tài khoản", "Admin", () => new FormUserManagement());
        var logout = MakeButton("\uF3B1", "Đăng xuất");
        logout.Dock = DockStyle.Bottom;
        logout.Height = 60;
        sidebar.Controls.Add(logout);

        void FitSidebar()
        {
            var buttons = sidebar.Controls.OfType<Button>().ToArray();
            int RequiredWidth(Control item) =>
                TextRenderer.MeasureText(item.Text, item.Font).Width + item.Padding.Horizontal + 16;

            int contentWidth = Math.Max(RequiredWidth(logo), buttons.Max(RequiredWidth));
            sidebar.Width = Math.Max(260, contentWidth + sidebar.Padding.Horizontal);
            foreach (var button in buttons)
            {
                button.Left = sidebar.Padding.Left;
                button.Width = sidebar.ClientSize.Width - sidebar.Padding.Horizontal;
            }
        }
        FitSidebar();
        FontChanged += (_, _) => FitSidebar();
        DpiChanged += (_, _) => BeginInvoke(FitSidebar);

        logout.Click += (_, _) =>
        {
            if (active is { Enabled: false } || MessageBox.Show("Đăng xuất phiên hiện tại?", "Xác nhận",
                MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            LoggedOut = true;
            Close();
        };
        FormClosing += (_, e) =>
        {
            if (active is FormPOS pos && (!pos.Enabled || !pos.CanLeave()))
            {
                LoggedOut = false;
                e.Cancel = true;
            }
        };
        if (role is not ("Admin" or "Cashier" or "Warehouse"))
            Shown += (_, _) => { MessageBox.Show("Vai trò không hợp lệ."); LoggedOut = true; Close(); };
    }

    static Button MakeButton(string icon, string title)
    {
        var button = new Button
        {
            Text = title, Height = 45, TextAlign = ContentAlignment.MiddleLeft,
            Padding = new Padding(40, 0, 0, 0), Cursor = Cursors.Hand,
            BackColor = GardenTheme.Nav, ForeColor = Color.White, FlatStyle = FlatStyle.Flat,
            FlatAppearance = { BorderSize = 0, MouseOverBackColor = Color.FromArgb(26, 95, 77) }
        };
        button.Paint += (_, e) => TextRenderer.DrawText(e.Graphics, icon, GardenTheme.Symbols,
            new Rectangle(6, 0, 32, button.Height), Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        return button;
    }
}
