using HinuBeautyCenter.Api.Models;

namespace HinuBeautyCenter.Api.Dtos;

public record RegisterDto(string FullName, string Email, string Password);
public record LoginDto(string Email, string Password);
public record ChangePasswordDto(int UserId, string CurrentPassword, string NewPassword);
public record UserDto(int Id, string FullName, string Email, UserRole Role);
