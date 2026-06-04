using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Runtime.CompilerServices;
using System.Windows.Input;
using HinuBeautyCenter.Maui.Interfaces;
using HinuBeautyCenter.Maui.Models;
using HinuBeautyCenter.Maui.Services;

namespace HinuBeautyCenter.Maui.ViewModels;

public abstract class BaseViewModel : INotifyPropertyChanged
{
    private bool _isBusy;

    public event PropertyChangedEventHandler? PropertyChanged;

    public bool IsBusy
    {
        get => _isBusy;
        set => SetProperty(ref _isBusy, value);
    }

    protected bool SetProperty<T>(ref T backingStore, T value, [CallerMemberName] string propertyName = "")
    {
        if (EqualityComparer<T>.Default.Equals(backingStore, value))
        {
            return false;
        }

        backingStore = value;
        OnPropertyChanged(propertyName);
        return true;
    }

    protected void OnPropertyChanged([CallerMemberName] string propertyName = "") =>
        PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(propertyName));
}

public class AsyncCommand(Func<Task> execute, Func<bool>? canExecute = null) : ICommand
{
    private bool _isExecuting;

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => !_isExecuting && (canExecute?.Invoke() ?? true);

    public async void Execute(object? parameter)
    {
        if (!CanExecute(parameter))
        {
            return;
        }

        try
        {
            _isExecuting = true;
            ChangeCanExecute();
            await execute();
        }
        finally
        {
            _isExecuting = false;
            ChangeCanExecute();
        }
    }

    public void ChangeCanExecute() => CanExecuteChanged?.Invoke(this, EventArgs.Empty);
}

public class AsyncCommand<T>(Func<T?, Task> execute) : ICommand
{
    private bool _isExecuting;

    public event EventHandler? CanExecuteChanged;

    public bool CanExecute(object? parameter) => !_isExecuting;

    public async void Execute(object? parameter)
    {
        if (!CanExecute(parameter))
        {
            return;
        }

        try
        {
            _isExecuting = true;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
            await execute((T?)parameter);
        }
        finally
        {
            _isExecuting = false;
            CanExecuteChanged?.Invoke(this, EventArgs.Empty);
        }
    }
}

public class LoginViewModel(IBeautyDataService dataService, SessionService session) : BaseViewModel
{
    private string _email = "demo@hinu.com";
    private string _password = "123456";

    public string Email { get => _email; set => SetProperty(ref _email, value); }
    public string Password { get => _password; set => SetProperty(ref _password, value); }
    public ICommand LoginCommand => new AsyncCommand(LoginAsync);
    public ICommand RegisterCommand => new AsyncCommand(() => Shell.Current.GoToAsync(nameof(Pages.RegisterPage)));

    private async Task LoginAsync()
    {
        if (string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            await Shell.Current.DisplayAlert("Eksik Bilgi", "E-posta ve şifre alanları boş bırakılamaz.", "Tamam");
            return;
        }

        IsBusy = true;
        var user = await dataService.LoginAsync(Email.Trim(), Password);
        session.SignIn(user);
        IsBusy = false;
        await Shell.Current.GoToAsync("//MainTabs");
    }
}

public class RegisterViewModel(IBeautyDataService dataService, SessionService session) : BaseViewModel
{
    private string _fullName = string.Empty;
    private string _email = string.Empty;
    private string _password = string.Empty;

    public string FullName { get => _fullName; set => SetProperty(ref _fullName, value); }
    public string Email { get => _email; set => SetProperty(ref _email, value); }
    public string Password { get => _password; set => SetProperty(ref _password, value); }
    public ICommand RegisterCommand => new AsyncCommand(RegisterAsync);

    private async Task RegisterAsync()
    {
        if (string.IsNullOrWhiteSpace(FullName) || string.IsNullOrWhiteSpace(Email) || string.IsNullOrWhiteSpace(Password))
        {
            await Shell.Current.DisplayAlert("Eksik Bilgi", "Ad soyad, e-posta ve şifre alanlarını doldurun.", "Tamam");
            return;
        }

        var user = await dataService.RegisterAsync(FullName.Trim(), Email.Trim(), Password);
        session.SignIn(user);
        await Shell.Current.GoToAsync("//MainTabs");
    }
}

