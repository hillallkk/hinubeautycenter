using HinuBeautyCenter.Api.Data;
using HinuBeautyCenter.Api.Dtos;
using HinuBeautyCenter.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HinuBeautyCenter.Api.Services;

public class AppointmentService(AppDbContext db) : IAppointmentService
{
    public async Task<ApiResponse<List<AppointmentDto>>> GetAllAsync(int? userId)
    {
        var query = IncludeAll();
        if (userId.HasValue) query = query.Where(x => x.UserId == userId.Value);
        return ApiResponse<List<AppointmentDto>>.Ok(await query.OrderByDescending(x => x.AppointmentDate).ThenBy(x => x.AppointmentTime).Select(x => ToDto(x)).ToListAsync());
    }

    public async Task<ApiResponse<List<AppointmentDto>>> FilterAsync(DateOnly? date, int? employeeId, int? serviceId, AppointmentStatus? status)
    {
        var query = IncludeAll();
        if (date.HasValue) query = query.Where(x => x.AppointmentDate == date.Value);
        if (employeeId.HasValue) query = query.Where(x => x.EmployeeId == employeeId.Value);
        if (serviceId.HasValue) query = query.Where(x => x.ServiceId == serviceId.Value);
        if (status.HasValue) query = query.Where(x => x.Status == status.Value);
        return ApiResponse<List<AppointmentDto>>.Ok(await query.OrderBy(x => x.AppointmentDate).ThenBy(x => x.AppointmentTime).Select(x => ToDto(x)).ToListAsync());
    }

    public async Task<ApiResponse<AppointmentDto>> CreateAsync(AppointmentCreateUpdateDto dto)
    {
        var error = await ValidateAsync(dto);
        if (error is not null) return ApiResponse<AppointmentDto>.Fail(error);
        var entity = new Appointment { UserId = dto.UserId, ServiceId = dto.ServiceId, EmployeeId = dto.EmployeeId, AppointmentDate = dto.AppointmentDate, AppointmentTime = dto.AppointmentTime, Status = dto.Status, Note = dto.Note, CreatedByUserId = dto.ChangedByUserId };
        db.Appointments.Add(entity);
        await db.SaveChangesAsync();
        entity = await IncludeAll().FirstAsync(x => x.Id == entity.Id);
        return ApiResponse<AppointmentDto>.Ok(ToDto(entity), "Randevu olusturuldu.");
    }

    public async Task<ApiResponse<AppointmentDto>> UpdateAsync(int id, AppointmentCreateUpdateDto dto)
    {
        var entity = await db.Appointments.FindAsync(id);
        if (entity is null) return ApiResponse<AppointmentDto>.Fail("Randevu bulunamadi.");
        var error = await ValidateAsync(dto);
        if (error is not null) return ApiResponse<AppointmentDto>.Fail(error);
        entity.UserId = dto.UserId; entity.ServiceId = dto.ServiceId; entity.EmployeeId = dto.EmployeeId;
        entity.AppointmentDate = dto.AppointmentDate; entity.AppointmentTime = dto.AppointmentTime; entity.Status = dto.Status; entity.Note = dto.Note;
        entity.UpdatedByUserId = dto.ChangedByUserId; entity.UpdatedAt = DateTime.UtcNow;
        await db.SaveChangesAsync();
        entity = await IncludeAll().FirstAsync(x => x.Id == id);
        return ApiResponse<AppointmentDto>.Ok(ToDto(entity), "Randevu guncellendi.");
    }

    public async Task<ApiResponse<bool>> DeleteAsync(int id)
    {
        var entity = await db.Appointments.FindAsync(id);
        if (entity is null) return ApiResponse<bool>.Fail("Randevu bulunamadi.");
        db.Appointments.Remove(entity);
        await db.SaveChangesAsync();
        return ApiResponse<bool>.Ok(true, "Randevu silindi.");
    }

    private IQueryable<Appointment> IncludeAll() => db.Appointments.Include(x => x.User).Include(x => x.Service).Include(x => x.Employee);

    private async Task<string?> ValidateAsync(AppointmentCreateUpdateDto dto)
    {
        if (dto.AppointmentDate < DateOnly.FromDateTime(DateTime.Today)) return "Gecmis tarihe randevu olusturulamaz.";
        if (dto.Note?.Length > 500) return "Not en fazla 500 karakter olmalidir.";
        if (!await db.Users.AnyAsync(x => x.Id == dto.UserId)) return "Kullanici bulunamadi.";
        if (!await db.Services.AnyAsync(x => x.Id == dto.ServiceId && x.IsActive)) return "Aktif hizmet bulunamadi.";
        if (!await db.Employees.AnyAsync(x => x.Id == dto.EmployeeId && x.IsActive)) return "Aktif personel bulunamadi.";
        return null;
    }

    private static AppointmentDto ToDto(Appointment x) => new(x.Id, x.UserId, x.User.FullName, x.ServiceId, x.Service.Name, x.EmployeeId, x.Employee.FullName, x.AppointmentDate, x.AppointmentTime, x.Status, x.Note);
}
