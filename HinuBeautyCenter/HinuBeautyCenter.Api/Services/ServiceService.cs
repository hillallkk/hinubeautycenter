using HinuBeautyCenter.Api.Data;
using HinuBeautyCenter.Api.Dtos;
using HinuBeautyCenter.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HinuBeautyCenter.Api.Services;

public class ServiceService(AppDbContext db) : IServiceService
{
    public async Task<ApiResponse<List<ServiceDto>>> GetAllAsync() =>
        ApiResponse<List<ServiceDto>>.Ok(await db.Services.OrderBy(x => x.Category).ThenBy(x => x.Name).Select(x => ToDto(x)).ToListAsync());

    public async Task<ApiResponse<List<ServiceDto>>> SearchAsync(string? category, string? term)
    {
        var query = db.Services.AsQueryable();
        if (!string.IsNullOrWhiteSpace(category)) query = query.Where(x => x.Category == category);
        if (!string.IsNullOrWhiteSpace(term)) query = query.Where(x => x.Name.Contains(term) || x.Description.Contains(term));
        return ApiResponse<List<ServiceDto>>.Ok(await query.OrderBy(x => x.Name).Select(x => ToDto(x)).ToListAsync());
    }

    public async Task<ApiResponse<ServiceDto>> CreateAsync(ServiceCreateUpdateDto dto)
    {
        var error = Validate(dto);
        if (error is not null) return ApiResponse<ServiceDto>.Fail(error);
        var entity = new Service { Name = dto.Name.Trim(), Category = dto.Category.Trim(), Description = dto.Description.Trim(), Price = dto.Price, DurationMinute = dto.DurationMinute, IsActive = dto.IsActive, CreatedByUserId = dto.UserId };
        db.Services.Add(entity);
        await db.SaveChangesAsync();
        return ApiResponse<ServiceDto>.Ok(ToDto(entity), "Hizmet eklendi.");
    }

    public async Task<ApiResponse<ServiceDto>> UpdateAsync(int id, ServiceCreateUpdateDto dto)
    {
        var entity = await db.Services.FindAsync(id);
        if (entity is null) return ApiResponse<ServiceDto>.Fail("Hizmet bulunamadi.");
        var error = Validate(dto);
        if (error is not null) return ApiResponse<ServiceDto>.Fail(error);
        entity.Name = dto.Name.Trim(); entity.Category = dto.Category.Trim(); entity.Description = dto.Description.Trim();
        entity.Price = dto.Price; entity.DurationMinute = dto.DurationMinute; entity.IsActive = dto.IsActive;
        entity.UpdatedByUserId = dto.UserId; entity.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        return ApiResponse<ServiceDto>.Ok(ToDto(entity), "Hizmet guncellendi.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var entity = await db.Services.FindAsync(id);
        if (entity is null) return ApiResponse<bool>.Fail("Hizmet bulunamadi.");
        db.Services.Remove(entity);
        await db.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "Hizmet silindi.");
    }

    private static ServiceDto ToDto(Service x) => new(x.Id, x.Name, x.Category, x.Description, x.Price, x.DurationMinute, x.IsActive);
    private static string? Validate(ServiceCreateUpdateDto dto) =>
        string.IsNullOrWhiteSpace(dto.Name) || dto.Name.Length > 100 ? "Hizmet adi 1-100 karakter olmalidir." :
        string.IsNullOrWhiteSpace(dto.Category) || dto.Category.Length > 80 ? "Kategori 1-80 karakter olmalidir." :
        dto.Description.Length > 500 ? "Aciklama en fazla 500 karakter olmalidir." :
        dto.Price <= 0 ? "Fiyat pozitif olmalidir." :
        dto.DurationMinute is < 15 or > 480 ? "Sure 15-480 dakika arasinda olmalidir." : null;
}
