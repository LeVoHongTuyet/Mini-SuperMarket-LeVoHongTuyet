using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal sealed class FormQuickReport : Workspace
{
    record Summary(int TotalOrders, decimal TotalRevenue, string BestSeller);
    readonly DateTimePicker date = new() { Format = DateTimePickerFormat.Custom, CustomFormat = "dd/MM/yyyy" };

    public FormQuickReport()
    {
        var toolbar = new FlowLayoutPanel { Dock = DockStyle.Top, Height = 65 };
        var cards = new TableLayoutPanel { Dock = DockStyle.Top, Height = 175, ColumnCount = 3 };
        Controls.Add(cards);
        Controls.Add(toolbar);
        Label Card(string title, Color color)
        {
            cards.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
            var card = new Panel { Dock = DockStyle.Fill, BackColor = color, ForeColor = Color.White, Padding = new Padding(16) };
            var value = new Label { Dock = DockStyle.Fill, Font = new Font("Segoe UI", 17, FontStyle.Bold), Text = "—" };
            card.Controls.Add(value);
            card.Controls.Add(new Label { Text = title, Dock = DockStyle.Top, Height = 38 });
            cards.Controls.Add(card);
            return value;
        }
        var orders = Card("Tổng số hóa đơn", Color.FromArgb(38, 75, 143));
        var revenue = Card("Tổng doanh thu", Color.FromArgb(10, 113, 89));
        var best = Card("Mặt hàng bán chạy nhất", Color.FromArgb(134, 72, 34));
        async Task LoadReport()
        {
            if (SessionManager.CurrentRole != "Admin") throw new UnauthorizedAccessException("Chỉ Admin được xem báo cáo.");
            var data = await Api.GetFromJsonAsync<Summary>($"orders/report?date={date.Value:yyyy-MM-dd}");
            orders.Text = data!.TotalOrders.ToString();
            revenue.Text = $"{data.TotalRevenue:N0} đ";
            best.Text = data.BestSeller;
        }
        date.ValueChanged += (_, _) => orders.Text = revenue.Text = best.Text = "—";
        toolbar.Controls.AddRange([Caption("Ngày bán"), date, ActionButton("Xem báo cáo", LoadReport)]);
        Shown += async (_, _) => await Run(LoadReport);
    }
}
