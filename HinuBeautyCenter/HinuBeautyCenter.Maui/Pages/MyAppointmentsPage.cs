using HinuBeautyCenter.Maui.Services;
using HinuBeautyCenter.Maui.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace HinuBeautyCenter.Maui.Pages;

public partial class MyAppointmentsPage : ContentPage
{
    public MyAppointmentsPage()
    {
        InitializeComponent();
        BindingContext = AppServices.Services.GetRequiredService<MyAppointmentsViewModel>();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (BindingContext is MyAppointmentsViewModel vm)
        {
            vm.LoadCommand.Execute(null);
        }
    }
}
