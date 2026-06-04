namespace HinuBeautyCenter.Api.Dtos;

public record ServiceDto(int Id, string Name, string Category, string Description, decimal Price, int DurationMinute, bool IsActive);
public record ServiceCreateUpdateDto(string Name, string Category, string Description, decimal Price, int DurationMinute, bool IsActive, int UserId);
