# YTD Akademi

YTD Akademi, finansal okuryazarlik, BIST hisse takibi, portfoy/cuzdan simulasyonu ve yapay zeka destekli piyasa analizi icin gelistirilmis bir ASP.NET Core MVC projesidir. Proje, Muhendislik Tasarimi 2 dersi kapsaminda hazirlanmistir.

## Ozellikler

- Kullanici kaydi, giris, Google OAuth ve JWT tabanli API kimlik dogrulama
- Finans egitim modulleri ve ders detay sayfalari
- Piyasa ozeti, haberler, market mover verileri ve dashboard ekranlari
- BIST hisseleri icin fiyat guncelleme, tercih listesi ve detay gorunumleri
- Sanal cuzdan, portfoy, bekleyen emir ve islem gecmisi akislari
- ML.NET tabanli piyasa duyarliligi ve haber analizi servisleri

## Teknolojiler

- .NET 9, ASP.NET Core MVC
- Entity Framework Core, SQL Server
- ML.NET
- Bootstrap, jQuery, Razor Views

## Klasor Yapisi

- `src/`: Uygulama kaynak kodlari
- `src/Controllers/`, `src/Models/`, `src/Services/`, `src/Data/`: MVC ve servis katmanlari
- `src/Views/`: Razor view dosyalari
- `src/wwwroot/`: Statik dosyalar
- `src/Migrations/`: EF Core migration dosyalari
- `docs/`: Proje raporlari ve test dokumantasyonu

## Kurulum

Gereksinimler:

- .NET 9 SDK
- SQL Server veya SQL Server Express
- EF Core CLI araci (`dotnet-ef`)

Projeyi calistirma:

```powershell
cd src
dotnet restore
dotnet ef database update
dotnet run
```

Tarayicida `http://localhost:5000` veya konsolda gosterilen yerel adrese gidin.

## Konfigurasyon

`src/appsettings.json` dosyasi GitHub icin guvenli placeholder degerlerle tutulur. Gercek API anahtarlari, SMTP bilgileri, Google OAuth bilgileri ve guclu JWT anahtari repoya yazilmamalidir.

Gelistirme ortaminda user-secrets kullanabilirsiniz:

```powershell
cd src
dotnet user-secrets set "Jwt:Key" "en-az-32-karakterlik-guclu-bir-anahtar"
dotnet user-secrets set "Google:ClientId" "google-client-id"
dotnet user-secrets set "Google:ClientSecret" "google-client-secret"
dotnet user-secrets set "FMP:ApiKey" "fmp-api-key"
dotnet user-secrets set "CollectApi:ApiKey" "collectapi-key"
```

Yerel veya canli ortama ozel ayarlar icin `src/appsettings.Local.json` ya da ortam degiskenleri kullanilabilir. Bu dosyalar `.gitignore` ile disarida birakilir.

Ornek yerel ayar sablonu:

```powershell
Copy-Item src/appsettings.Local.example.json src/appsettings.Local.json
```

`appsettings.Local.json` dosyasini kendi SQL Server, SMTP, Google OAuth ve API anahtari degerlerinizle doldurun. Bu dosya repoya eklenmez.

## GitHub Notlari

Derleme ciktilari (`bin/`, `obj/`, `build-check*/`), loglar, zip arsivleri, gecici KAP parcaciklari ve kullanici profil yuklemeleri repoya dahil edilmez. `docs/` altinda yalniz proje dokumantasyonu tutulur; dis kaynak PDF arsivleri bilincli olarak disarida birakilmistir.

GitHub Actions, her push ve pull request icin `dotnet restore` ve `dotnet build` calistirir.
