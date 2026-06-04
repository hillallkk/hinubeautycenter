using HinuBeautyCenter.Api.Models;
using Microsoft.EntityFrameworkCore;

namespace HinuBeautyCenter.Api.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<Service> Services => Set<Service>();
    public DbSet<Employee> Employees => Set<Employee>();
    public DbSet<Appointment> Appointments => Set<Appointment>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        modelBuilder.Entity<User>().HasIndex(x => x.Email).IsUnique();
        modelBuilder.Entity<User>().Property(x => x.Role).HasConversion<string>().HasMaxLength(20);
        modelBuilder.Entity<Appointment>().Property(x => x.Status).HasConversion<string>().HasMaxLength(30);

        modelBuilder.Entity<Appointment>().HasOne(x => x.User).WithMany(x => x.Appointments).HasForeignKey(x => x.UserId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Appointment>().HasOne(x => x.Service).WithMany(x => x.Appointments).HasForeignKey(x => x.ServiceId).OnDelete(DeleteBehavior.Restrict);
        modelBuilder.Entity<Appointment>().HasOne(x => x.Employee).WithMany(x => x.Appointments).HasForeignKey(x => x.EmployeeId).OnDelete(DeleteBehavior.Restrict);

        var seedDate = new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);
        modelBuilder.Entity<User>().HasData(new User { Id = 1, FullName = "Hinu Admin", Email = "admin@hinu.com", PasswordHash = "$2a$11$NuGuSQ3xEyy5uB0mHuzZK.70/tlcrgpa8JED8ckcEqYP0tHz/CpxS", Role = UserRole.Admin, CreatedAt = seedDate });
        modelBuilder.Entity<Service>().HasData(
            new Service { Id = 1, Name = "Cilt Bakimi", Category = "Cilt", Description = "Derin temizlik ve nem bakimi.", Price = 1200, DurationMinute = 60, IsActive = true, CreatedByUserId = 1, CreatedAt = seedDate },
            new Service { Id = 2, Name = "Lazer Epilasyon", Category = "Epilasyon", Description = "Bolgesel lazer epilasyon.", Price = 1800, DurationMinute = 45, IsActive = true, CreatedByUserId = 1, CreatedAt = seedDate },
            new Service { Id = 3, Name = "Manikur", Category = "Tirnak", Description = "Klasik manikur uygulamasi.", Price = 650, DurationMinute = 40, IsActive = true, CreatedByUserId = 1, CreatedAt = seedDate });
        modelBuilder.Entity<Employee>().HasData(
            new Employee { Id = 1, FullName = "Elif Yilmaz", Specialty = "Cilt Uzmani", Phone = "05551234567", IsActive = true, CreatedByUserId = 1, CreatedAt = seedDate },
            new Employee { Id = 2, FullName = "Zeynep Kaya", Specialty = "Lazer Uzmani", Phone = "05557654321", IsActive = true, CreatedByUserId = 1, CreatedAt = seedDate });
    }
}