public class HomeViewModel(SessionService session) : BaseViewModel
{
    public string WelcomeText => $"Hoş geldin, {session.CurrentUser?.FullName ?? "Hinu misafiri"}";
    public ObservableCollection<PromotionCard> Promotions { get; } =
    [
        new() { Icon = "✦", Title = "Yaza Hazırlık", Description = "Lazer paketlerinde %20 avantaj.", AccentColor = "#B45A74" },
        new() { Icon = "★", Title = "Işıltı Bakımı", Description = "Cilt bakımına serum hediyesi.", AccentColor = "#C89B3C" },
        new() { Icon = "✓", Title = "Spa Molası", Description = "Masaj + bakım kombini.", AccentColor = "#7E3650" }
    ];
    public ObservableCollection<ServiceDto> PopularServices { get; } =
    [
        new(1, "Cilt Bakımı", "Bakım", "Parlak ve nemli cilt görünümü.", 950, 60, true),
        new(2, "Lazer Epilasyon", "Epilasyon", "Konforlu seans planlama.", 1250, 45, true),
        new(3, "Makyaj", "Güzellik", "Özel gün profesyonel makyaj.", 1500, 75, true)
    ];
    public ICommand CreateAppointmentCommand => new AsyncCommand(() => Shell.Current.GoToAsync("//AppointmentCreatePage"));
}

public class ServicesViewModel(IBeautyDataService dataService) : BaseViewModel
{
    private string _searchText = string.Empty;
    private CategoryFilter? _selectedCategory;
    private List<ServiceDto> _allServices = [];

    public ObservableCollection<ServiceDto> Services { get; } = [];
    public ObservableCollection<CategoryFilter> Categories { get; } = [new() { Name = "Tümü" }];
    public ICommand LoadCommand => new AsyncCommand(LoadAsync);

    public string SearchText
    {
        get => _searchText;
        set
        {
            if (SetProperty(ref _searchText, value))
            {
                ApplyFilters();
            }
        }
    }

    public CategoryFilter? SelectedCategory
    {
        get => _selectedCategory;
        set
        {
            if (SetProperty(ref _selectedCategory, value))
            {
                ApplyFilters();
            }
        }
    }

    private async Task LoadAsync()
    {
        IsBusy = true;
        _allServices = (await dataService.GetServicesAsync()).Where(s => s.IsActive).ToList();
        Categories.Clear();
        Categories.Add(new CategoryFilter { Name = "Tümü" });
        foreach (var category in _allServices.Select(s => s.Category).Distinct().OrderBy(c => c))
        {
            Categories.Add(new CategoryFilter { Name = category });
        }
        SelectedCategory ??= Categories.First();
        ApplyFilters();
        IsBusy = false;
    }

    private void ApplyFilters()
    {
        var query = _allServices.AsEnumerable();
        if (!string.IsNullOrWhiteSpace(SearchText))
        {
            query = query.Where(s => s.Name.Contains(SearchText, StringComparison.OrdinalIgnoreCase) || s.Description.Contains(SearchText, StringComparison.OrdinalIgnoreCase));
        }

        if (SelectedCategory is not null && SelectedCategory.Name != "Tümü")
        {
            query = query.Where(s => s.Category == SelectedCategory.Name);
        }

        Services.Clear();
        foreach (var service in query)
        {
            Services.Add(service);
        }
    }
}

public class AppointmentCreateViewModel(IBeautyDataService dataService, SessionService session) : BaseViewModel
{
    private ServiceDto? _selectedService;
    private EmployeeDto? _selectedEmployee;
    private DateTime _selectedDate = DateTime.Today;
    private TimeSpan _selectedTime = new(10, 0, 0);
    private string? _note;
    private bool _isConfirmed;

