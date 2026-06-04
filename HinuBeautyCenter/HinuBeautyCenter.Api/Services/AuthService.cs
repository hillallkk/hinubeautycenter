using HinuBeautyCenter.Api.Data;
using HinuBeautyCenter.Api.Dtos;
using HinuBeautyCenter.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HinuBeautyCenter.Api.Services;

public class AuthService(AppDbContext db) : IAuthService
{
    public async Task<ApiResponse<UserDto>> RegisterAsync(RegisterDto dto)
    {
        if (string.IsNullOrWhiteSpace(dto.FullName) || dto.FullName.Length > 100) return ApiResponse<UserDto>.Fail("Ad soyad 1-100 karakter olmalidir.");
        if (string.IsNullOrWhiteSpace(dto.Email) || !dto.Email.Contains('@') || dto.Email.Length > 150) return ApiResponse<UserDto>.Fail("Gecerli e-posta giriniz.");
        if (string.IsNullOrWhiteSpace(dto.Password) || dto.Password.Length < 6 || dto.Password.Length > 50) return ApiResponse<UserDto>.Fail("Sifre 6-50 karakter olmalidir.");
        if (await db.Users.AnyAsync(x => x.Email == dto.Email)) return ApiResponse<UserDto>.Fail("Bu e-posta zaten kayitli.");

        var user = new User { FullName = dto.FullName.Trim(), Email = dto.Email.Trim().ToLowerInvariant(), PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.Password), Role = UserRole.Customer };
        db.Users.Add(user);
        await db.SaveChangesAsync();
        return ApiResponse<UserDto>.Ok(new UserDto(user.Id, user.FullName, user.Email, user.Role), "Kayit basarili.");
    }

    public async Task<ApiResponse<UserDto>> LoginAsync(LoginDto dto)
    {
        var user = await db.Users.FirstOrDefaultAsync(x => x.Email == dto.Email.Trim().ToLowerInvariant());
        if (user is null || !BCrypt.Net.BCrypt.Verify(dto.Password, user.PasswordHash)) return ApiResponse<UserDto>.Fail("E-posta veya sifre hatali.");
        return ApiResponse<UserDto>.Ok(new UserDto(user.Id, user.FullName, user.Email, user.Role), "Giris basarili.");
    }

    public async Task<ApiResponse<bool>> ChangePasswordAsync(ChangePasswordDto dto)
    {
        var user = await db.Users.FindAsync(dto.UserId);
        if (user is null) return ApiResponse<bool>.Fail("Kullanici bulunamadi.");
        if (!BCrypt.Net.BCrypt.Verify(dto.CurrentPassword, user.PasswordHash)) return ApiResponse<bool>.Fail("Mevcut sifre hatali.");
        if (dto.NewPassword.Length < 6 || dto.NewPassword.Length > 50) return ApiResponse<bool>.Fail("Yeni sifre 6-50 karakter olmalidir.");
        user.PasswordHash = BCrypt.Net.BCrypt.HashPassword(dto.NewPassword);
        user.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "Sifre guncellendi.");
    }
}
