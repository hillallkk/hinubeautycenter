using System.Text.Json.Serialization;

namespace HinuBeautyCenter.Maui.Models;

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum UserRole { Admin = 1, Customer = 2 }

[JsonConverter(typeof(JsonStringEnumConverter))]
public enum AppointmentStatus { Beklemede = 1, Onaylandi = 2, IptalEdildi = 3, Tamamlandi = 4 }

public class ApiResponse<T>
{
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;
    public T? Data { get; set; }
}

public record UserDto(int Id, string FullName, string Email, UserRole Role);
public record RegisterDto(string FullName, string Email, string Password);
public record LoginDto(string Email, string Password);
public record ChangePasswordDto(int UserId, string CurrentPassword, string NewPassword);
public record ServiceDto(int Id, string Name, string Category, string Description, decimal Price, int DurationMinute, bool IsActive);
public record ServiceCreateUpdateDto(string Name, string Category, string Description, decimal Price, int DurationMinute, bool IsActive, int UserId);
public record EmployeeDto(int Id, string FullName, string Specialty, string Phone, bool IsActive);
public record EmployeeCreateUpdateDto(string FullName, string Specialty, string Phone, bool IsActive, int UserId);
public record AppointmentDto(int Id, int UserId, string CustomerName, int ServiceId, string ServiceName, int EmployeeId, string EmployeeName, DateOnly AppointmentDate, TimeOnly AppointmentTime, AppointmentStatus Status, string? Note);
public record AppointmentCreateUpdateDto(int UserId, int ServiceId, int EmployeeId, DateOnly AppointmentDate, TimeOnly AppointmentTime, AppointmentStatus Status, string? Note, int ChangedByUserId);
