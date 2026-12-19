namespace MiniSupermarket.WinForms;

internal sealed class ManagementApplicationContext : ApplicationContext
{
    private readonly FormCategoryManagement _categories = new();
    private readonly FormCustomerManagement _customers = new();
    private readonly FormProductManagement _products = new();

    public ManagementApplicationContext()
    {
        _categories.NavigateToCustomers += (_, _) => ShowForm(_customers);
        _customers.NavigateToCategories += (_, _) => ShowForm(_categories);
        _categories.NavigateToProducts += (_, _) => ShowForm(_products);
        _customers.NavigateToProducts += (_, _) => ShowForm(_products);
        _products.NavigateToCategories += (_, _) => ShowForm(_categories);
        _products.NavigateToCustomers += (_, _) => ShowForm(_customers);
        MainForm = _customers;
        _customers.Show();
    }

    private void ShowForm(Form nextForm)
    {
        var previousForm = MainForm;
        MainForm = nextForm;
        previousForm?.Hide();
        nextForm.Show();
        nextForm.Activate();
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _categories.Dispose();
            _customers.Dispose();
            _products.Dispose();
        }
        base.Dispose(disposing);
    }
}
