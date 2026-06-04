using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace HinuBeautyCenter.Api.Models;

public class Service
{
    public int Id { get; set; }
    [MaxLength(100)] public string Name { get; set; } = string.Empty;
    [MaxLength(80)] public string Category { get; set; } = string.Empty;
    [MaxLength(500)] public string Description { get; set; } = string.Empty;
    [Column(TypeName = "decimal(10,2)")] public decimal Price { get; set; }
    public int DurationMinute { get; set; }
    public bool IsActive { get; set; } = true;
    public int? CreatedByUserId { get; set; }
    public DateTime CreatedAt { get; set; } = DateTime.UtcNow;
    public int? UpdatedByUserId { get; set; }
    public DateTime? UpdatedAt { get; set; }
    public ICollection<Appointment> Appointments { get; set; } = new List<Appointment>();
}
