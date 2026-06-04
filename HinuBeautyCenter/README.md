# Hinu Guzellik Merkezi Randevu Sistemi

Bu cozum iki projeden olusur:

- `HinuBeautyCenter.Api`: ASP.NET Core Minimal API, Entity Framework Core Code First, SQL Server
- `HinuBeautyCenter.Maui`: .NET MAUI mobil/desktop istemci

## Calistirma

1. SQL Server LocalDB veya kendi SQL Server instance'inizin calistigindan emin olun.
2. `HinuBeautyCenter.Api/appsettings.json` icindeki `DefaultConnection` baglantisini gerekirse guncelleyin.
3. Paketleri ve yerel EF aracini yukleyin:

```powershell
dotnet restore --configfile NuGet.config
dotnet tool restore
```

4. Migration ve veritabani komutlari:

```powershell
dotnet dotnet-ef migrations add InitialCreate --project HinuBeautyCenter.Api --startup-project HinuBeautyCenter.Api
dotnet dotnet-ef database update --project HinuBeautyCenter.Api --startup-project HinuBeautyCenter.Api
```

> Projede EF Core tarafindan uretilmis fiziksel migration dosyalari vardir. Bu makinede `sqllocaldb` bulunamazsa SQL Server Express LocalDB veya tam SQL Server kurulumu yapilmali, sonra `DefaultConnection` buna gore guncellenmelidir.

5. API'yi calistirin:

```powershell
dotnet run --project HinuBeautyCenter.Api --urls http://localhost:5000
```

6. MAUI uygulamasini Visual Studio ile acip Windows/Android hedefinde calistirin.

## Ornek Kullanici

- Admin e-posta: `admin@hinu.com`
- Admin sifre: `Admin123!`

## Icerik

Backend tarafinda auth, service, employee ve appointment servisleri interface + service siniflariyla yazildi. CRUD endpointleri, LINQ ile listeleme/arama/filtreleme, DTO yapilari, `ApiResponse<T>`, Code First entity'leri, audit alanlari ve seed verileri bulunur.

MAUI tarafinda istenen sayfalar ve kontroller eklendi: `CollectionView`, `Picker`, `DatePicker`, `TimePicker`, `CheckBox`, ek kontrol olarak `SearchBar`, `RefreshView` ve `ActivityIndicator`.

## Dogrulama

```powershell
dotnet build HinuBeautyCenter.Api\HinuBeautyCenter.Api.csproj --no-restore
dotnet build HinuBeautyCenter.Maui\HinuBeautyCenter.Maui.csproj -f net9.0-windows10.0.19041.0 --no-restore
```
