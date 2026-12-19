using System.Net.Http.Json;
using System.Text.Json.Serialization;

namespace MiniSupermarket.WinForms;

internal sealed class AddressPicker : TableLayoutPanel
{
    // Tách khỏi HttpClient nội bộ để không gửi JWT đến dịch vụ bên ngoài.
    static readonly HttpClient Api = new()
    {
        BaseAddress = new Uri("https://provinces.open-api.vn/api/v2/"),
        Timeout = TimeSpan.FromSeconds(15)
    };

    record Province(int Code, string Name);
    record Ward(string Name, [property: JsonPropertyName("province_code")] int ProvinceCode);
    record Places(Province[] Provinces, ILookup<int, string> Wards);
    static Task<Places>? cached;
    Places? places;
    readonly TextBox detail;
    readonly ComboBox province = Choice("Tỉnh / Thành phố");
    readonly ComboBox ward = Choice("Phường / Xã");
    readonly Button retry = new() { Text = "Tải lại địa chỉ", Dock = DockStyle.Fill, Visible = false };
    string original = "";

    static ComboBox Choice(string label) => new()
    {
        AccessibleName = label, Dock = DockStyle.Fill, DropDownStyle = ComboBoxStyle.DropDownList,
        AutoCompleteSource = AutoCompleteSource.ListItems, AutoCompleteMode = AutoCompleteMode.SuggestAppend,
        DropDownWidth = 360, Enabled = false, Margin = new Padding(0, 0, 8, 0)
    };

    public AddressPicker(TextBox street)
    {
        detail = street;
        Bounds = street.Bounds;
        Height = Math.Max(street.Height, province.PreferredHeight) + 3;
        Anchor = street.Anchor;
        TabIndex = street.TabIndex;
        ColumnCount = 3;
        RowCount = 1;
        foreach (var width in new[] { 32, 30, 38 })
            ColumnStyles.Add(new ColumnStyle(SizeType.Percent, width));
        street.Dock = DockStyle.Fill;
        street.Margin = Padding.Empty;
        street.PlaceholderText = "Số nhà, tên đường, thôn/ấp";
        street.AccessibleName = "Địa chỉ chi tiết";
        street.MaxLength = 200;
        Controls.Add(province, 0, 0);
        Controls.Add(ward, 1, 0);
        Controls.Add(street, 2, 0);
        GardenTheme.StyleButton(retry);
        retry.Margin = new Padding(0, 0, 8, 0);
        retry.Click += async (_, _) => await LoadPlacesAsync();
        province.SelectedIndexChanged += (_, _) => FillWards();
    }

    static async Task<Places> FetchAsync()
    {
        var provinces = Api.GetFromJsonAsync<Province[]>("p/");
        var wards = Api.GetFromJsonAsync<Ward[]>("w/");
        await Task.WhenAll(provinces, wards);
        if (await provinces is not { Length: > 0 } list || await wards is not { Length: > 0 } areas)
            throw new InvalidDataException();
        return new Places(list.OrderBy(p => p.Name).ToArray(),
            areas.OrderBy(w => w.Name).ToLookup(w => w.ProvinceCode, w => w.Name));
    }

    public async Task LoadPlacesAsync()
    {
        if (cached == null || cached.IsFaulted || cached.IsCanceled) cached = FetchAsync();
        if (retry.Parent == this)
        {
            Controls.Remove(retry);
            Controls.Add(province, 0, 0);
        }
        province.Items.Clear();
        province.Items.Add("Đang tải tỉnh/thành…");
        province.SelectedIndex = 0;
        try
        {
            var data = await cached;
            if (IsDisposed) return;
            places = data;
            province.Items.Clear();
            province.Items.Add("Chọn tỉnh/thành");
            province.Items.AddRange(data.Provinces.Select(p => p.Name).ToArray());
            province.Enabled = true;
            if (detail.Text == original) SetAddress(original);
            else province.SelectedIndex = 0;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or
                                   System.Text.Json.JsonException or InvalidDataException)
        {
            if (IsDisposed) return;
            Controls.Remove(province);
            Controls.Add(retry, 0, 0);
            retry.Visible = true;
        }
    }

    void FillWards()
    {
        ward.BeginUpdate();
        ward.Items.Clear();
        ward.Items.Add("Chọn phường/xã");
        ward.Enabled = places != null && province.SelectedIndex > 0;
        if (places != null && province.SelectedIndex > 0)
            ward.Items.AddRange(places.Wards[places.Provinces[province.SelectedIndex - 1].Code].ToArray());
        ward.SelectedIndex = 0;
        ward.EndUpdate();
    }

    public void SetAddress(string value)
    {
        original = value.Trim();
        detail.Text = original;
        if (places == null) return;
        province.SelectedIndex = 0;
        // Chỉ tách khi cả hai cấp khớp. Giữ nguyên địa chỉ cũ nếu chưa xác định được.
        var parts = original.Split(',', StringSplitOptions.TrimEntries);
        if (parts.Length < 2) return;
        int index = Array.FindIndex(places.Provinces, p => p.Name == parts[^1]);
        if (index < 0 || !places.Wards[places.Provinces[index].Code].Contains(parts[^2])) return;
        province.SelectedIndex = index + 1;
        ward.SelectedItem = parts[^2];
        detail.Text = string.Join(", ", parts[..^2]);
    }

    public bool TryGetAddress(out string address)
    {
        address = detail.Text.Trim();
        if (province.SelectedIndex <= 0 && (address.Length == 0 || address == original)) return true;
        if (province.SelectedIndex <= 0 || ward.SelectedIndex <= 0)
        {
            MessageBox.Show(places == null ? "Chưa tải được địa chỉ. Vui lòng thử tải lại." :
                "Vui lòng chọn cả tỉnh/thành phố và phường/xã.", "Địa chỉ");
            return false;
        }
        address = string.Join(", ", new[] { address, ward.Text, province.Text }.Where(s => s.Length > 0));
        if (address.Length <= 200) return true;
        MessageBox.Show("Địa chỉ đầy đủ không được vượt quá 200 ký tự.", "Địa chỉ");
        return false;
    }
}
