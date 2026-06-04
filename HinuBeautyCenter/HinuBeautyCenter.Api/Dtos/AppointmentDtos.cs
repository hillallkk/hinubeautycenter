using HinuBeautyCenter.Api.Models;

namespace HinuBeautyCenter.Api.Dtos;

public record AppointmentDto(int Id, int UserId, string CustomerName, int ServiceId, string ServiceName, int EmployeeId, string EmployeeName, DateOnly AppointmentDate, TimeOnly AppointmentTime, AppointmentStatus Status, string? Note);
public record AppointmentCreateUpdateDto(int UserId, int ServiceId, int EmployeeId, DateOnly AppointmentDate, TimeOnly AppointmentTime, AppointmentStatus Status, string? Note, int ChangedByUserId);