    public ObservableCollection<ServiceDto> Services { get; } = [];
    public ObservableCollection<EmployeeDto> Employees { get; } = [];
    public ServiceDto? SelectedService { get => _selectedService; set => SetProperty(ref _selectedService, value); }
    public EmployeeDto? SelectedEmployee { get => _selectedEmployee; set => SetProperty(ref _selectedEmployee, value); }
    public DateTime SelectedDate { get => _selectedDate; set => SetProperty(ref _selectedDate, value); }
    public TimeSpan SelectedTime { get => _selectedTime; set => SetProperty(ref _selectedTime, value); }
    public string? Note { get => _note; set => SetProperty(ref _note, value); }
    public bool IsConfirmed { get => _isConfirmed; set => SetProperty(ref _isConfirmed, value); }
    public ICommand LoadCommand => new AsyncCommand(LoadAsync);
    public ICommand CreateCommand => new AsyncCommand(CreateAsync);

    private async Task LoadAsync()
    {
        Services.Clear();
        Employees.Clear();
        foreach (var service in await dataService.GetServicesAsync())
        {
            Services.Add(service);
        }
        foreach (var employee in (await dataService.GetEmployeesAsync()).Where(e => e.IsActive))
        {
            Employees.Add(employee);
        }
    }

    private async Task CreateAsync()
    {
        if (SelectedService is null || SelectedEmployee is null)
        {
            await Shell.Current.DisplayAlert("Eksik Bilgi", "Hizmet ve personel seçimi yapmalısınız.", "Tamam");
            return;
        }

        if (SelectedDate.Date < DateTime.Today)
        {
            await Shell.Current.DisplayAlert("Geçersiz Tarih", "Geçmiş bir tarihe randevu oluşturulamaz.", "Tamam");
            return;
        }

        if (!IsConfirmed)
        {
            await Shell.Current.DisplayAlert("Onay Gerekli", "Randevu bilgilerinizi onaylamalısınız.", "Tamam");
            return;
        }

        var userId = session.CurrentUser?.Id ?? 2;
        await dataService.CreateAppointmentAsync(userId, SelectedService, SelectedEmployee, DateOnly.FromDateTime(SelectedDate), TimeOnly.FromTimeSpan(SelectedTime), Note);
        await Shell.Current.DisplayAlert("Randevu Oluşturuldu", "Randevunuz beklemede durumuyla kaydedildi.", "Tamam");
        await Shell.Current.GoToAsync("//MyAppointmentsPage");
    }
}

public class MyAppointmentsViewModel(IBeautyDataService dataService, SessionService session) : BaseViewModel
{
    public ObservableCollection<AppointmentCard> Appointments { get; } = [];
    public ICommand LoadCommand => new AsyncCommand(LoadAsync);
    public ICommand CancelCommand => new AsyncCommand<AppointmentCard>(CancelAsync);
    public ICommand DetailCommand => new AsyncCommand<AppointmentCard>(OpenDetailAsync);

    private async Task LoadAsync()
    {
        Appointments.Clear();
        foreach (var appointment in await dataService.GetAppointmentsAsync(session.CurrentUser?.Id))
        {
            Appointments.Add(appointment);
        }
    }

    private async Task CancelAsync(AppointmentCard? appointment)
    {
        if (appointment is null)
        {
            return;
        }

        await dataService.CancelAppointmentAsync(appointment.Id);
        await LoadAsync();
    }

    private Task OpenDetailAsync(AppointmentCard? appointment)
    {
        AppointmentDetailViewModel.SelectedAppointment = appointment;
        return Shell.Current.GoToAsync(nameof(Pages.AppointmentDetailPage));
    }
}

public class AppointmentDetailViewModel : BaseViewModel
{
    public static AppointmentCard? SelectedAppointment { get; set; }
    public AppointmentCard? Appointment => SelectedAppointment;
}

