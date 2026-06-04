using HinuBeautyCenter.Maui.Services;
using HinuBeautyCenter.Maui.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace HinuBeautyCenter.Maui.Pages;

public partial class ChangePasswordPage : ContentPage
{
    public ChangePasswordPage()
    {
        InitializeComponent();
        BindingContext = AppServices.Services.GetRequiredService<ChangePasswordViewModel>();
    }
}
