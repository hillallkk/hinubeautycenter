using HinuBeautyCenter.Maui.Services;
using HinuBeautyCenter.Maui.Models;
using HinuBeautyCenter.Maui.ViewModels;
using Microsoft.Extensions.DependencyInjection;

namespace HinuBeautyCenter.Maui.Pages;

public partial class AppointmentDetailPage : ContentPage
{
    public AppointmentDetailPage()
    {
        InitializeComponent();
        BindingContext = AppServices.Services.GetRequiredService<AppointmentDetailViewModel>();
    }

    public AppointmentDetailPage(AppointmentDto appointment) : this()
    {
        AppointmentDetailViewModel.SelectedAppointment = new AppointmentCard
        {
            Id = appointment.Id,
            CustomerName = appointment.CustomerName,
            ServiceName = appointment.ServiceName,
            EmployeeName = appointment.EmployeeName,
            AppointmentDate = appointment.AppointmentDate,
            AppointmentTime = appointment.AppointmentTime,
            Status = appointment.Status,
            Note = appointment.Note
        };
        BindingContext = AppServices.Services.GetRequiredService<AppointmentDetailViewModel>();
    }
}
