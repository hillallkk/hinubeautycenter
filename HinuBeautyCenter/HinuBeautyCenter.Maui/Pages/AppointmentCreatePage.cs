using HinuBeautyCenter.Maui.Services;
using HinuBeautyCenter.Maui.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace HinuBeautyCenter.Maui.Pages;

public partial class AppointmentCreatePage : ContentPage
{
    public AppointmentCreatePage()
    {
        InitializeComponent();
        BindingContext = AppServices.Services.GetRequiredService<AppointmentCreateViewModel>();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is AppointmentCreateViewModel vm && vm.Services.Count == 0)
        {
            vm.LoadCommand.Execute(null);
        }
    }
}
