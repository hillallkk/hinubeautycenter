using HinuBeautyCenter.Api.Dtos;

namespace HinuBeautyCenter.Api.Services;

public interface IAuthService
{
    Task<ApiResponse<UserDto>> RegisterAsync(RegisterDto dto);
    Task<ApiResponse<UserDto>> LoginAsync(LoginDto dto);
    Task<ApiResponse<bool>> ChangePasswordAsync(ChangePasswordDto dto);
}
