# 📂 YTD Akademi - Veritabanı Mantığı ve İyileştirme Raporu

Bu rapor, sistemin veritabanı bütünlüğünü korumak, performansı artırmak ve olası mantıksal hataları önlemek için geliştirilen çözümleri içerir.

---

## 🛠️ Bölüm 1: Mevcut Mimarideki Güçlü Yönler (3. ve 4. Adım Analizi)

### 👻 1. "Hayalet Kullanıcı" ve Veri Bütünlüğü (3. Adım)
**Sorun:** `KullaniciGiris` kaydı olup `KullaniciBilgileri` (Profil) kaydı olmayan kullanıcılar, Dashboard'un çökmesine veya hatalı çalışmasına neden olabilir.

**Çözüm Mantığı:**
*   **Atomik Kayıt:** Kayıt (`Register`) ve Google Login işlemlerinde `KullaniciGiris` ve `KullaniciBilgileri` nesneleri aynı `SaveChangesAsync()` çağrısı içinde veritabanına yazılır. Bu, birinin yazılıp diğerinin yazılmaması riskini ortadan kaldırır.
*   **Cascade Delete (Kademeli Silme):** `ApplicationDbContext` içinde tanımlanan ilişki sayesinde, bir kullanıcı silindiğinde ona bağlı profil de veritabanı seviyesinde otomatik olarak silinir.
*   **Dashboard Safety Guard:** `DashboardController` içinde yapılan `profile == null` kontrolü, veri tabanında manuel bir müdahale olsa dahi uygulamanın çökmesini engeller ve kullanıcıyı güvenli bir şekilde Login sayfasına yönlendirir.

### ⚡ 2. Veri Performansı ve Mimari (4. Adım)
**Sorun:** Kullanıcı sayısı arttığında, e-posta üzerinden yapılan aramalar (JOIN işlemleri) veritabanında "Full Table Scan" yaparak performansı düşürecektir.

**Çözüm Mantığı:**
*   **Bire-Bir (1:1) İlişki Yapılanması:** `UserId` üzerinden kurulan ilişki, `Guid` bazlı olduğu için hızlı eşleşme sağlar.
*   **Unique Index Stratejisi:** `KullaniciGiris` tablosundaki `Email` kolonuna `Unique Index` eklenerek hem veri mükerrerliği önlenir hem de sorgu performansı optimize edilir.
*   **Navigasyon Property Kullanımı:** Sorguların `Include(p => p.Giriş)` gibi EF Core özellikleri üzerinden yapılması, SQL seviyesinde optimize edilmiş JOIN'ler üretilmesini sağlar.

---

## 🚀 Bölüm 2: Uygulanan Çözümler ve Teknik Detaylar (1. ve 2. Adım)

### 📧 1. Dashboard Sorgu Optimizasyonu (Case-Insensitivity)
**Çözüm:** `DashboardController` içindeki LINQ sorgusu `.ToLower()` metodu ile güncellendi.
*   **Neden:** Farklı ortamlarda (farklı veritabanı harf duyarlılığı ayarları) e-postaların büyük/küçük harf farkı nedeniyle bulunamaması riskini sıfıra indirmek için her iki taraf da normalize edildi.
*   **Kod Değişimi:** `.FirstOrDefaultAsync(p => p.Giriş.Email.ToLower() == email.ToLower())`

### 🔗 2. Google Account Linking (Hesap Bağlama)
**Çözüm:** `AccountController.GoogleResponse` içine "Akıllı Eşleşme" mantığı eklendi.
*   **Mantık:** Eğer bir kullanıcı sisteme Google ile girmeye çalışırsa ve e-posta adresi veritabanında mevcut ama `ExternalId` (Google ID) boşsa, sistem bu hesabı otomatik olarak Google kimliğiyle "bağlar".
*   **Avantaj:** Kullanıcının daha önce manuel kayıt olup şimdi Google ile zahmetsizce devam etmesini sağlar; veri kirliliği (mükerrer kayıt) önlenir.
*   **Loglama:** Bu işlem her yapıldığında `SecurityLog` tablosuna `GOOGLE_ACCOUNT_LINKED` eylemi kaydedilir.

---

## 🏗️ Bölüm 3: Veritabanı Oluşturma Stratejisi (EnsureCreated vs Migrations)

Projede veritabanı şeması oluşturulurken `context.Database.EnsureCreated()` metodu tercih edilmiştir. Bu durumun teknik nedenleri ve gelecekteki geçiş planı aşağıdadır:

### ⚡ Neden EnsureCreated?
*   **Hızlı Prototipleme:** Geliştirme aşamasında (Early-stage development) migration dosyalarıyla boğuşmadan, uygulama her başladığında şemanın otomatik oluşturulması süreci hızlandırır.
*   **Bağımsızlık:** Migration dosyalarına bağımlı kalmadan, modellerde yapılan hızlı değişikliklerin temiz bir veritabanında hemen karşılık bulmasını sağlar.
*   **Düşük Karmaşıklık:** Küçük ölçekli ekiplerde veya bireysel geliştirmede migration geçmişi yönetimi (Migration History) ek bir iş yükü oluşturabilir; `EnsureCreated` bu yükü ortadan kaldırır.

### ⚠️ Kritik Sınırı ve Riskler
*   **Şema Güncelleme Sorunu:** `EnsureCreated`, veritabanı zaten varsa modellerdeki yeni değişiklikleri (yeni kolon, tip değişikliği vb.) mevcut tabloya yansıtamaz. Bu yüzden projede `AuthProvider` ve `ExternalId` gibi eklemeler manuel `ALTER TABLE` sorgularıyla yapılmak zorunda kalınmıştır.
*   **Veri Kaybı Riski:** Şema değişikliği gerektiğinde `EnsureCreated` ile devam etmek için bazen tabloyu silip tekrar oluşturmak gerekebilir (Drop & Recreate), bu da test verilerinin kaybına yol açar.

### 📅 Gelecek Adım: Migration Geçişi
Proje "Production" aşamasına yaklaştığında veya şema artık tamamen sabitlenip canlı veri tutulmaya başlandığında (JWT entegrasyonu sonrası önerilen adım):
1.  `EnsureCreated` metodu `Program.cs`'ten kaldırılmalıdır.
2.  `dotnet ef migrations add InitialCreate` komutuyla ilk migration oluşturulmalıdır.
3.  Tüm şema değişiklikleri artık migration dosyaları üzerinden "Versioning" mantığıyla takip edilmelidir.

### 🔑 4. JWT Refresh Token Tablosu (Gelecek Hazırlığı)
JWT mimarisine geçişte, oturumların güvenli bir şekilde yenilenmesi için gereken SQL şeması:

```sql
CREATE TABLE [UserRefreshTokens] (
    [Id] UNIQUEIDENTIFIER PRIMARY KEY DEFAULT NEWID(),
    [UserId] UNIQUEIDENTIFIER NOT NULL,
    [Token] NVARCHAR(512) NOT NULL,
    [ExpiresAt] DATETIME NOT NULL,
    [IsRevoked] BIT NOT NULL DEFAULT 0,
    [CreatedAt] DATETIME DEFAULT GETUTCDATE(),
    FOREIGN KEY ([UserId]) REFERENCES [KullaniciGiris]([Id]) ON DELETE CASCADE
);
```

---

## 🏁 Sonuç
Bu iyileştirmelerle birlikte YTD Akademi veritabanı katmanı; **veri bütünlüğü**, **esnek giriş yöntemleri** ve **performans odaklı sorgu yapısıyla** profesyonel bir standarta ulaşmıştır.
