using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal abstract class Workspace : Form
{
    protected static HttpClient Api => ApiClientService.Client;

    protected Workspace()
    {
        Font = new Font("Segoe UI", 10);
        Padding = new Padding(18);
        BackColor = Color.FromArgb(244, 245, 247);
    }

    protected static DataGridView Grid() => new()
    {
        Dock = DockStyle.Fill, ReadOnly = true, AllowUserToAddRows = false, MultiSelect = false,
        AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill, RowHeadersVisible = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, BackgroundColor = Color.White,
        BorderStyle = BorderStyle.None, RowTemplate = { Height = 35 }
    };

    protected static FlowLayoutPanel Fields() => new()
    {
        Dock = DockStyle.Fill, AutoScroll = true, WrapContents = false,
        FlowDirection = FlowDirection.TopDown, Padding = new Padding(12)
    };

    protected static Label Caption(string text) => new() { Text = text, AutoSize = true, Margin = new Padding(3, 10, 3, 4) };

    protected Button ActionButton(string title, Func<Task> action, bool warning = false)
    {
        var button = new Button { Text = title, Width = 230, Height = 40 };
        GardenTheme.StyleButton(button, primary: true, danger: warning);
        button.Click += async (_, _) => await Run(action);
        return button;
    }

    protected async Task Run(Func<Task> action)
    {
        if (!Enabled) return;
        Enabled = false;
        try { await action(); }
        catch (Exception ex) { if (!IsDisposed) MessageBox.Show(ex.Message, "Không thể thực hiện"); }
        finally { if (!IsDisposed) Enabled = true; }
    }

    protected static async Task RequireSuccess(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        if (response.Content.Headers.ContentType?.MediaType == "text/plain")
            throw new InvalidOperationException(await response.Content.ReadAsStringAsync());
        response.EnsureSuccessStatusCode();
    }
}
