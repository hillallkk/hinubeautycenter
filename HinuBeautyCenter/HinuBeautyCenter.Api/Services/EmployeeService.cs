using HinuBeautyCenter.Api.Data;
using HinuBeautyCenter.Api.Dtos;
using HinuBeautyCenter.Api.Models;
using Microsoft.EntityFrameworkCore;
using System.Text.RegularExpressions;

namespace HinuBeautyCenter.Api.Services;

public partial class EmployeeService(AppDbContext db) : IEmployeeService
{
    public async Task<ApiResponse<List<EmployeeDto>>> GetAllAsync() =>
        ApiResponse<List<EmployeeDto>>.Ok(await db.Employees.OrderBy(x => x.FullName).Select(x => ToDto(x)).ToListAsync());

    public async Task<ApiResponse<EmployeeDto>> CreateAsync(EmployeeCreateUpdateDto dto)
    {
        var error = Validate(dto);
        if (error is not null) return ApiResponse<EmployeeDto>.Fail(error);
        var entity = new Employee { FullName = dto.FullName.Trim(), Specialty = dto.Specialty.Trim(), Phone = dto.Phone.Trim(), IsActive = dto.IsActive, CreatedByUserId = dto.UserId };
        db.Employees.Add(entity);
        await db.SaveChangesAsync();
        return ApiResponse<EmployeeDto>.Ok(ToDto(entity), "Personel eklendi.");
    }

    public async Task<ApiResponse<EmployeeDto>> UpdateAsync(int id, EmployeeCreateUpdateDto dto)
    {
        var entity = await db.Employees.FindAsync(id);
        if (entity is null) return ApiResponse<EmployeeDto>.Fail("Personel bulunamadi.");
        var error = Validate(dto);
        if (error is not null) return ApiResponse<EmployeeDto>.Fail(error);
        entity.FullName = dto.FullName.Trim(); entity.Specialty = dto.Specialty.Trim(); entity.Phone = dto.Phone.Trim(); entity.IsActive = dto.IsActive;
        entity.UpdatedByUserId = dto.UserId; entity.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return ApiResponse<EmployeeDto>.Ok(ToDto(entity), "Personel guncellendi.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var entity = await db.Employees.FindAsync(id);
        if (entity is null) return ApiResponse<bool>.Fail("Personel bulunamadi.");
        db.Employees.Remove(entity);
        await db.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "Personel silindi.");
    }

    private static EmployeeDto ToDto(Employee x) => new(x.Id, x.FullName, x.Specialty, x.Phone, x.IsActive);
    private static string? Validate(EmployeeCreateUpdateDto dto) =>
        string.IsNullOrWhiteSpace(dto.FullName) || dto.FullName.Length > 100 ? "Personel adi 1-100 karakter olmalidir." :
        string.IsNullOrWhiteSpace(dto.Specialty) || dto.Specialty.Length > 100 ? "Uzmanlik 1-100 karakter olmalidir." :
        !PhoneRegex().IsMatch(dto.Phone) ? "Telefon 05XXXXXXXXX formatinda olmalidir." : null;

    [GeneratedRegex(@"^05\d{9}$")]
    private static partial Regex PhoneRegex();
}
