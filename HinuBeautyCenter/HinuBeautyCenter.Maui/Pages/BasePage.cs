using HinuBeautyCenter.Maui.Services;

namespace HinuBeautyCenter.Maui.Pages;

public abstract class BasePage : ContentPage
{
    protected readonly ApiClient Api = AppServices.Get<ApiClient>();
    protected readonly SessionService Session = AppServices.Get<SessionService>();

    protected BasePage(string title)
    {
        Title = title;
        Padding = new Thickness(18);
        BackgroundColor = Color.FromArgb("#FFF8F5");
    }

    protected static Label Header(string text) => new() { Text = text, FontSize = 26, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#563C3C") };
    protected Task ShowMessage(string message) => DisplayAlert("Hinu", message, "Tamam");
}
