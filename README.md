# YTD Akademi - Borsa ve Finans Eğitim Platformu

Bu repository, YTD Akademi projesinin kaynak kodlarını ve dokümantasyonunu içermektedir. Bu proje, "Mühendislik Tasarımı 2" dersi kapsamında geliştirilmektedir.

## Proje Hakkında

YTD Akademi, kullanıcıların finansal okuryazarlığını artırmayı, borsa işlemlerini risk almadan simüle etmelerini ve yapay zeka (ML.NET) destekli piyasa analizlerinden faydalanmalarını sağlayan yenilikçi bir platformdur.

## Klasör Yapısı

*   `src/`: Projenin kaynak kodları (ASP.NET Core MVC, C#, Entity Framework Core).
*   `docs/`: Proje raporları (Mimari ve Güvenlik Raporu, Test Senaryoları vb.).
*   `.gitignore`: Gereksiz derleme (build) dosyalarının (bin, obj vb.) Git'e aktarılmasını engeller.

## Kullanılan Teknolojiler

*   **Backend:** C#, ASP.NET Core MVC, Entity Framework Core, ML.NET
*   **Frontend:** HTML5, CSS3, JavaScript, Bootstrap
*   **Veritabanı:** SQL Server

## Kurulum ve Çalıştırma

1.  Bu repoyu bilgisayarınıza klonlayın.
2.  `src` klasörü içindeki çözümü (`.sln` veya `.csproj`) Visual Studio veya tercih ettiğiniz bir IDE ile açın.
3.  `appsettings.json` içerisinden veritabanı bağlantı dizesini (`ConnectionStrings`) kendi SQL Server'ınıza göre güncelleyin.
4.  Gerekli NuGet paketlerini geri yükleyin (`dotnet restore`).
5.  Veritabanını oluşturmak için Package Manager Console üzerinden `Update-Database` veya CLI üzerinden `dotnet ef database update` komutunu çalıştırın.
6.  Projeyi çalıştırın (`F5` veya `dotnet run`).

## Geliştirme Durumu (Roadmap)

Projenin mevcut durumu, tamamlanan özellikler ve gelecek yol haritası için kaynak kodlar içerisindeki `YAPILACAKLAR.md` ve `FUTURE_ROADMAP.md` dosyalarını inceleyebilirsiniz.

---
*Bu repository Claude vb. yapay zeka araçlarıyla çalışmayı kolaylaştırmak amacıyla otomatik olarak düzenlenip dışa aktarılmıştır.*
