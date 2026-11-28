namespace MiniSupermarket.WinForms;

public partial class FormCategoryManagement
{
    internal event EventHandler? NavigateToCustomers;

    private void btnCustomers_Click(object? sender, EventArgs e)
    {
        NavigateToCustomers?.Invoke(this, EventArgs.Empty);
    }
}

public partial class FormCustomerManagement
{
    internal event EventHandler? NavigateToCategories;

    private void btnCategories_Click(object? sender, EventArgs e)
    {
        NavigateToCategories?.Invoke(this, EventArgs.Empty);
    }
}
