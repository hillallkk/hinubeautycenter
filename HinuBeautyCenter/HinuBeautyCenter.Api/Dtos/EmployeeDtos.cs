namespace HinuBeautyCenter.Api.Dtos;

public record EmployeeDto(int Id, string FullName, string Specialty, string Phone, bool IsActive);
public record EmployeeCreateUpdateDto(string FullName, string Specialty, string Phone, bool IsActive, int UserId);