public class ProfileViewModel(SessionService session) : BaseViewModel
{
    public string FullName => session.CurrentUser?.FullName ?? "Demo Kullanıcı";
    public string Email => session.CurrentUser?.Email ?? "demo@hinu.com";
    public string Role => session.IsAdmin ? "Yönetici" : "Müşteri";
    public ICommand ChangePasswordCommand => new AsyncCommand(() => Shell.Current.GoToAsync(nameof(Pages.ChangePasswordPage)));
    public ICommand LogoutCommand => new AsyncCommand(async () =>
    {
        session.SignOut();
        await Shell.Current.GoToAsync("//LoginPage");
    });
}

public class ChangePasswordViewModel(IBeautyDataService dataService, SessionService session) : BaseViewModel
{
    private string _currentPassword = string.Empty;
    private string _newPassword = string.Empty;
    private string _newPasswordAgain = string.Empty;

    public string CurrentPassword { get => _currentPassword; set => SetProperty(ref _currentPassword, value); }
    public string NewPassword { get => _newPassword; set => SetProperty(ref _newPassword, value); }
    public string NewPasswordAgain { get => _newPasswordAgain; set => SetProperty(ref _newPasswordAgain, value); }
    public ICommand SaveCommand => new AsyncCommand(SaveAsync);

    private async Task SaveAsync()
    {
        if (string.IsNullOrWhiteSpace(CurrentPassword) || NewPassword.Length < 6 || NewPassword != NewPasswordAgain)
        {
            await Shell.Current.DisplayAlert("Kontrol Edin", "Yeni şifre en az 6 karakter olmalı ve tekrar alanıyla eşleşmelidir.", "Tamam");
            return;
        }

        await dataService.ChangePasswordAsync(session.CurrentUser?.Id ?? 2, CurrentPassword, NewPassword);
        await Shell.Current.DisplayAlert("Başarılı", "Şifreniz güncellendi.", "Tamam");
        await Shell.Current.GoToAsync("..");
    }
}

public class AdminDashboardViewModel(IBeautyDataService dataService) : BaseViewModel
{
    public ObservableCollection<DashboardMetric> Metrics { get; } = [];
    public ICommand LoadCommand => new AsyncCommand(LoadAsync);
    public ICommand EmployeesCommand => new AsyncCommand(() => Shell.Current.GoToAsync("//EmployeesMenu/EmployeesPage"));
    public ICommand AppointmentsCommand => new AsyncCommand(() => Shell.Current.GoToAsync("//MyAppointmentsPage"));

    private async Task LoadAsync()
    {
        var appointments = await dataService.GetAppointmentsAsync();
        var services = await dataService.GetServicesAsync();
        var employees = await dataService.GetEmployeesAsync();
        Metrics.Clear();
        Metrics.Add(new() { Icon = "📅", Title = "Toplam Randevu", Value = appointments.Count.ToString(), AccentColor = "#B45A74" });
        Metrics.Add(new() { Icon = "☀", Title = "Bugünkü Randevular", Value = appointments.Count(a => a.AppointmentDate == DateOnly.FromDateTime(DateTime.Today)).ToString(), AccentColor = "#C89B3C" });
        Metrics.Add(new() { Icon = "✦", Title = "Toplam Hizmet", Value = services.Count.ToString(), AccentColor = "#7E3650" });
        Metrics.Add(new() { Icon = "👤", Title = "Toplam Personel", Value = employees.Count.ToString(), AccentColor = "#6F65C8" });
        Metrics.Add(new() { Icon = "!", Title = "Bekleyen", Value = appointments.Count(a => a.Status == AppointmentStatus.Beklemede).ToString(), AccentColor = "#D28B34" });
    }
}

public class EmployeesViewModel(IBeautyDataService dataService) : BaseViewModel
{
    public ObservableCollection<EmployeeDto> Employees { get; } = [];
    public ICommand LoadCommand => new AsyncCommand(LoadAsync);

    private async Task LoadAsync()
    {
        Employees.Clear();
        foreach (var employee in await dataService.GetEmployeesAsync())
        {
            Employees.Add(employee);
        }
    }
}
