using HinuBeautyCenter.Api.Dtos;

namespace HinuBeautyCenter.Api.Services;

public interface IEmployeeService
{
    Task<ApiResponse<List<EmployeeDto>>> GetAllAsync();
    Task<ApiResponse<EmployeeDto>> CreateAsync(EmployeeCreateUpdateDto dto);
    Task<ApiResponse<EmployeeDto>> UpdateAsync(int id, EmployeeCreateUpdateDto dto);
    Task<ApiResponse<bool>> DeleteAsync(int id);
}
