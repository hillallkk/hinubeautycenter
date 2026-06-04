using HinuBeautyCenter.Maui.Models;

namespace HinuBeautyCenter.Maui.Pages;

[QueryProperty(nameof(RouteId), "id")]
public class AddEditServicePage : BasePage
{
    public string? RouteId { get; set; }

    public AddEditServicePage() : base("Hizmet Formu")
    {
        var name = new Entry { Placeholder = "Hizmet adı", MaxLength = 100 };
        var category = new Picker { Title = "Kategori", ItemsSource = new[] { "Cilt", "Epilasyon", "Tırnak", "Masaj", "Makyaj" } };
        var desc = new Editor { Placeholder = "Açıklama", MaxLength = 500, HeightRequest = 100 };
        var price = new Entry { Placeholder = "Fiyat", Keyboard = Keyboard.Numeric };
        var duration = new Entry { Placeholder = "Süre dakika", Keyboard = Keyboard.Numeric };
        var active = new CheckBox { IsChecked = true };
        var save = new Button { Text = "Kaydet" };
        save.Clicked += async (_, _) =>
        {
            if (Session.CurrentUser is null) return;
            if (string.IsNullOrWhiteSpace(name.Text) || category.SelectedItem is null || !decimal.TryParse(price.Text, out var p) || !int.TryParse(duration.Text, out var d)) { await ShowMessage("Ad, kategori, fiyat ve süre geçerli olmalıdır."); return; }
            var dto = new ServiceCreateUpdateDto(name.Text, category.SelectedItem.ToString()!, desc.Text ?? "", p, d, active.IsChecked, Session.CurrentUser.Id);
            var result = await Api.SaveServiceAsync(int.TryParse(RouteId, out var id) ? id : null, dto);
            await ShowMessage(result?.Message ?? "İşlem tamamlanamadı.");
            if (result?.Success == true) await Shell.Current.GoToAsync("..");
        };
        Content = new ScrollView { Content = new VerticalStackLayout { Spacing = 10, Children = { Header("Hizmet"), name, category, desc, price, duration, new HorizontalStackLayout { Children = { new Label { Text = "Aktif" }, active } }, save } } };
    }
}
