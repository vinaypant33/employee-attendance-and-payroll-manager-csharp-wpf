using Payroll.Core.Data;
using Payroll.Wpf.Mvvm;
using Payroll.Wpf.Services;

namespace Payroll.Wpf.ViewModels;

public sealed class MainViewModel : ObservableObject
{
    public MainViewModel(JsonFileStore store, IDialogService dialogs)
    {
        DataFile = store.Path;
        Employees = new EmployeesViewModel(store, dialogs);
    }

    public string DataFile { get; }
    public EmployeesViewModel Employees { get; }
}
