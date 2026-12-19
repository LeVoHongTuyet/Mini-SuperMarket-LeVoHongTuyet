using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal sealed class FormUserManagement : Workspace
{
    record Employee(int UserId, string Username, string FullName, string Role, bool IsActive);
    readonly DataGridView users = Grid();
    readonly TextBox login = new() { Width = 230, MaxLength = 50 };
    readonly TextBox name = new() { Width = 230, MaxLength = 100 };
    readonly TextBox password = new() { Width = 230, UseSystemPasswordChar = true };
    readonly ComboBox role = new() { Width = 230, DropDownStyle = ComboBoxStyle.DropDownList };
    readonly Button save;
    readonly Button reset;
    readonly Button toggle;
    readonly Button add = new() { Text = "Nhập mới", Width = 230, Height = 38 };
    readonly Label status = Caption("");
    Employee? selected;

    public FormUserManagement()
    {
        role.Items.AddRange(["Admin", "Cashier", "Warehouse"]);
        role.SelectedIndex = 1;
        var fields = Fields();
        fields.Dock = DockStyle.Right;
        fields.Width = 290;
        fields.BackColor = Color.White;
        fields.Padding = new Padding(24, 10, 10, 10);
        login.PlaceholderText = "Tên đăng nhập mới";
        name.PlaceholderText = "Họ và tên nhân viên";
        save = ActionButton("Tạo tài khoản", SaveAccount);
        reset = ActionButton("Đặt lại mật khẩu", () => Change(true));
        toggle = ActionButton("Khóa tài khoản", () => Change(false), true);
        GardenTheme.StyleButton(add);
        GardenTheme.StyleButton(reset);
        add.Click += (_, _) =>
        {
            users.ClearSelection();
            ShowEmployee(null);
            login.Focus();
        };
        status.ForeColor = GardenTheme.Green;
        status.MaximumSize = new Size(230, 0);
        fields.Controls.AddRange([Caption("Tên đăng nhập"), login, Caption("Họ tên"), name,
            Caption("Vai trò"), role, Caption("Mật khẩu mới"), password,
            save, add, reset, toggle, status]);
        Controls.Add(users);
        Controls.Add(fields);
        users.SelectionChanged += (_, _) => ShowEmployee(users.SelectedRows.Count == 1
            ? users.SelectedRows[0].DataBoundItem as Employee : null);
        ShowEmployee(null);
        Shown += async (_, _) => await Run(() => RefreshList());
    }

    void ShowEmployee(Employee? employee)
    {
        selected = employee;
        bool editing = employee != null;
        bool self = editing && string.Equals(employee!.Username, SessionManager.CurrentUsername, StringComparison.OrdinalIgnoreCase);
        login.Text = employee?.Username ?? "";
        name.Text = employee?.FullName ?? "";
        role.SelectedItem = employee?.Role ?? "Cashier";
        login.ReadOnly = self;
        role.Enabled = !self;
        password.Clear();
        password.PlaceholderText = editing ? "Để trống nếu giữ nguyên" : "Nhập mật khẩu mới";
        save.Text = editing ? "Lưu thay đổi" : "Tạo tài khoản";
        add.Visible = reset.Visible = toggle.Visible = editing;
        toggle.Enabled = !self;
        toggle.Text = employee?.IsActive == false ? "Mở khóa tài khoản" : "Khóa tài khoản";
        status.Text = self ? "Bạn đang dùng tài khoản này." : "";
    }

    async Task RefreshList(int? selectedId = null)
    {
        users.DataSource = await Api.GetFromJsonAsync<List<Employee>>("users");
        users.Columns["UserId"]!.Visible = false;
        users.Columns["Username"]!.HeaderText = "Tài khoản";
        users.Columns["FullName"]!.HeaderText = "Họ và tên";
        users.Columns["Role"]!.HeaderText = "Vai trò";
        users.Columns["IsActive"]!.HeaderText = "Hoạt động";
        users.ClearSelection();
        if (selectedId is null) return;
        foreach (DataGridViewRow row in users.Rows)
        {
            if (row.DataBoundItem is not Employee employee || employee.UserId != selectedId) continue;
            users.CurrentCell = row.Cells["Username"];
            row.Selected = true;
            break;
        }
    }

    async Task SaveAccount()
    {
        var id = selected?.UserId;
        if (string.IsNullOrWhiteSpace(login.Text) || string.IsNullOrWhiteSpace(name.Text))
            throw new InvalidOperationException("Nhập tên đăng nhập và họ tên nhân viên.");
        if (id == null && string.IsNullOrWhiteSpace(password.Text))
            throw new InvalidOperationException("Nhập mật khẩu cho tài khoản mới.");
        if (id != null && password.TextLength > 0)
            throw new InvalidOperationException("Để trống mật khẩu khi lưu thông tin. Dùng nút Đặt lại mật khẩu để đổi mật khẩu.");
        using var res = id == null
            ? await Api.PostAsJsonAsync("users", new { Username = login.Text, FullName = name.Text,
                Password = password.Text, Role = role.Text })
            : await Api.PutAsJsonAsync($"users/{id}", new { Username = login.Text, FullName = name.Text, Role = role.Text });
        await RequireSuccess(res);
        password.Clear();
        await RefreshList(id);
        status.Text = id == null ? "Đã tạo tài khoản." : "Đã lưu thay đổi.";
    }

    async Task Change(bool reset)
    {
        if (selected is not Employee u)
            throw new InvalidOperationException("Chọn một tài khoản trước.");
        if (reset && string.IsNullOrWhiteSpace(password.Text))
            throw new InvalidOperationException("Nhập mật khẩu mới trước khi đặt lại.");
        if (login.Text != u.Username || name.Text != u.FullName || role.Text != u.Role)
            throw new InvalidOperationException("Hãy lưu thay đổi thông tin nhân viên trước.");
        var operation = reset ? "Đặt lại mật khẩu cho" : u.IsActive ? "Khóa" : "Mở khóa";
        if (MessageBox.Show($"{operation} {u.Username}?", "Xác nhận", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
        using var res = reset
            ? await Api.PutAsJsonAsync($"users/{u.UserId}/password", new { Password = password.Text })
            : await Api.PutAsJsonAsync($"users/{u.UserId}/active", !u.IsActive);
        await RequireSuccess(res);
        password.Clear();
        await RefreshList(u.UserId);
        status.Text = reset ? "Đã đặt lại mật khẩu." : u.IsActive ? "Đã khóa tài khoản." : "Đã mở khóa tài khoản.";
    }
}
