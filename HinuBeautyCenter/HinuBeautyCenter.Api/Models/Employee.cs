using System.ComponentModel.DataAnnotations;

namespace HinuBeautyCenter.Api.Models;

public class Employee
{
    public int Id { get; set; }
    [MaxLength(100)] public string FullName { get; set; } = string.Empty;
    [MaxLength(100)] public string Specialty { get; set; } = string.Empty;
    [MaxLength(20)] public string Phone { get; set; } = string.Empty;
    public bool IsActive { get; set; } = true;
    public int? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? UpdatedByUserId { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
