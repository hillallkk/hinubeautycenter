using HinuBeautyCenter.Api.Data;
using HinuBeautyCenter.Api.Dtos;
using HinuBeautyCenter.Api.Models;
using HinuBeautyCenter.Api.Services;
using Microsoft.EntityFrameworkCore;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContext<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
builder.Services.AddScoped<IAuthService, AuthService>();
builder.Services.AddScoped<IServiceService, ServiceService>();
builder.Services.AddScoped<IEmployeeService, EmployeeService>();
builder.Services.AddScoped<IAppointmentService, AppointmentService>();
builder.Services.AddCors(options => options.AddDefaultPolicy(policy => policy.AllowAnyOrigin().AllowAnyHeader().AllowAnyMethod()));

var app = builder.Build();
app.UseCors();

app.MapGet("/", () => "Hinu Guzellik Merkezi Randevu Sistemi API");

app.MapPost("/api/auth/register", async (RegisterDto dto, IAuthService service) => Results.Ok(await service.RegisterAsync(dto)));
app.MapPost("/api/auth/login", async (LoginDto dto, IAuthService service) => Results.Ok(await service.LoginAsync(dto)));
app.MapPost("/api/auth/change-password", async (ChangePasswordDto dto, IAuthService service) => Results.Ok(await service.ChangePasswordAsync(dto)));

app.MapGet("/api/services", async (IServiceService service) => Results.Ok(await service.GetAllAsync()));
app.MapGet("/api/services/search", async (string? category, string? term, IServiceService service) => Results.Ok(await service.SearchAsync(category, term)));
app.MapPost("/api/services", async (ServiceCreateUpdateDto dto, IServiceService service) => Results.Ok(await service.CreateAsync(dto)));
app.MapPut("/api/services/{id:int}", async (int id, ServiceCreateUpdateDto dto, IServiceService service) => Results.Ok(await service.UpdateAsync(id, dto)));
app.MapDelete("/api/services/{id:int}", async (int id, IServiceService service) => Results.Ok(await service.DeleteAsync(id)));

app.MapGet("/api/employees", async (IEmployeeService service) => Results.Ok(await service.GetAllAsync()));
app.MapPost("/api/employees", async (EmployeeCreateUpdateDto dto, IEmployeeService service) => Results.Ok(await service.CreateAsync(dto)));
app.MapPut("/api/employees/{id:int}", async (int id, EmployeeCreateUpdateDto dto, IEmployeeService service) => Results.Ok(await service.UpdateAsync(id, dto)));
app.MapDelete("/api/employees/{id:int}", async (int id, IEmployeeService service) => Results.Ok(await service.DeleteAsync(id)));

app.MapGet("/api/appointments", async (int? userId, IAppointmentService service) => Results.Ok(await service.GetAllAsync(userId)));
app.MapGet("/api/appointments/filter", async (DateOnly? date, int? employeeId, int? serviceId, AppointmentStatus? status, IAppointmentService service) => Results.Ok(await service.FilterAsync(date, employeeId, serviceId, status)));
app.MapPost("/api/appointments", async (AppointmentCreateUpdateDto dto, IAppointmentService service) => Results.Ok(await service.CreateAsync(dto)));
app.MapPut("/api/appointments/{id:int}", async (int id, AppointmentCreateUpdateDto dto, IAppointmentService service) => Results.Ok(await service.UpdateAsync(id, dto)));
app.MapDelete("/api/appointments/{id:int}", async (int id, IAppointmentService service) => Results.Ok(await service.DeleteAsync(id)));

app.Run();
