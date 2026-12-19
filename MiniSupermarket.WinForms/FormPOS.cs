using System.Net.Http.Json;

namespace MiniSupermarket.WinForms;

internal sealed class FormPOS : Workspace
{
    record Line(int ProductId, string ProductName, decimal UnitPrice, int Quantity)
    {
        public decimal TotalPrice => UnitPrice * Quantity;
    }
    record Receipt(string OrderCode, decimal TotalAmount);
    readonly List<Line> cart = [];
    readonly DataGridView grid = Grid();
    readonly DataGridView choices = Grid();
    readonly TextBox search = new() { Dock = DockStyle.Fill, PlaceholderText = "Tên hoặc mã vạch", AccessibleName = "Tìm sản phẩm" };
    readonly ComboBox groups = new() { Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList, AccessibleName = "Nhóm hàng" };
    readonly Label catalogTitle = Row("Chọn nhanh   ·   F3");
    readonly Button reload = new() { Text = "Tải lại", Dock = DockStyle.Right, Width = 86 };
    List<ProductDto> catalog = [];
    readonly TextBox barcode = new() { PlaceholderText = "Quét hoặc nhập mã vạch", MaxLength = 50, AccessibleName = "Mã vạch" };
    readonly TextBox phone = new() { MaxLength = 10, PlaceholderText = "Nhập số điện thoại", AccessibleName = "Điện thoại thành viên" };
    readonly TextBox cash = new() { PlaceholderText = "0", AccessibleName = "Tiền khách đưa" };
    readonly Label customer = Row("Khách vãng lai");
    readonly Label total = Row("0 đ");
    readonly Label change = Row("—");
    readonly Label count = Row("Giỏ hàng");
    readonly Button remove = new() { Text = "Xóa dòng", Dock = DockStyle.Right, Width = 100 };
    readonly Button checkout;
    readonly Button cancel;
    readonly Font cartIcon = new("Segoe MDL2 Assets", 30);
    decimal Amount => cart.Sum(l => l.TotalPrice);

    static Label Row(string title) => new()
    {
        Text = title, Dock = DockStyle.Fill, TextAlign = ContentAlignment.MiddleLeft,
        Font = GardenTheme.Strong, AutoEllipsis = true, Margin = Padding.Empty
    };

    static Panel Input(TextBox box, string hint)
    {
        var frame = new Panel { Dock = DockStyle.Fill, BackColor = Color.White, Padding = new Padding(12, 10, 10, 6),
            Margin = new Padding(0, 1, 0, 2) };
        var key = Row(hint);
        key.Dock = DockStyle.Right;
        key.Width = 54;
        key.ForeColor = GardenTheme.Muted;
        key.TextAlign = ContentAlignment.MiddleRight;
        box.BorderStyle = BorderStyle.None;
        box.Dock = DockStyle.Fill;
        box.Font = new Font("Segoe UI", 11);
        frame.Controls.Add(box);
        frame.Controls.Add(key);
        frame.Paint += (_, e) =>
        {
            using var pen = new Pen(box.Focused ? GardenTheme.Green : GardenTheme.Line, box.Focused ? 2 : 1);
            e.Graphics.DrawRectangle(pen, 1, 1, frame.Width - 3, frame.Height - 3);
        };
        box.GotFocus += (_, _) => frame.Invalidate();
        box.LostFocus += (_, _) => frame.Invalidate();
        frame.Click += (_, _) => box.Focus();
        return frame;
    }

