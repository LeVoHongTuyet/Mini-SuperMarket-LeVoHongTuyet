using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;

namespace MiniSupermarket.WinForms;

public class FormProductManagement : Form
{
    private readonly HttpClient _client = new() { BaseAddress = new Uri("https://localhost:7123/api/") };
    private readonly DataGridView _grid = new() { Dock = DockStyle.Fill, ReadOnly = true, MultiSelect = false,
        SelectionMode = DataGridViewSelectionMode.FullRowSelect, AutoGenerateColumns = false,
        AllowUserToAddRows = false, AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill };
    private readonly TextBox _barcode = new() { Width = 220, MaxLength = 50 };
    private readonly TextBox _name = new() { Width = 220, MaxLength = 150 };
    private readonly NumericUpDown _price = new() { Width = 180, DecimalPlaces = 2, Maximum = 9999999999999999.99m, ThousandsSeparator = true };
    private readonly NumericUpDown _stock = new() { Width = 180, DecimalPlaces = 3, Maximum = 999999999999999.999m, ThousandsSeparator = true };
    private readonly ComboBox _unit = new() { Width = 150, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _category = new() { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly ComboBox _filter = new() { Width = 220, DropDownStyle = ComboBoxStyle.DropDownList };
    private readonly TextBox _keyword = new() { Width = 240, PlaceholderText = "Tên sản phẩm hoặc mã vạch" };
    private readonly Label _idLabel = new() { AutoSize = true, Text = "Sản phẩm mới", Padding = new Padding(8) };
    private readonly List<Button> _actionButtons = [];
    private readonly Button _delete;
    private int? _selectedId;

    internal event EventHandler? NavigateToCategories;
    internal event EventHandler? NavigateToCustomers;

    public FormProductManagement()
    {
        Text = $"Mộc Garden - Quản lý sản phẩm - {SessionManager.CurrentRole}";
        ClientSize = new Size(1150, 700);
        MinimumSize = new Size(1000, 650);
        StartPosition = FormStartPosition.CenterScreen;
        AutoScaleMode = AutoScaleMode.Font;
        _unit.Items.AddRange(["kg", "g", "bó", "hộp", "túi", "quả"]);
        _unit.SelectedIndex = 0;

        var layout = new TableLayoutPanel { Dock = DockStyle.Fill, RowCount = 5, ColumnCount = 1, Padding = new Padding(12) };
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 45));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 145));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48));
        layout.RowStyles.Add(new RowStyle(SizeType.Percent, 100));
        Controls.Add(layout);

        var nav = Flow();
        nav.Controls.Add(Button("Quản lý danh mục", (_, _) => NavigateToCategories?.Invoke(this, EventArgs.Empty)));
        nav.Controls.Add(Button("Quản lý khách hàng", (_, _) => NavigateToCustomers?.Invoke(this, EventArgs.Empty)));
        nav.Controls.Add(_idLabel);
        layout.Controls.Add(nav, 0, 0);

        var editor = new TableLayoutPanel { Dock = DockStyle.Fill, ColumnCount = 4, RowCount = 3 };
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 100));
        editor.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50));
        AddField(editor, "Mã vạch", _barcode, 0, 0);
        AddField(editor, "Tên sản phẩm", _name, 0, 1);
        AddField(editor, "Nhóm hàng", _category, 0, 2);
        AddField(editor, "Giá / đơn vị", _price, 2, 0);
        AddField(editor, "Tồn kho", _stock, 2, 1);
        AddField(editor, "Đơn vị tính", _unit, 2, 2);
        layout.Controls.Add(editor, 0, 1);

        var actions = Flow();
        actions.Controls.Add(ActionButton("Thêm mới", async () => await SaveAsync(false)));
        actions.Controls.Add(ActionButton("Cập nhật", async () => await SaveAsync(true)));
        _delete = ActionButton("Xóa", DeleteAsync);
        actions.Controls.Add(_delete);
        actions.Controls.Add(Button("Nhập mới", (_, _) => ClearEditor()));
        actions.Controls.Add(ActionButton("Tải lại", async () => { await LoadCategoriesAsync(); await LoadProductsAsync(); }));
        layout.Controls.Add(actions, 0, 2);

        var search = Flow();
        search.Controls.Add(_keyword);
        search.Controls.Add(_filter);
        search.Controls.Add(ActionButton("Tìm / Lọc", LoadProductsAsync));
        search.Controls.Add(ActionButton("Tất cả", async () => { _keyword.Clear(); _filter.SelectedIndex = 0; await LoadProductsAsync(); }));
        layout.Controls.Add(search, 0, 3);
        layout.Controls.Add(_grid, 0, 4);

        AddColumn(nameof(ProductDto.ProductId), "ID", 35);
        AddColumn(nameof(ProductDto.Barcode), "Mã vạch", 90);
        AddColumn(nameof(ProductDto.ProductName), "Sản phẩm", 140);
        AddColumn(nameof(ProductDto.CategoryName), "Nhóm hàng", 110);
        AddColumn(nameof(ProductDto.Price), "Giá / đơn vị", 90, "N2");
        AddColumn(nameof(ProductDto.StockQuantity), "Tồn kho", 75, "N3");
        AddColumn(nameof(ProductDto.Unit), "Đơn vị", 55);
        _grid.CellClick += (_, e) => { if (e.RowIndex >= 0 && _grid.Rows[e.RowIndex].DataBoundItem is ProductDto p) SelectProduct(p); };
        Load += async (_, _) => await RunAsync(async () => { await LoadCategoriesAsync(); await LoadProductsAsync(); });
        Activated += async (_, _) => { if (IsHandleCreated && Visible) await RefreshCategoriesAsync(); };
        _delete.Enabled = SessionManager.CurrentRole == "Admin";
    }

    private static FlowLayoutPanel Flow() => new() { Dock = DockStyle.Fill, WrapContents = false };
    private static Button Button(string text, EventHandler handler)
    {
        var button = new Button { Text = text, AutoSize = true, Height = 32, MinimumSize = new Size(105, 32) };
        button.Click += handler;
        return button;
    }
    private Button ActionButton(string text, Func<Task> action)
    {
        var button = Button(text, async (_, _) => await RunAsync(action));
        _actionButtons.Add(button);
        return button;
    }
    private static void AddField(TableLayoutPanel panel, string text, Control input, int col, int row)
    {
        panel.Controls.Add(new Label { Text = text, AutoSize = true, Padding = new Padding(0, 6, 0, 0) }, col, row);
        panel.Controls.Add(input, col + 1, row);
    }
    private void AddColumn(string property, string title, int weight, string? format = null)
    {
        var col = new DataGridViewTextBoxColumn { DataPropertyName = property, HeaderText = title, FillWeight = weight };
        if (format != null) col.DefaultCellStyle.Format = format;
        _grid.Columns.Add(col);
    }

    private bool _busy;
    private async Task RunAsync(Func<Task> action)
    {
        if (_busy) return;
        _busy = true;
        foreach (var button in _actionButtons) button.Enabled = false;
        try
        {
            _client.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", SessionManager.JwtToken);
            await action();
        }
        catch (Exception ex) { MessageBox.Show(ex.Message, "Mộc Garden", MessageBoxButtons.OK, MessageBoxIcon.Warning); }
        finally
        {
            _busy = false;
            foreach (var button in _actionButtons) button.Enabled = true;
            _delete.Enabled = SessionManager.CurrentRole == "Admin";
        }
    }

    private async Task RefreshCategoriesAsync()
    {
        if (!_busy) await RunAsync(LoadCategoriesAsync);
    }
    private async Task LoadCategoriesAsync()
    {
        var selected = _category.SelectedValue;
        var filtered = _filter.SelectedValue;
        using var response = await _client.GetAsync("categories");
        await EnsureSuccessAsync(response);
        var categories = await response.Content.ReadFromJsonAsync<List<CategoryDto>>() ?? [];
        _category.DisplayMember = nameof(CategoryDto.CategoryName);
        _category.ValueMember = nameof(CategoryDto.CategoryId);
        _category.DataSource = categories;
        _filter.DisplayMember = nameof(CategoryDto.CategoryName);
        _filter.ValueMember = nameof(CategoryDto.CategoryId);
        _filter.DataSource = new List<CategoryDto> { new() { CategoryId = 0, CategoryName = "Tất cả nhóm hàng" } }.Concat(categories).ToList();
        if (selected is int id && categories.Any(c => c.CategoryId == id)) _category.SelectedValue = id;
        if (filtered is int fid && categories.Any(c => c.CategoryId == fid)) _filter.SelectedValue = fid;
    }
    private async Task LoadProductsAsync()
    {
        var filterId = _filter.SelectedValue is int id ? id : 0;
        var url = $"products?keyword={Uri.EscapeDataString(_keyword.Text.Trim())}";
        if (filterId > 0) url += $"&categoryId={filterId}";
        using var response = await _client.GetAsync(url);
        await EnsureSuccessAsync(response);
        _grid.DataSource = await response.Content.ReadFromJsonAsync<List<ProductDto>>();
        _grid.ClearSelection();
        ClearEditor();
    }
    private void SelectProduct(ProductDto product)
    {
        _selectedId = product.ProductId;
        _idLabel.Text = $"Sản phẩm ID: {product.ProductId}";
        _barcode.Text = product.Barcode;
        _name.Text = product.ProductName;
        _price.Value = product.Price;
        _stock.Value = product.StockQuantity;
        _unit.SelectedItem = product.Unit;
        _category.SelectedValue = product.CategoryId;
    }
    private void ClearEditor()
    {
        _selectedId = null;
        _idLabel.Text = "Sản phẩm mới";
        _barcode.Clear(); _name.Clear(); _price.Value = 0; _stock.Value = 0;
        _unit.SelectedIndex = 0;
        _grid.ClearSelection();
    }
    private async Task SaveAsync(bool update)
    {
        if (update && !_selectedId.HasValue) throw new InvalidOperationException("Vui lòng chọn sản phẩm cần sửa!");
        if (string.IsNullOrWhiteSpace(_barcode.Text) || string.IsNullOrWhiteSpace(_name.Text))
            throw new InvalidOperationException("Vui lòng nhập mã vạch và tên sản phẩm!");
        if (_category.SelectedValue is not int categoryId) throw new InvalidOperationException("Vui lòng chọn nhóm hàng!");
        var data = new { Barcode = _barcode.Text.Trim(), ProductName = _name.Text.Trim(), Price = _price.Value,
            StockQuantity = _stock.Value, Unit = _unit.Text, CategoryId = categoryId };
        using var response = update
            ? await _client.PutAsJsonAsync($"products/{_selectedId}", data)
            : await _client.PostAsJsonAsync("products", data);
        await EnsureSuccessAsync(response);
        await LoadProductsAsync();
        MessageBox.Show(update ? "Cập nhật sản phẩm thành công!" : "Thêm sản phẩm thành công!", "Mộc Garden");
    }
    private async Task DeleteAsync()
    {
        if (SessionManager.CurrentRole != "Admin") throw new InvalidOperationException("Chỉ Admin được xóa sản phẩm!");
        if (!_selectedId.HasValue) throw new InvalidOperationException("Vui lòng chọn sản phẩm cần xóa!");
        if (MessageBox.Show($"Xóa sản phẩm {_name.Text}?", "Xác nhận", MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        using var response = await _client.DeleteAsync($"products/{_selectedId}");
        await EnsureSuccessAsync(response);
        await LoadProductsAsync();
        MessageBox.Show("Xóa sản phẩm thành công!", "Mộc Garden");
    }
    private static async Task EnsureSuccessAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode) return;
        if (response.StatusCode == HttpStatusCode.Unauthorized) throw new InvalidOperationException("Phiên đăng nhập hết hạn. Vui lòng mở lại ứng dụng và đăng nhập!");
        if (response.StatusCode == HttpStatusCode.Forbidden) throw new InvalidOperationException("Bạn không có quyền thực hiện thao tác này!");
        var body = await response.Content.ReadAsStringAsync();
        try
        {
            using var json = JsonDocument.Parse(body);
            if (json.RootElement.TryGetProperty("message", out var message)) throw new InvalidOperationException(message.GetString());
            if (json.RootElement.TryGetProperty("errors", out var errors))
                throw new InvalidOperationException(string.Join(Environment.NewLine, errors.EnumerateObject().SelectMany(p => p.Value.EnumerateArray().Select(v => v.GetString()))));
        }
        catch (JsonException) { }
        throw new InvalidOperationException($"Thao tác thất bại (HTTP {(int)response.StatusCode}).");
    }
    protected override void Dispose(bool disposing)
    {
        if (disposing) _client.Dispose();
        base.Dispose(disposing);
    }
}

public class ProductDto
{
    public int ProductId { get; set; }
    public string Barcode { get; set; } = string.Empty;
    public string ProductName { get; set; } = string.Empty;
    public decimal Price { get; set; }
    public decimal StockQuantity { get; set; }
    public string Unit { get; set; } = "kg";
    public int CategoryId { get; set; }
    public string CategoryName { get; set; } = string.Empty;
}
