namespace MiniSupermarket.WinForms;

public partial class FormCategoryManagement
{
    internal event EventHandler? NavigateToCustomers;
    internal event EventHandler? NavigateToProducts;

    private void AddProductNavigation()
    {
        btnCustomers.Width = 115;
        var button = new Button { Text = "Sản phẩm →", Size = new Size(115, btnCustomers.Height),
            Location = new Point(btnCustomers.Right, btnCustomers.Top), Anchor = btnCustomers.Anchor };
        button.Click += (_, _) => NavigateToProducts?.Invoke(this, EventArgs.Empty);
        Controls.Add(button);
        button.BringToFront();
    }

    private void btnCustomers_Click(object? sender, EventArgs e)
    {
        NavigateToCustomers?.Invoke(this, EventArgs.Empty);
    }
}

public partial class FormCustomerManagement
{
    internal event EventHandler? NavigateToCategories;
    internal event EventHandler? NavigateToProducts;

    private void AddProductNavigation()
    {
        btnCategories.Width = 93;
        btnCategories.Text = "Nhóm hàng";
        var button = new Button { Text = "Sản phẩm", Size = new Size(93, btnCategories.Height),
            Location = new Point(btnCategories.Right, btnCategories.Top), Anchor = btnCategories.Anchor };
        button.Click += (_, _) => NavigateToProducts?.Invoke(this, EventArgs.Empty);
        Controls.Add(button);
        button.BringToFront();
    }

    private void btnCategories_Click(object? sender, EventArgs e)
    {
        NavigateToCategories?.Invoke(this, EventArgs.Empty);
    }
}
