using HinuBeautyCenter.Maui.Models;
using System.Text.RegularExpressions;

namespace HinuBeautyCenter.Maui.Pages;

[QueryProperty(nameof(RouteId), "id")]
public partial class AddEditEmployeePage : BasePage
{
    public string? RouteId { get; set; }

    public AddEditEmployeePage() : base("Personel Formu")
    {
        var name = new Entry { Placeholder = "Ad soyad", MaxLength = 100 };
        var specialty = new Entry { Placeholder = "Uzmanlık", MaxLength = 100 };
        var phone = new Entry { Placeholder = "05XXXXXXXXX", Keyboard = Keyboard.Telephone, MaxLength = 11 };
        var active = new CheckBox { IsChecked = true };
        var save = new Button { Text = "Kaydet" };
        save.Clicked += async (_, _) =>
        {
            if (Session.CurrentUser is null) return;
            if (string.IsNullOrWhiteSpace(name.Text) || string.IsNullOrWhiteSpace(specialty.Text) || !PhoneRegex().IsMatch(phone.Text ?? "")) { await ShowMessage("Alanlar zorunludur; telefon 05XXXXXXXXX formatında olmalıdır."); return; }
            var result = await Api.SaveEmployeeAsync(int.TryParse(RouteId, out var id) ? id : null, new EmployeeCreateUpdateDto(name.Text, specialty.Text, phone.Text!, active.IsChecked, Session.CurrentUser.Id));
            await ShowMessage(result?.Message ?? "İşlem tamamlanamadı.");
            if (result?.Success == true) await Shell.Current.GoToAsync("..");
        };
        Content = new VerticalStackLayout { Spacing = 10, Children = { Header("Personel"), name, specialty, phone, new HorizontalStackLayout { Children = { new Label { Text = "Aktif" }, active } }, save } };
    }

    [GeneratedRegex(@"^05\d{9}$")]
    private static partial Regex PhoneRegex();
}
