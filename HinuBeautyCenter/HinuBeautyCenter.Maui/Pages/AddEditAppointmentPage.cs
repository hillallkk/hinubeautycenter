using HinuBeautyCenter.Maui.Models;
using Microsoft.Maui.Controls.Shapes;

namespace HinuBeautyCenter.Maui.Pages;

[QueryProperty(nameof(RouteId), "id")]
public class AddEditAppointmentPage : BasePage
{
    private readonly BeautyServiceCard[] _services =
    [
        new("💇‍♀️", "Saç Kesimi ve Bakımı", "Kesim ve bakım", "45 dk", "₺900"),
        new("✨", "Cilt Bakımı", "Derin temizlik ve nem desteği", "60 dk", "₺1200"),
        new("💅", "Manikür & Pedikür", "El ve ayak bakımı", "50 dk", "₺750"),
        new("💄", "Profesyonel Makyaj", "Özel gün makyajı", "50 dk", "₺1500")
    ];

    private readonly string[] _employees = ["Elif Yılmaz", "Zeynep Kaya", "Derya Demir", "Merve Aydın"];

    public string? RouteId { get; set; }

    public AddEditAppointmentPage() : base("Randevu Al")
    {
        Padding = 0;
        Background = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(0, 1),
            GradientStops =
            {
                new GradientStop(Color.FromArgb("#FFF8F5"), 0.0f),
                new GradientStop(Color.FromArgb("#F5DDE3"), 1.0f)
            }
        };

        var servicePicker = FormPicker("Hizmet seçimi");
        servicePicker.ItemsSource = _services.Select(x => $"{x.Icon} {x.Name}").ToList();

        var employeePicker = FormPicker("Çalışan seçimi");
        employeePicker.ItemsSource = _employees;

        var date = new DatePicker
        {
            MinimumDate = DateTime.Today,
            TextColor = Color.FromArgb("#5A3B3F"),
            BackgroundColor = Color.FromArgb("#FFF3EE")
        };
        var time = new TimePicker
        {
            Time = new TimeSpan(10, 0, 0),
            TextColor = Color.FromArgb("#5A3B3F"),
            BackgroundColor = Color.FromArgb("#FFF3EE")
        };
        var note = new Editor
        {
            Placeholder = "Not alanı",
            MaxLength = 500,
            HeightRequest = 110,
            BackgroundColor = Color.FromArgb("#FFF3EE"),
            TextColor = Color.FromArgb("#5A3B3F")
        };
        var confirm = new CheckBox { Color = Color.FromArgb("#B45A74") };
        var save = PrimaryButton("Randevuyu Oluştur");

        save.Clicked += async (_, _) =>
        {
            if (servicePicker.SelectedIndex < 0 || employeePicker.SelectedIndex < 0)
            {
                await DisplayAlert("Eksik Bilgi", "Lütfen hizmet ve çalışan seçimi yapın.", "Tamam");
                return;
            }

            if (!confirm.IsChecked)
            {
                await DisplayAlert("Onay Gerekli", "Randevu bilgilerini onaylamak için kutucuğu işaretleyin.", "Tamam");
                return;
            }

            if (DateOnly.FromDateTime(date.Date) < DateOnly.FromDateTime(DateTime.Today))
            {
                await DisplayAlert("Tarih Hatalı", "Geçmiş tarihe randevu alınamaz.", "Tamam");
                return;
            }

            if (Session.CurrentUser is not null)
            {
                await TrySaveToApi(servicePicker.SelectedIndex, employeePicker.SelectedIndex, date.Date, time.Time, note.Text);
            }

            var selectedService = _services[servicePicker.SelectedIndex];
            await DisplayAlert("Randevunuz Oluşturuldu", $"{selectedService.Name} randevunuz {date.Date:dd.MM.yyyy} saat {time.Time:hh\\:mm} için alındı. Sizi Hinu Beauty Center'da ağırlamaktan mutluluk duyarız.", "Harika");
        };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Spacing = 16,
                Padding = new Thickness(18),
                Children =
                {
                    HeaderBlock(),
                    FormCard("Hizmet", servicePicker),
                    FormCard("Çalışan", employeePicker),
                    FormCard("Tarih", date),
                    FormCard("Saat", time),
                    FormCard("Not", note),
                    new Border
                    {
                        Padding = new Thickness(14, 10),
                        StrokeThickness = 0,
                        StrokeShape = new RoundRectangle { CornerRadius = 18 },
                        BackgroundColor = Color.FromArgb("#FFF3EE"),
                        Content = new HorizontalStackLayout
                        {
                            Spacing = 8,
                            Children =
                            {
                                confirm,
                                new Label { Text = "Randevu bilgilerimi onaylıyorum", VerticalTextAlignment = TextAlignment.Center, TextColor = Color.FromArgb("#5A3B3F") }
                            }
                        }
                    },
                    save
                }
            }
        };
    }

    private async Task TrySaveToApi(int serviceIndex, int employeeIndex, DateTime date, TimeSpan time, string? note)
    {
        try
        {
            var apiServices = (await Api.GetServicesAsync())?.Data ?? [];
            var apiEmployees = (await Api.GetEmployeesAsync())?.Data ?? [];
            if (apiServices.Count == 0 || apiEmployees.Count == 0 || Session.CurrentUser is null) return;

            var service = apiServices[Math.Min(serviceIndex, apiServices.Count - 1)];
            var employee = apiEmployees[Math.Min(employeeIndex, apiEmployees.Count - 1)];
            var dto = new AppointmentCreateUpdateDto(Session.CurrentUser.Id, service.Id, employee.Id, DateOnly.FromDateTime(date), TimeOnly.FromTimeSpan(time), AppointmentStatus.Beklemede, note, Session.CurrentUser.Id);
            await Api.SaveAppointmentAsync(int.TryParse(RouteId, out var id) ? id : null, dto);
        }
        catch
        {
            // API kapalıyken demo formunun görsel akışı bozulmasın.
        }
    }

    private static VerticalStackLayout HeaderBlock() => new()
    {
        Spacing = 6,
        Children =
        {
            new Label { Text = "Randevu Al", FontSize = 30, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#5A3B3F") },
            new Label { Text = "Sizin için en uygun hizmeti, uzmanı ve zamanı seçin.", FontSize = 14, TextColor = Color.FromArgb("#7B676A") }
        }
    };

    private static Picker FormPicker(string title) => new()
    {
        Title = title,
        BackgroundColor = Color.FromArgb("#FFF3EE"),
        TextColor = Color.FromArgb("#5A3B3F"),
        TitleColor = Color.FromArgb("#9A8589")
    };

    private static Border FormCard(string title, View field) => new()
    {
        Padding = new Thickness(16, 12),
        StrokeThickness = 0,
        StrokeShape = new RoundRectangle { CornerRadius = 22 },
        BackgroundColor = Color.FromArgb("#FFFBF8"),
        Shadow = new Shadow { Brush = Brush.Black, Opacity = 0.09f, Radius = 12, Offset = new Point(0, 6) },
        Content = new VerticalStackLayout
        {
            Spacing = 8,
            Children =
            {
                new Label { Text = title, FontAttributes = FontAttributes.Bold, FontSize = 14, TextColor = Color.FromArgb("#B45A74") },
                field
            }
        }
    };

    private static Button PrimaryButton(string text) => new()
    {
        Text = text,
        BackgroundColor = Color.FromArgb("#B45A74"),
        TextColor = Colors.White,
        CornerRadius = 20,
        FontAttributes = FontAttributes.Bold,
        Padding = new Thickness(18, 14)
    };
}
