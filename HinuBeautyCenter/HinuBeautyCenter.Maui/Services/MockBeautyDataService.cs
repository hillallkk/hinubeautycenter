using HinuBeautyCenter.Maui.Interfaces;
using HinuBeautyCenter.Maui.Models;

namespace HinuBeautyCenter.Maui.Services;

public class MockBeautyDataService : IBeautyDataService
{
    private readonly ApiClient _apiClient;
    private readonly List<ServiceDto> _services =
    [
        new(1, "Cilt Bakımı", "Bakım", "Derin temizlik, nem dengesi ve parlaklık protokolü.", 950, 60, true),
        new(2, "Lazer Epilasyon", "Epilasyon", "Yeni nesil cihazlarla konforlu seans planı.", 1250, 45, true),
        new(3, "Kaş & Kirpik", "Güzellik", "Kaş tasarımı, lifting ve kirpik bakım uygulaması.", 700, 40, true),
        new(4, "Manikür / Pedikür", "Tırnak", "Steril bakım, kalıcı oje ve yumuşatıcı spa dokunuşu.", 600, 50, true),
        new(5, "Bölgesel İncelme", "Vücut", "Ölçüm destekli sıkılaşma ve incelme seansı.", 1400, 55, true),
        new(6, "Masaj", "Spa", "Aromaterapi eşliğinde rahatlatıcı bakım.", 850, 50, true),
        new(7, "Saç Bakımı", "Saç", "Keratin destekli nem ve onarım bakımı.", 1100, 70, true),
        new(8, "Makyaj", "Güzellik", "Günlük, nişan ve özel gün makyajı.", 1500, 75, true)
    ];

    private readonly List<EmployeeDto> _employees =
    [
        new(1, "Elif Yılmaz", "Cilt bakımı uzmanı", "0532 111 22 33", true),
        new(2, "Derya Aksoy", "Lazer epilasyon uzmanı", "0533 222 33 44", true),
        new(3, "Selin Kaya", "Kaş, kirpik ve makyaj", "0534 333 44 55", true),
        new(4, "Merve Demir", "Masaj ve spa terapisti", "0535 444 55 66", true),
        new(5, "Nisa Arslan", "Tırnak ve el-ayak bakımı", "0536 555 66 77", false)
    ];

    private readonly List<AppointmentCard> _appointments = [];

    public MockBeautyDataService(ApiClient apiClient)
    {
        _apiClient = apiClient;
        _appointments.AddRange([
            new() { Id = 1, CustomerName = "Demo Kullanıcı", ServiceName = "Cilt Bakımı", EmployeeName = "Elif Yılmaz", AppointmentDate = DateOnly.FromDateTime(DateTime.Today), AppointmentTime = new TimeOnly(10, 30), Status = AppointmentStatus.Onaylandi, Note = "Hassas cilt." },
            new() { Id = 2, CustomerName = "Demo Kullanıcı", ServiceName = "Kaş & Kirpik", EmployeeName = "Selin Kaya", AppointmentDate = DateOnly.FromDateTime(DateTime.Today.AddDays(2)), AppointmentTime = new TimeOnly(14, 0), Status = AppointmentStatus.Beklemede, Note = "Doğal görünüm." },
            new() { Id = 3, CustomerName = "Demo Kullanıcı", ServiceName = "Masaj", EmployeeName = "Merve Demir", AppointmentDate = DateOnly.FromDateTime(DateTime.Today.AddDays(-3)), AppointmentTime = new TimeOnly(16, 15), Status = AppointmentStatus.Tamamlandi }
        ]);
    }

    public async Task<UserDto> LoginAsync(string email, string password)
    {
        try
        {
            var response = await _apiClient.LoginAsync(new LoginDto(email, password));
            if (response?.Success == true && response.Data is not null)
            {
                return response.Data;
            }
        }
        catch
        {
        }

        var role = email.Contains("admin", StringComparison.OrdinalIgnoreCase) ? UserRole.Admin : UserRole.Customer;
        return new UserDto(role == UserRole.Admin ? 1 : 2, role == UserRole.Admin ? "Hinu Admin" : "Demo Kullanıcı", email, role);
    }

