namespace HinuBeautyCenter.Maui;

public partial class AppShell : Shell
{
    public AppShell()
    {
        InitializeComponent();
        Routing.RegisterRoute(nameof(Pages.RegisterPage), typeof(Pages.RegisterPage));
        Routing.RegisterRoute(nameof(Pages.ChangePasswordPage), typeof(Pages.ChangePasswordPage));
        Routing.RegisterRoute(nameof(Pages.AppointmentCreatePage), typeof(Pages.AppointmentCreatePage));
        Routing.RegisterRoute(nameof(Pages.MyAppointmentsPage), typeof(Pages.MyAppointmentsPage));
        Routing.RegisterRoute(nameof(Pages.ProfilePage), typeof(Pages.ProfilePage));
        Routing.RegisterRoute(nameof(Pages.AddEditServicePage), typeof(Pages.AddEditServicePage));
        Routing.RegisterRoute(nameof(Pages.EmployeesPage), typeof(Pages.EmployeesPage));
        Routing.RegisterRoute(nameof(Pages.AddEditEmployeePage), typeof(Pages.AddEditEmployeePage));
        Routing.RegisterRoute(nameof(Pages.AppointmentsPage), typeof(Pages.AppointmentsPage));
        Routing.RegisterRoute(nameof(Pages.AppointmentDetailPage), typeof(Pages.AppointmentDetailPage));
        Routing.RegisterRoute(nameof(Pages.AdminDashboardPage), typeof(Pages.AdminDashboardPage));
    }
}
