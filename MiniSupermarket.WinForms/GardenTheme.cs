using System.Drawing.Drawing2D;

namespace MiniSupermarket.WinForms;

internal static class GardenTheme
{
    public static readonly Color Canvas = Color.FromArgb(243, 247, 246);
    public static readonly Color Ink = Color.FromArgb(25, 48, 45);
    public static readonly Color Muted = Color.FromArgb(83, 106, 103);
    public static readonly Color Line = Color.FromArgb(216, 228, 224);
    public static readonly Color Green = Color.FromArgb(0, 119, 87);
    public static readonly Color Mint = Color.FromArgb(226, 246, 237);
    public static readonly Color Red = Color.FromArgb(175, 46, 52);
    public static readonly Color Nav = Color.FromArgb(15, 49, 45);
    public static readonly Font Strong = new("Segoe UI Semibold", 10);
    public static readonly Font Symbols = new("Segoe MDL2 Assets", 14);

    public static void StyleGrid(DataGridView grid)
    {
        grid.EnableHeadersVisualStyles = false;
        grid.BackgroundColor = Color.White;
        grid.BorderStyle = BorderStyle.None;
        grid.RowHeadersVisible = false;
        grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
        grid.GridColor = Line;
        grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
        grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        grid.ColumnHeadersHeight = 42;
        var head = grid.ColumnHeadersDefaultCellStyle;
        head.BackColor = head.SelectionBackColor = Color.FromArgb(232, 241, 238);
        head.ForeColor = head.SelectionForeColor = Ink;
        head.Font = Strong;
        head.Padding = new Padding(5, 0, 5, 0);
        grid.RowTemplate.Height = 40;
        var cell = grid.DefaultCellStyle;
        cell.ForeColor = Ink;
        cell.SelectionForeColor = Color.FromArgb(4, 80, 59);
        cell.SelectionBackColor = Color.FromArgb(207, 239, 225);
        cell.Padding = new Padding(5, 0, 5, 0);
        grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 251, 250);
        grid.ColumnAdded += (_, e) =>
        {
            var col = e.Column;
            (col.HeaderText, col.FillWeight) = col.DataPropertyName switch
            {
                "CategoryId" => ("Mã nhóm", 55f),
                "CategoryName" => ("Tên nhóm hàng", 135f),
                "Description" => ("Mô tả", 210f),
                "CustomerId" => ("Mã KH", 60f),
                "CustomerName" => ("Tên khách hàng", 155f),
                "PhoneNumber" => ("Số điện thoại", 110f),
                "Address" => ("Địa chỉ", 260f),
                "RewardPoints" => ("Điểm", 65f),
                "MembershipRank" => ("Hạng thẻ", 90f),
                _ => (col.HeaderText, col.FillWeight)
            };
        };
    }

    public static void StyleButton(Button button, bool primary = false, bool danger = false)
    {
        button.FlatStyle = FlatStyle.Flat;
        button.FlatAppearance.BorderSize = 0;
        button.BackColor = danger ? Color.FromArgb(255, 239, 239) : primary ? Green : Mint;
        button.ForeColor = danger ? Red : primary ? Color.White : Green;
        button.Font = Strong;
        button.Cursor = Cursors.Hand;
    }

    public static void Apply(Form page)
    {
        page.BackColor = Canvas;
        page.ForeColor = Ink;
        void Visit(Control parent)
        {
            foreach (Control control in parent.Controls)
            {
                if (control is DataGridView grid) StyleGrid(grid);
                else if (control is Button button && page is not Workspace)
                    StyleButton(button, button.Text.StartsWith("Thêm") || button.Text.StartsWith("Tìm"),
                        button.Text.StartsWith("Xóa"));
                else if (control is Panel panel) Visit(panel);
            }
        }
        Visit(page);
    }

    public static void DrawLeaf(Graphics g, Rectangle bounds)
    {
        var state = g.Save();
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.TranslateTransform(bounds.X, bounds.Y);
        g.ScaleTransform(bounds.Width / 40f, bounds.Height / 40f);
        using var leaf = new GraphicsPath();
        leaf.AddBezier(8, 32, 1, 8, 21, 9, 36, 3);
        leaf.AddBezier(36, 3, 37, 19, 30, 38, 8, 32);
        using var lime = new SolidBrush(Color.FromArgb(155, 231, 165));
        g.FillPath(lime, leaf);
        using var vein = new Pen(Nav, 2.5f);
        g.DrawBezier(vein, 6, 36, 10, 27, 18, 19, 28, 12);
        g.Restore(state);
    }
}