    public async Task<UserDto> RegisterAsync(string fullName, string email, string password)
    {
        try
        {
            var response = await _apiClient.RegisterAsync(new RegisterDto(fullName, email, password));
            if (response?.Success == true && response.Data is not null)
            {
                return response.Data;
            }
        }
        catch
        {
        }

        return new UserDto(3, fullName, email, UserRole.Customer);
    }

    public async Task<bool> ChangePasswordAsync(int userId, string currentPassword, string newPassword)
    {
        try
        {
            var response = await _apiClient.ChangePasswordAsync(new ChangePasswordDto(userId, currentPassword, newPassword));
            if (response?.Success == true)
            {
                return true;
            }
        }
        catch
        {
        }

        return true;
    }

    public async Task<IReadOnlyList<ServiceDto>> GetServicesAsync()
    {
        try
        {
            var response = await _apiClient.GetServicesAsync();
            if (response?.Success == true && response.Data is { Count: > 0 })
            {
                return response.Data;
            }
        }
        catch
        {
        }

        return _services;
    }

    public async Task<IReadOnlyList<EmployeeDto>> GetEmployeesAsync()
    {
        try
        {
            var response = await _apiClient.GetEmployeesAsync();
            if (response?.Success == true && response.Data is { Count: > 0 })
            {
                return response.Data;
            }
        }
        catch
        {
        }

        return _employees;
    }

    public async Task<IReadOnlyList<AppointmentCard>> GetAppointmentsAsync(int? userId = null)
    {
        try
        {
            var response = await _apiClient.GetAppointmentsAsync(userId);
            if (response?.Success == true && response.Data is { Count: > 0 })
            {
                return response.Data.Select(a => new AppointmentCard
                {
                    Id = a.Id,
                    CustomerName = a.CustomerName,
                    ServiceName = a.ServiceName,
                    EmployeeName = a.EmployeeName,
                    AppointmentDate = a.AppointmentDate,
                    AppointmentTime = a.AppointmentTime,
                    Status = a.Status,
                    Note = a.Note
                }).ToList();
            }
        }
        catch
        {
        }

        return _appointments;
    }

    public async Task<AppointmentCard> CreateAppointmentAsync(int userId, ServiceDto service, EmployeeDto employee, DateOnly date, TimeOnly time, string? note)
    {
        try
        {
            var dto = new AppointmentCreateUpdateDto(userId, service.Id, employee.Id, date, time, AppointmentStatus.Beklemede, note, userId);
            var response = await _apiClient.SaveAppointmentAsync(null, dto);
            if (response?.Success == true && response.Data is not null)
            {
                return new AppointmentCard
                {
                    Id = response.Data.Id,
                    CustomerName = response.Data.CustomerName,
                    ServiceName = response.Data.ServiceName,
                    EmployeeName = response.Data.EmployeeName,
                    AppointmentDate = response.Data.AppointmentDate,
                    AppointmentTime = response.Data.AppointmentTime,
                    Status = response.Data.Status,
                    Note = response.Data.Note
                };
            }
        }
        catch
        {
        }

        var appointment = new AppointmentCard
        {
            Id = _appointments.Count == 0 ? 1 : _appointments.Max(a => a.Id) + 1,
            CustomerName = "Demo Kullanıcı",
            ServiceName = service.Name,
            EmployeeName = employee.FullName,
            AppointmentDate = date,
            AppointmentTime = time,
            Status = AppointmentStatus.Beklemede,
            Note = note
        };
        _appointments.Insert(0, appointment);
        return appointment;
    }

    public async Task<bool> CancelAppointmentAsync(int appointmentId)
    {
        try
        {
            var response = await _apiClient.DeleteAppointmentAsync(appointmentId);
            if (response?.Success == true)
            {
                return true;
            }
        }
        catch
        {
        }

        var existing = _appointments.FirstOrDefault(a => a.Id == appointmentId);
        if (existing is not null)
        {
            existing.Status = AppointmentStatus.IptalEdildi;
        }

        return true;
    }
}
