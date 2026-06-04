using HinuBeautyCenter.Maui.Models;

namespace HinuBeautyCenter.Maui.Interfaces;

public interface IBeautyDataService
{
    Task<UserDto> LoginAsync(string email, string password);
    Task<UserDto> RegisterAsync(string fullName, string email, string password);
    Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword);
    Task<IReadOnlyList<ServiceDto>> GetServicesAsync();
    Task<IReadOnlyList<EmployeeDto>> GetEmployeesAsync();
    Task<IReadOnlyList<AppointmentCard>> GetAppointmentsAsync(int? userId = null);
    Task<AppointmentCard> CreateAppointmentAsync(int userId, ServiceDto service, EmployeeDto employee, DateOnly date, TimeOnly time, string? note);
    Task<bool> CancelAppointmentAsync(int appointmentId);
}
