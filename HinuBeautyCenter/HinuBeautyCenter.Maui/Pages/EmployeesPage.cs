using HinuBeautyCenter.Maui.Services;
using HinuBeautyCenter.Maui.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace HinuBeautyCenter.Maui.Pages;

public partial class EmployeesPage : ContentPage
{
    public EmployeesPage()
    {
        InitializeComponent();
        BindingContext = AppServices.Services.GetRequiredService<EmployeesViewModel>();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is EmployeesViewModel vm)
        {
            vm.LoadCommand.Execute(null);
        }
    }
}
