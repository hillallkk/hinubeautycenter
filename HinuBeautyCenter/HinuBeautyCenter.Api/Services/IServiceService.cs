using HinuBeautyCenter.Api.Dtos;

namespace HinuBeautyCenter.Api.Services;

public interface IServiceService
{
    Task<ApiResponse<List<ServiceDto>>> GetAllAsync();
    Task<ApiResponse<List<ServiceDto>>> SearchAsync(string? category, string? term);
    Task<ApiResponse<ServiceDto>> CreateAsync(ServiceCreateUpdateDto dto);
    Task<ApiResponse<ServiceDto>> UpdateAsync(int id, ServiceCreateUpdateDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
