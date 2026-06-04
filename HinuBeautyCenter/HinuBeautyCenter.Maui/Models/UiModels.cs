namespace HinuBeautyCenter.Maui.Models;

public class PromotionCard
{
    public string Title { get; set; } = string.Empty;
    public string Description { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public string AccentColor { get; set; } = "#B45A74";
}

public class DashboardMetric
{
    public string Title { get; set; } = string.Empty;
    public string Value { get; set; } = string.Empty;
    public string Icon { get; set; } = string.Empty;
    public string AccentColor { get; set; } = "#B45A74";
}

public class CategoryFilter
{
    public string Name { get; set; } = string.Empty;
}

public class AppointmentCard
{
    public int Id { get; set; }
    public string ServiceName { get; set; } = string.Empty;
    public string EmployeeName { get; set; } = string.Empty;
    public string CustomerName { get; set; } = string.Empty;
    public DateOnly AppointmentDate { get; set; }
    public TimeOnly AppointmentTime { get; set; }
    public AppointmentStatus Status { get; set; }
    public string? Note { get; set; }
    public string DateText => AppointmentDate.ToString("dd.MM.yyyy");
    public string TimeText => AppointmentTime.ToString("HH:mm");
    public string StatusText => Status switch
    {
        AppointmentStatus.Beklemede => "Beklemede",
        AppointmentStatus.Onaylandi => "Onaylandı",
        AppointmentStatus.IptalEdildi => "İptal Edildi",
        AppointmentStatus.Tamamlandi => "Tamamlandı",
        _ => "Beklemede"
    };
    public string StatusColor => Status switch
    {
        AppointmentStatus.Beklemede => "#C89B3C",
        AppointmentStatus.Onaylandi => "#2F9E6D",
        AppointmentStatus.IptalEdildi => "#C65353",
        AppointmentStatus.Tamamlandi => "#6F65C8",
        _ => "#806870"
    };
}
