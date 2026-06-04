using Microsoft.Maui.Controls.Shapes;

namespace HinuBeautyCenter.Maui.Pages;

public class ContactPage : BasePage
{
    public ContactPage() : base("İletişim")
    {
        Padding = 0;
        Background = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(1, 1),
            GradientStops =
            {
                new GradientStop(Color.FromArgb("#FFF8F5"), 0.0f),
                new GradientStop(Color.FromArgb("#F1D4CC"), 1.0f)
            }
        };

        Content = new ScrollView
        {
            Content = new VerticalStackLayout
            {
                Spacing = 16,
                Padding = new Thickness(18),
                Children =
                {
                    new Label { Text = "İletişim", FontSize = 30, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#5A3B3F") },
                    new Label { Text = "Randevu ve bilgi için bize ulaşın.", FontSize = 14, TextColor = Color.FromArgb("#7B676A") },
                    AddressCard(),
                    ContactRow("☎", "Telefon", "+90 555 000 00 00"),
                    ContactRow("⌂", "Adres", "Isparta Merkez"),
                    ContactRow("◷", "Çalışma Saatleri", "09:00 - 18:00"),
                    ContactRow("◎", "Instagram", "@hinubeautycenter")
                }
            }
        };
    }

    private static Border AddressCard() => new()
    {
        Padding = new Thickness(22),
        StrokeThickness = 0,
        StrokeShape = new RoundRectangle { CornerRadius = 28 },
        Background = new LinearGradientBrush
        {
            StartPoint = new Point(0, 0),
            EndPoint = new Point(1, 1),
            GradientStops =
            {
                new GradientStop(Color.FromArgb("#B45A74"), 0.0f),
                new GradientStop(Color.FromArgb("#E8AEB0"), 1.0f)
            }
        },
        Shadow = new Shadow { Brush = Brush.Black, Opacity = 0.16f, Radius = 18, Offset = new Point(0, 8) },
        Content = new VerticalStackLayout
        {
            Spacing = 10,
            Children =
            {
                new Label { Text = "Hinu Beauty Center", FontSize = 24, FontAttributes = FontAttributes.Bold, TextColor = Colors.White },
                new Label { Text = "Isparta Merkez", FontSize = 16, TextColor = Color.FromArgb("#FFF8F5") },
                new Label { Text = "Soft atmosfer, profesyonel ekip ve zarif bakım deneyimi.", FontSize = 13, TextColor = Color.FromArgb("#FFF8F5") }
            }
        }
    };

    private static Border ContactRow(string icon, string title, string value) => new()
    {
        Padding = new Thickness(16),
        StrokeThickness = 0,
        StrokeShape = new RoundRectangle { CornerRadius = 22 },
        BackgroundColor = Color.FromArgb("#FFFBF8"),
        Shadow = new Shadow { Brush = Brush.Black, Opacity = 0.09f, Radius = 12, Offset = new Point(0, 6) },
        Content = new Grid
        {
            ColumnDefinitions = { new ColumnDefinition { Width = 42 }, new ColumnDefinition() },
            ColumnSpacing = 12,
            Children =
            {
                new Label { Text = icon, FontSize = 24, TextColor = Color.FromArgb("#B45A74"), VerticalTextAlignment = TextAlignment.Center },
                TextBlock(title, value)
            }
        }
    };

    private static VerticalStackLayout TextBlock(string title, string value)
    {
        var block = new VerticalStackLayout
        {
            Spacing = 2,
            Children =
            {
                new Label { Text = title, FontAttributes = FontAttributes.Bold, TextColor = Color.FromArgb("#5A3B3F") },
                new Label { Text = value, TextColor = Color.FromArgb("#7B676A") }
            }
        };
        Grid.SetColumn(block, 1);
        return block;
    }
}
