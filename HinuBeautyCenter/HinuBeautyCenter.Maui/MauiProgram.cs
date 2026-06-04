using HinuBeautyCenter.Maui.Services;
using HinuBeautyCenter.Maui.Interfaces;
using HinuBeautyCenter.Maui.ViewModels;
using Microsoft.Extensions.Logging;

namespace HinuBeautyCenter.Maui;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
                fonts.AddFont("OpenSans-Semibold.ttf", "OpenSansSemibold");
            });

        builder.Services.AddSingleton<ApiClient>();
        builder.Services.AddSingleton<SessionService>();
        builder.Services.AddSingleton<IBeautyDataService, MockBeautyDataService>();
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<RegisterViewModel>();
        builder.Services.AddTransient<HomeViewModel>();
        builder.Services.AddTransient<ServicesViewModel>();
        builder.Services.AddTransient<AppointmentCreateViewModel>();
        builder.Services.AddTransient<MyAppointmentsViewModel>();
        builder.Services.AddTransient<AppointmentDetailViewModel>();
        builder.Services.AddTransient<ProfileViewModel>();
        builder.Services.AddTransient<ChangePasswordViewModel>();
        builder.Services.AddTransient<AdminDashboardViewModel>();
        builder.Services.AddTransient<EmployeesViewModel>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        var app = builder.Build();
        AppServices.Services = app.Services;
        return app;
    }
}
