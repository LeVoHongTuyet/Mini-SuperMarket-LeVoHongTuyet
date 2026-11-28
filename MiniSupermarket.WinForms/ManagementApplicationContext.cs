namespace MiniSupermarket.WinForms;

internal sealed class ManagementApplicationContext : ApplicationContext
{
    private readonly FormCategoryManagement _categories = new();
    private readonly FormCustomerManagement _customers = new();

    public ManagementApplicationContext()
    {
        _categories.NavigateToCustomers += (_, _) => ShowForm(_customers);
        _customers.NavigateToCategories += (_, _) => ShowForm(_categories);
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
        }
        base.Dispose(disposing);
    }
}