    public FormPOS()
    {
        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, RowCount = 1 };
        layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100));
        var side = new ColumnStyle(SizeType.Absolute, 340);
        layout.ColumnStyles.Add(side);
        layout.SizeChanged += (_, _) => side.Width = Math.Clamp(layout.Width * 0.35f, 296, 430);
        Controls.Add(layout);
        var left = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, BackColor = Color.White,
            Padding = new Padding(16, 10, 16, 16), Margin = new Padding(0, 0, 16, 0) };
        layout.Controls.Add(left, 0, 0);
        AddRow(left, Row("Mã vạch sản phẩm   ·   F2"), 34);
        AddRow(left, Input(barcode, "Enter"), 46);
        var cartHeader = new Panel { Dock = DockStyle.Fill, Padding = new Padding(0, 10, 0, 10), Margin = Padding.Empty };
        GardenTheme.StyleButton(remove, danger: true);
        remove.Click += (_, _) =>
        {
            if (grid.CurrentRow?.DataBoundItem is not Line item) return;
            cart.Remove(item);
            RefreshCart();
            barcode.Focus();
        };
        cartHeader.Controls.Add(count);
        cartHeader.Controls.Add(remove);
        AddRow(left, cartHeader, 56);
        grid.Margin = Padding.Empty;
        grid.Paint += DrawEmptyCart;
        AddRow(left, grid, 0);
        left.RowStyles[3].Height = 45;
        left.RowStyles.Add(new RowStyle(SizeType.Percent, 55));
        left.Controls.Add(QuickPicker(), 0, 4);

        checkout = ActionButton("Thanh toán     F9", Checkout);
        cancel = ActionButton("Hủy giỏ hàng", () =>
        {
            if (CanLeave()) ClearCart();
            return Task.CompletedTask;
        }, true);
        layout.Controls.Add(PaymentPanel(), 1, 0);
        Disposed += (_, _) => cartIcon.Dispose();
        barcode.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await Run(Scan);
            barcode.Focus();
        };
        phone.TextChanged += (_, _) => customer.Text = phone.TextLength == 0 ? "Khách vãng lai" : "Nhấn Enter để tra cứu";
        phone.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            await Run(FindCustomer);
        };
        cash.TextChanged += (_, _) => CalculateChange();
        Shown += async (_, _) => { barcode.Focus(); await LoadCatalog(); };
        RefreshCart();
    }

    Control QuickPicker()
    {
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, Margin = Padding.Empty };
        var heading = new Panel { Dock = DockStyle.Fill, Margin = new Padding(0, 6, 0, 4) };
        GardenTheme.StyleButton(reload);
        reload.Click += async (_, _) => await LoadCatalog();
        heading.Controls.Add(catalogTitle);
        heading.Controls.Add(reload);
        AddRow(panel, heading, 44);
        var filters = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 2, Margin = Padding.Empty };
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 55));
        filters.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 45));
        filters.Controls.Add(search, 0, 0);
        filters.Controls.Add(groups, 1, 0);
        AddRow(panel, filters, Math.Max(search.PreferredHeight, groups.PreferredHeight) + 10);
        choices.AutoGenerateColumns = false;
        choices.Cursor = Cursors.Hand;
        choices.Margin = Padding.Empty;
        choices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.ProductName), HeaderText = "Tên sản phẩm", FillWeight = 200 });
        choices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.Price), HeaderText = "Đơn giá",
            DefaultCellStyle = new DataGridViewCellStyle { Format = "#,##0.## đ", Alignment = DataGridViewContentAlignment.MiddleRight } });
        choices.Columns.Add(new DataGridViewTextBoxColumn { DataPropertyName = nameof(ProductDto.Unit), HeaderText = "ĐVT", FillWeight = 60 });
        choices.Columns.Add(new DataGridViewButtonColumn { Text = "+ Thêm", UseColumnTextForButtonValue = true,
            FlatStyle = FlatStyle.Flat, Width = 86, AutoSizeMode = DataGridViewAutoSizeColumnMode.None,
            DefaultCellStyle = new DataGridViewCellStyle { BackColor = GardenTheme.Mint, ForeColor = GardenTheme.Green } });
        AddRow(panel, choices, 0);
        choices.CellClick += async (_, e) =>
        {
            if (e.RowIndex >= 0 && choices.Rows[e.RowIndex].DataBoundItem is ProductDto item)
                await Run(() => AddByBarcode(item.Barcode));
        };
        search.TextChanged += (_, _) => FilterCatalog();
        groups.SelectedIndexChanged += (_, _) => FilterCatalog();
        search.KeyDown += async (_, e) =>
        {
            if (e.KeyCode != Keys.Enter) return;
            e.SuppressKeyPress = true;
            if (choices.CurrentRow?.DataBoundItem is not ProductDto product) return;
            await Run(() => AddByBarcode(product.Barcode));
            search.Focus();
            search.SelectAll();
        };
        return panel;
    }

    async Task LoadCatalog()
    {
        if (IsDisposed) return;
        reload.Enabled = false;
        catalogTitle.Text = "Đang tải sản phẩm…";
        try
        {
            var items = await Api.GetFromJsonAsync<List<ProductDto>>("products/pos");
            if (IsDisposed) return;
            catalog = items ?? [];
            var previous = groups.SelectedValue as int? ?? 0;
            var options = catalog.Select(p => new { p.CategoryId, p.CategoryName }).Distinct()
                .OrderBy(c => c.CategoryName).Prepend(new { CategoryId = 0, CategoryName = "Tất cả nhóm hàng" }).ToList();
            groups.DisplayMember = "CategoryName";
            groups.ValueMember = "CategoryId";
            groups.DataSource = options;
            groups.SelectedValue = options.Any(c => c.CategoryId == previous) ? previous : 0;
            FilterCatalog();
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or System.Text.Json.JsonException)
        {
            if (!IsDisposed) catalogTitle.Text = "Không tải được danh sách. Bấm Tải lại.";
        }
        finally { if (!IsDisposed) reload.Enabled = true; }
    }

    void FilterCatalog()
    {
        var key = search.Text.Trim();
        var group = groups.SelectedValue as int? ?? 0;
        var matches = catalog.Where(p => (group == 0 || p.CategoryId == group) &&
            (p.Barcode.Contains(key, StringComparison.OrdinalIgnoreCase) ||
             p.ProductName.Contains(key, StringComparison.CurrentCultureIgnoreCase))).ToList();
        choices.DataSource = matches;
        catalogTitle.Text = matches.Count == 0 ? "Không có sản phẩm phù hợp" : $"Chọn nhanh   ·   F3   ·   {matches.Count} mặt hàng";
    }

    static void AddRow(TableLayoutPanel panel, Control control, int height)
    {
        panel.RowStyles.Add(height == 0 ? new RowStyle(SizeType.Percent, 100) : new RowStyle(SizeType.Absolute, height));
        panel.Controls.Add(control, 0, panel.RowStyles.Count - 1);
    }

    Panel PaymentPanel()
    {
        var container = new Panel { Dock = DockStyle.Fill, AutoScroll = true, Margin = Padding.Empty, BackColor = Color.White };
        var panel = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 1, MinimumSize = new Size(0, 510),
            Padding = new Padding(19, 12, 19, 16) };
        container.Controls.Add(panel);
        AddRow(panel, Row("Khách hàng thành viên"), 32);
        AddRow(panel, Input(phone, "Enter"), 46);
        customer.ForeColor = GardenTheme.Muted;
        AddRow(panel, customer, 35);
        var summary = new Panel { Dock = DockStyle.Fill, Padding = new Padding(14, 10, 10, 6),
            BackColor = GardenTheme.Mint, Margin = new Padding(0, 7, 0, 4) };
        var title = Row("Tổng thanh toán");
        title.Dock = DockStyle.Top;
        title.Height = 22;
        total.Font = new Font("Segoe UI", 21, FontStyle.Bold);
        total.ForeColor = GardenTheme.Green;
        summary.Controls.Add(total);
        summary.Controls.Add(title);
        AddRow(panel, summary, 96);
        AddRow(panel, Row("Tiền khách đưa"), 36);
        AddRow(panel, Input(cash, "VND"), 46);
        var quick = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 3, Margin = new Padding(0, 6, 0, 4) };
        void Preset(string title, decimal? value)
        {
            quick.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f / 3));
            var button = new Button { Dock = DockStyle.Fill, Text = title, Margin = new Padding(1, 0, 1, 0) };
            GardenTheme.StyleButton(button);
            button.Click += (_, _) => cash.Text = (value ?? Amount).ToString("0.##");
            quick.Controls.Add(button);
        }
        Preset("Vừa đủ", null);
        Preset(100000.ToString("N0"), 100000);
        Preset(200000.ToString("N0"), 200000);
        AddRow(panel, quick, 45);
        AddRow(panel, Row("Tiền trả lại"), 28);
        change.Font = new Font("Segoe UI Semibold", 13);
        AddRow(panel, change, 34);
        AddRow(panel, new Panel(), 0);
        checkout.Dock = cancel.Dock = DockStyle.Fill;
        checkout.Margin = cancel.Margin = new Padding(0, 6, 0, 0);
        checkout.Font = new Font("Segoe UI Semibold", 12);
        AddRow(panel, checkout, 54);
        AddRow(panel, cancel, 44);
        return container;
    }

    void DrawEmptyCart(object? sender, PaintEventArgs e)
    {
        if (cart.Count > 0) return;
        if (grid.Height < 210)
        {
            TextRenderer.DrawText(e.Graphics, "Quét mã hoặc chọn sản phẩm bên dưới", Font,
                new Rectangle(0, grid.ColumnHeadersHeight, grid.Width, Math.Max(0, grid.Height - grid.ColumnHeadersHeight)),
                GardenTheme.Muted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
            return;
        }
        int middle = (grid.Height + grid.ColumnHeadersHeight) / 2;
        void Center(string text, Font font, Color color, int y, int height) =>
            TextRenderer.DrawText(e.Graphics, text, font, new Rectangle(0, y, grid.ClientSize.Width, height),
                color, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        Center("\uE7BF", cartIcon, GardenTheme.Green, middle - 65, 56);
        Center("Giỏ hàng đang trống", GardenTheme.Strong, GardenTheme.Ink, middle, 25);
        Center("Quét mã vạch hoặc nhập mã rồi nhấn Enter", Font, GardenTheme.Muted, middle + 26, 25);
    }

    protected override bool ProcessCmdKey(ref Message msg, Keys keyData)
    {
        if (keyData == Keys.F2) { barcode.Focus(); barcode.SelectAll(); return true; }
        if (keyData == Keys.F3) { search.Focus(); search.SelectAll(); return true; }
        if (keyData != Keys.F9) return base.ProcessCmdKey(ref msg, keyData);
        _ = Run(Checkout);
        return true;
    }

    public bool CanLeave() => cart.Count == 0 || MessageBox.Show("Hủy giỏ hàng hiện tại?",
        "Xác nhận", MessageBoxButtons.YesNo) == DialogResult.Yes;

    async Task Scan()
    {
        var code = barcode.Text.Trim();
        if (code.Length == 0) return;
        barcode.Clear();
        await AddByBarcode(code);
    }

    async Task AddByBarcode(string code)
    {
        using var res = await Api.GetAsync($"products/barcode/{Uri.EscapeDataString(code)}");
        if (res.StatusCode == System.Net.HttpStatusCode.NotFound) throw new InvalidOperationException("Không tìm thấy mã vạch.");
        await RequireSuccess(res);
        var p = (await res.Content.ReadFromJsonAsync<ProductDto>())!;
        int index = cart.FindIndex(l => l.ProductId == p.ProductId);
        int quantity = index < 0 ? 1 : cart[index].Quantity + 1;
        if (quantity > p.StockQuantity) throw new InvalidOperationException("Không đủ hàng trong kho.");
        var line = new Line(p.ProductId, $"{p.ProductName} ({p.Unit})", p.Price, quantity);
        if (index < 0) cart.Add(line);
        else cart[index] = line;
        RefreshCart();
        grid.CurrentCell = grid.Rows[index < 0 ? cart.Count - 1 : index].Cells[0];
    }

    async Task FindCustomer()
    {
        var number = phone.Text.Trim();
        if (number.Length == 0) { customer.Text = "Khách vãng lai"; return; }
        var result = await Api.GetFromJsonAsync<List<CustomerDto>>($"customers/search?keyword={Uri.EscapeDataString(number)}");
        var member = result?.FirstOrDefault(c => c.PhoneNumber == number);
        if (member == null || number == "0000000000") throw new InvalidOperationException("Không tìm thấy thành viên.");
        customer.Text = $"{member.CustomerName} • {member.MembershipRank}";
    }

    void RefreshCart()
    {
        grid.DataSource = cart.ToList();
        string[] labels = ["Mã SP", "Tên sản phẩm", "Đơn giá", "SL", "Thành tiền"];
        for (int i = 0; i < labels.Length; i++) grid.Columns[i].HeaderText = labels[i];
        grid.Columns[0].FillWeight = 70;
        grid.Columns[1].FillWeight = 190;
        grid.Columns[3].FillWeight = 46;
        foreach (int i in new[] { 2, 3, 4 })
            grid.Columns[i].DefaultCellStyle.Alignment = grid.Columns[i].HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleRight;
        grid.Columns[2].DefaultCellStyle.Format = grid.Columns[4].DefaultCellStyle.Format = "#,##0.##";
        count.Text = $"Giỏ hàng   ·   {cart.Sum(l => l.Quantity)} sản phẩm";
        remove.Visible = cart.Count > 0;
        grid.Invalidate();
        total.Text = $"{Amount:#,##0.##} đ";
        CalculateChange();
    }

    void CalculateChange()
    {
        if (cart.Count == 0 || string.IsNullOrWhiteSpace(cash.Text))
        {
            change.ForeColor = GardenTheme.Muted;
            change.Text = "—";
            return;
        }
        change.ForeColor = GardenTheme.Red;
        if (!decimal.TryParse(cash.Text, out var paid) || paid < 0) change.Text = "Số tiền không hợp lệ";
        else if (paid < Amount) change.Text = $"Còn thiếu {Amount - paid:#,##0.##} đ";
        else
        {
            change.ForeColor = GardenTheme.Green;
            change.Text = $"{paid - Amount:#,##0.##} đ";
        }
    }

    void ClearCart()
    {
        cart.Clear();
        cash.Clear();
        phone.Clear();
        barcode.Clear();
        search.Clear();
        if (groups.Items.Count > 0) groups.SelectedIndex = 0;
        RefreshCart();
    }

    async Task Checkout()
    {
        if (cart.Count == 0) throw new InvalidOperationException("Giỏ hàng đang trống.");
        if (!decimal.TryParse(cash.Text, out var paid) || paid < Amount)
            throw new InvalidOperationException("Khách chưa đưa đủ tiền.");
        await FindCustomer();
        using var response = await Api.PostAsJsonAsync("orders/checkout", new
        {
            CustomerPhone = phone.Text.Trim(), CashReceived = paid,
            Items = cart.Select(l => new { l.ProductId, l.Quantity, l.UnitPrice })
        });
        await RequireSuccess(response);
        var receipt = (await response.Content.ReadFromJsonAsync<Receipt>())!;
        ClearCart();
        _ = LoadCatalog();
        MessageBox.Show($"Hóa đơn {receipt.OrderCode}\nĐã thanh toán {receipt.TotalAmount:#,##0.##} đ\nTrả lại {paid - receipt.TotalAmount:#,##0.##} đ", "Mộc Garden");
    }
}
