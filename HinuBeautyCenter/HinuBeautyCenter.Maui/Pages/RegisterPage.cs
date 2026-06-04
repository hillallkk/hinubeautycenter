using HinuBeautyCenter.Maui.Services;
using HinuBeautyCenter.Maui.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace HinuBeautyCenter.Maui.Pages;

public partial class RegisterPage : ContentPage
{
    public RegisterPage()
    {
        InitializeComponent();
        BindingContext = AppServices.Services.GetRequiredService<RegisterViewModel>();
    }
}
