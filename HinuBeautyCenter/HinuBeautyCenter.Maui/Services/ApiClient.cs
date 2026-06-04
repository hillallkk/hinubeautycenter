using System.Net.Http.Json;
using System.Text.Json;
using HinuBeautyCenter.Maui.Models;

namespace HinuBeautyCenter.Maui.Services;

public class ApiClient
{
    private const string LocalApiUrl = "http://localhost:5298";
    private const string AndroidApiUrl = "http://10.0.2.2:5298";

    private readonly HttpClient _http = new()
    {
        BaseAddress = new Uri(DeviceInfo.Platform == DevicePlatform.Android ? AndroidApiUrl : LocalApiUrl),
        Timeout = TimeSpan.FromSeconds(15)
    };
    private readonly JsonSerializerOptions _jsonOptions = new(JsonSerializerDefaults.Web) { Converters = { new System.Text.Json.Serialization.JsonStringEnumConverter() } };

    public Task<ApiResponse<UserDto>?> RegisterAsync(RegisterDto dto) => PostAsync<UserDto>("/api/auth/register", dto);
    public Task<ApiResponse<UserDto>?> LoginAsync(LoginDto dto) => PostAsync<UserDto>("/api/auth/login", dto);
    public Task<ApiResponse<bool>?> ChangePasswordAsync(ChangePasswordDto dto) => PostAsync<bool>("/api/auth/change-password", dto);
    public Task<ApiResponse<List<ServiceDto>>?> GetServicesAsync() => GetAsync<List<ServiceDto>>("/api/services");
    public Task<ApiResponse<List<ServiceDto>>?> SearchServicesAsync(string term) => GetAsync<List<ServiceDto>>($"/api/services/search?term={Uri.EscapeDataString(term)}");
    public Task<ApiResponse<ServiceDto>?> SaveServiceAsync(int? id, ServiceCreateUpdateDto dto) => id.HasValue ? PutAsync<ServiceDto>($"/api/services/{id.Value}", dto) : PostAsync<ServiceDto>("/api/services", dto);
    public Task<ApiResponse<bool>?> DeleteServiceAsync(int id) => DeleteAsync($"/api/services/{id}");
    public Task<ApiResponse<List<EmployeeDto>>?> GetEmployeesAsync() => GetAsync<List<EmployeeDto>>("/api/employees");
    public Task<ApiResponse<EmployeeDto>?> SaveEmployeeAsync(int? id, EmployeeCreateUpdateDto dto) => id.HasValue ? PutAsync<EmployeeDto>($"/api/employees/{id.Value}", dto) : PostAsync<EmployeeDto>("/api/employees", dto);
    public Task<ApiResponse<bool>?> DeleteEmployeeAsync(int id) => DeleteAsync($"/api/employees/{id}");
    public Task<ApiResponse<List<AppointmentDto>>?> GetAppointmentsAsync(int? userId = null) => GetAsync<List<AppointmentDto>>(userId.HasValue ? $"/api/appointments?userId={userId}" : "/api/appointments");
    public Task<ApiResponse<List<AppointmentDto>>?> FilterAppointmentsAsync(DateOnly? date, int? employeeId, int? serviceId, AppointmentStatus? status)
    {
        var qs = new List<string>();
        if (date.HasValue) qs.Add($"date={date.Value:yyyy-MM-dd}");
        if (employeeId.HasValue) qs.Add($"employeeId={employeeId}");
        if (serviceId.HasValue) qs.Add($"serviceId={serviceId}");
        if (status.HasValue) qs.Add($"status={status}");
        return GetAsync<List<AppointmentDto>>("/api/appointments/filter" + (qs.Count > 0 ? "?" + string.Join("&", qs) : ""));
    }
    public Task<ApiResponse<AppointmentDto>?> SaveAppointmentAsync(int? id, AppointmentCreateUpdateDto dto) => id.HasValue ? PutAsync<AppointmentDto>($"/api/appointments/{id.Value}", dto) : PostAsync<AppointmentDto>("/api/appointments", dto);
    public Task<ApiResponse<bool>?> DeleteAppointmentAsync(int id) => DeleteAsync($"/api/appointments/{id}");

    private async Task<ApiResponse<T>?> GetAsync<T>(string url)
    {
        try
        {
            return await _http.GetFromJsonAsync<ApiResponse<T>>(url, _jsonOptions);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException)
        {
            throw new InvalidOperationException($"API bağlantısı kurulamadı. Lütfen HinuBeautyCenter.Api projesini çalıştırın. Adres: {_http.BaseAddress}", ex);
        }
    }

    private async Task<ApiResponse<T>?> PostAsync<T>(string url, object dto)
    {
        try
        {
            var response = await _http.PostAsJsonAsync(url, dto, _jsonOptions);
            return await response.Content.ReadFromJsonAsync<ApiResponse<T>>(_jsonOptions);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException)
        {
            throw new InvalidOperationException($"API bağlantısı kurulamadı. Lütfen HinuBeautyCenter.Api projesini çalıştırın. Adres: {_http.BaseAddress}", ex);
        }
    }

    private async Task<ApiResponse<T>?> PutAsync<T>(string url, object dto)
    {
        try
        {
            var response = await _http.PutAsJsonAsync(url, dto, _jsonOptions);
            return await response.Content.ReadFromJsonAsync<ApiResponse<T>>(_jsonOptions);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException)
        {
            throw new InvalidOperationException($"API bağlantısı kurulamadı. Lütfen HinuBeautyCenter.Api projesini çalıştırın. Adres: {_http.BaseAddress}", ex);
        }
    }

    private async Task<ApiResponse<bool>?> DeleteAsync(string url)
    {
        try
        {
            var response = await _http.DeleteAsync(url);
            return await response.Content.ReadFromJsonAsync<ApiResponse<bool>>(_jsonOptions);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or InvalidOperationException)
        {
            throw new InvalidOperationException($"API bağlantısı kurulamadı. Lütfen HinuBeautyCenter.Api projesini çalıştırın. Adres: {_http.BaseAddress}", ex);
        }
    }
}
