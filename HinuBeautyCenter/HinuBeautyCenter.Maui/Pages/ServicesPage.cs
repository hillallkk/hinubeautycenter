using HinuBeautyCenter.Maui.Services;
using HinuBeautyCenter.Maui.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace HinuBeautyCenter.Maui.Pages;

public partial class ServicesPage : ContentPage
{
    public ServicesPage()
    {
        InitializeComponent();
        BindingContext = AppServices.Services.GetRequiredService<ServicesViewModel>();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is ServicesViewModel vm && vm.Services.Count == 0)
        {
            vm.LoadCommand.Execute(null);
        }
    }
}
