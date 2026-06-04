using Microsoft.Extensions.DependencyInjection;

namespace HinuBeautyCenter.Maui.Services;

public static class AppServices
{
    public static IServiceProvider Services { get; set; } = null!;
    public static T Get<T>() where T : notnull => Services.GetRequiredService<T>();
}
