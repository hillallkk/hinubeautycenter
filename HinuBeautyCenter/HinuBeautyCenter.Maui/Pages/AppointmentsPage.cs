using System.Collections.ObjectModel;
using HinuBeautyCenter.Maui.Models;

namespace HinuBeautyCenter.Maui.Pages;

public class AppointmentsPage : BasePage
{
    private readonly ObservableCollection<AppointmentDto> _items = new();

    public AppointmentsPage() : base("Randevular")
    {
        var status = new Picker { Title = "Durum", ItemsSource = Enum.GetNames<AppointmentStatus>() };
        var add = new Button { Text = "Randevu Oluştur" };
        var list = new CollectionView { ItemsSource = _items, ItemTemplate = new DataTemplate(() =>
        {
            var title = new Label { FontAttributes = FontAttributes.Bold };
            var detail = new Label { FontSize = 13, TextColor = Colors.DimGray };
            title.SetBinding(Label.TextProperty, nameof(AppointmentDto.ServiceName));
            detail.SetBinding(Label.TextProperty, new Binding(".", stringFormat: "{0}"));
            return new VerticalStackLayout { Padding = 10, Children = { title, detail } };
        }) };
        list.SelectionChanged += async (_, e) =>
        {
            if (e.CurrentSelection.FirstOrDefault() is AppointmentDto item) await Navigation.PushAsync(new AppointmentDetailPage(item));
        };
        add.Clicked += async (_, _) => await Shell.Current.GoToAsync(nameof(AddEditAppointmentPage));
        status.SelectedIndexChanged += async (_, _) => await Load();
        Content = new RefreshView { Command = new Command(async () => await Load()), Content = new VerticalStackLayout { Children = { Header("Randevular"), status, add, list } } };
        Loaded += async (_, _) => await Load();
    }

    private async Task Load()
    {
        var userId = Session.IsAdmin ? null : Session.CurrentUser?.Id;
        var result = await Api.GetAppointmentsAsync(userId);
        _items.Clear();
        foreach (var item in result?.Data ?? []) _items.Add(item);
    }
}
