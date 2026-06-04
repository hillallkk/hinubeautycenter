using HinuBeautyCenter.Api.Dtos;
using HinuBeautyCenter.Api.Models;

namespace HinuBeautyCenter.Api.Services;

public interface IAppointmentService
{
    Task<ApiResponse<List<AppointmentDto>>> GetAllAsync(int? userId);
    Task<ApiResponse<List<AppointmentDto>>> FilterAsync(DateOnly? date, int? employeeId, int? serviceId, AppointmentStatus? status);
    Task<ApiResponse<AppointmentDto>> CreateAsync(AppointmentCreateUpdateDto dto);
    Task<ApiResponse<AppointmentDto>> UpdateAsync(int id, AppointmentCreateUpdateDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
