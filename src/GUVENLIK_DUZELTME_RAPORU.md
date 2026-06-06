# Güvenlik ve Mimari Düzeltme Raporu

Tarih: 24 Nisan 2026

Bu rapor, önceki incelemede bulunan kritik ve yüksek öncelikli sorunlara karşı kod tabanında yapılan düzeltmeleri açıklar. Her başlıkta ne yaptığım, neden yaptığım ve bunun projeye etkisi yer alır.

## 1. Gizli Anahtarlar Kaynak Koddan Çıkarıldı

### Ne yaptım?

`appsettings.json` içindeki gerçek SMTP parolası, Google OAuth secret, JWT signing key ve piyasa API anahtarlarını kaldırdım. Bu alanları boş placeholder değerler olarak bıraktım.

Değişen dosyalar:

- `appsettings.json`
- `YTDAkademi.csproj`
- `Program.cs`

`YTDAkademi.csproj` içine `UserSecretsId` ekledim. `Program.cs` içinde development ortamında `User Secrets` okunacak şekilde yapılandırma ekledim.

### Neden yaptım?

Gizli anahtarların repo içinde düz metin durması, repo erişimi olan herkesin SMTP hesabını, Google OAuth istemcisini, JWT üretimini veya piyasa API servislerini kötüye kullanabilmesi anlamına gelir. Bu bir P0 güvenlik riskidir.

### Etkisi ne?

Kod artık sırları doğrudan repodan okumuyor. Gerçek değerler development için `dotnet user-secrets`, production için environment variable veya secret store üzerinden verilmelidir.

### Hâlâ yapılması gereken

Daha önce repoya girmiş olan gerçek sırlar güvenli kabul edilmemelidir. SMTP uygulama parolası, Google OAuth secret, JWT key ve CollectAPI/FMP anahtarları ilgili servislerden rotate edilmelidir.

## 2. Authentication Challenge Akışı Düzeltildi

### Ne yaptım?

`Program.cs` içinde varsayılan authentication challenge şemasını Google yerine cookie olarak ayarladım. Google login artık yalnızca kullanıcı açıkça Google giriş endpointine gittiğinde çalışıyor.

Önemli değişiklik:

- `DefaultChallengeScheme = CookieAuthenticationDefaults.AuthenticationScheme`
- Google OAuth yalnızca `Google:ClientId` ve `Google:ClientSecret` doluysa sisteme ekleniyor.

### Neden yaptım?

Uygulama çoğunlukla cookie tabanlı yerel login akışıyla çalışıyordu. Buna rağmen default challenge Google seçildiği için `[Authorize]` korumalı sayfalara anonim erişimde kullanıcı yerel login ekranı yerine doğrudan Google challenge akışına düşebilirdi.

### Etkisi ne?

Yetkisiz kullanıcılar artık yerel login/landing akışına yönlenir. Google login opsiyonel ve bilinçli bir giriş yöntemi olarak kalır.

## 3. JWT Akışı Tutarlı Hale Getirildi

### Ne yaptım?

Frontend tarafında hâlâ beklenen iki endpointi backend’e geri ekledim:

- `GET /api/account/get-token-from-session`
- `POST /api/account/refresh-token`

Login yanıtına tekrar `accessToken` ve `refreshToken` ekledim. `JwtService` içine `ClaimTypes.Name`, `ClaimTypes.Email` ve `ClaimTypes.NameIdentifier` claimlerini ekledim.

Değişen dosyalar:

- `Controllers/AccountController.cs`
- `Services/JwtService.cs`
- `Program.cs`

### Neden yaptım?

Dashboard ve login view’ları hâlâ token bekliyordu. Endpointler yokken tarayıcı tarafında hatalı istekler oluşuyordu. Bu durum kullanıcı deneyimini ve API davranışını yarım bırakıyordu.

### Etkisi ne?

Cookie ana oturum yöntemi olarak kalırken mevcut frontend JWT beklentileri de kırılmadan çalışır hale geldi.

### Bilinmesi gereken

Refresh tokenlar şu an memory cache içinde tutuluyor. Uygulama restart olduğunda refresh tokenlar geçersiz olur. Production kalitesi için refresh tokenların veritabanında hashlenmiş şekilde saklanması daha doğru olur.

## 4. Parola Saklama Güçlendirildi

### Ne yaptım?

Yeni kullanıcı parolaları artık tek iterasyon SHA-256 yerine ASP.NET Core `PasswordHasher<KullaniciGiris>` ile hashleniyor.

Eski kullanıcılar için geçiş mantığı ekledim:

- Kullanıcı eski SHA-256 hash ile başarılı giriş yaparsa parola otomatik olarak yeni formata yükseltiliyor.
- Başarısız girişlerde bilgi sızdırmayan genel hata mesajı korunuyor.

Değişen dosya:

- `Controllers/AccountController.cs`

### Neden yaptım?

SHA-256 + salt parola saklamak için güncel standart değildir. Brute-force maliyeti düşüktür. ASP.NET `PasswordHasher`, PBKDF2 tabanlı ve parola saklama için daha uygun bir yaklaşımdır.

### Etkisi ne?

Yeni kayıtlar daha güçlü hash formatıyla saklanır. Mevcut kullanıcılar şifre sıfırlamadan, ilk başarılı login sırasında güvenli formata taşınır.

## 5. OTP Üretimi Kriptografik RNG’ye Taşındı

### Ne yaptım?

`new Random()` ile üretilen OTP kodlarını `RandomNumberGenerator.GetInt32(...)` ile üretilecek şekilde değiştirdim.

Değişen yerler:

- Kayıt OTP üretimi
- Kod yeniden gönderme
- Şifre sıfırlama OTP üretimi

### Neden yaptım?

`Random()` güvenlik amaçlı kod üretimi için uygun değildir. OTP gibi tek kullanımlık doğrulama kodlarında kriptografik rastgelelik gerekir.

### Etkisi ne?

Doğrulama ve şifre sıfırlama kodlarının tahmin edilebilirliği ciddi şekilde azaltıldı.

## 6. Veritabanı Oluşturma Stratejisi Migration’a Taşındı

### Ne yaptım?

`Program.cs` içindeki `EnsureCreated()` ve manuel `ExecuteSqlRaw(...)` tablo oluşturma bloklarını kaldırdım. Startup sırasında artık `context.Database.Migrate()` çalışıyor.

Yeni migration eklendi:

- `Migrations/20260424183913_AddMarketDataIndexes.cs`

### Neden yaptım?

`EnsureCreated()` ve elle SQL birlikte kullanıldığında veritabanı şeması zamanla EF Core migration geçmişinden kopar. Bu da şema drift’i, eksik kolonlar, beklenmeyen runtime hataları ve ekip içinde yanlış güven üretir.

### Etkisi ne?

Veritabanı şeması için tek kaynak EF Core migration oldu. Uygulama açılırken bekleyen migrationlar uygulanır.

## 7. Piyasa Verileri İçin DB Seviyesi Tekillik Eklendi

### Ne yaptım?

`ApplicationDbContext` içinde iki unique index ekledim:

- `PiyasaOzetleri.Sembol`
- `PiyasaHaberleri.Url`

Migration içine mevcut mükerrer kayıtları index öncesinde temizleyen SQL ekledim.

### Neden yaptım?

Servisler kod tarafında `Sembol` ve `Url` alanlarını tekil varsayıyordu. DB seviyesinde garanti yoksa duplicate kayıtlar ileride `ToDictionaryAsync`, haber kontrolü veya dashboard sorgularında runtime hatalara yol açabilir.

### Etkisi ne?

Veri bütünlüğü artık sadece servis koduna bağlı değil, veritabanı tarafından da korunuyor.

## 8. Piyasa Güncelleme Zamanlaması Düzeltildi

### Ne yaptım?

`PiyasaVeriGuncelleyici` içindeki `needsUpdate = true` satırı nedeniyle her döngüde dış API çağrısı yapılması sorununu düzelttim. Servis artık:

- İlk açılışta veri eskiyse güncelleme yapıyor.
- Normal akışta saat 11:00 ve 18:00 tetiklerini dikkate alıyor.
- Her 5 dakikada bir sadece kontrol yapıyor, her seferinde dış API’ye gitmiyor.

### Neden yaptım?

Eski hali API limitlerini tüketebilir, dış servis bağımlılığını gereksiz artırır ve yorumlarda anlatılan davranışla gerçek davranışı çeliştirirdi.

### Etkisi ne?

Rate-limit riski ve gereksiz dış API yükü azaldı.

## 9. CollectAPI Anahtarı Koddan Çıkarıldı

### Ne yaptım?

`PiyasaVeriGuncelleyici` içinde hardcoded CollectAPI anahtarını kaldırdım. Servis artık `CollectApi:ApiKey` yapılandırmasını okuyor.

Anahtar yoksa hisse güncelleme kısmı loglanarak atlanıyor; uygulama tamamen çökmüyor.

### Neden yaptım?

API anahtarının servis kodunda düz metin durması aynı şekilde secret leak riskidir.

### Etkisi ne?

Kod güvenli kalır. API anahtarı olmayan development ortamlarında uygulama çalışmaya devam eder.

## 10. Eğitim Modülü İçin Yetkilendirme Açıldı

### Ne yaptım?

`TrainingController` üzerindeki yorum satırına alınmış `[Authorize]` niteliğini tekrar aktif ettim.

### Neden yaptım?

Eğitim paneli kullanıcıya özel bir alan gibi davranıyor. Yetkilendirme kapalıyken anonim kullanıcıların eğitim sayfasına erişmesi mümkün olabilirdi.

### Etkisi ne?

Eğitim modülü artık oturum gerektirir.

## 11. Build Doğrulaması

### Ne çalıştırdım?

`dotnet build`

### Sonuç

Build başarılı.

Kalan uyarılar:

- `Services/PiyasaDuyarliligiAIServisi.cs` içinde nullability uyarıları var.
- Bu uyarılar yaptığım güvenlik düzeltmelerinden kaynaklanmıyor.
- Derlemeyi engellemiyor.

## Kalan Riskler ve Önerilen Sonraki Adımlar

### 1. Sırların rotate edilmesi

Koddan kaldırmak yeterli değildir. Daha önce görünen tüm gerçek sırlar ilgili servislerden yenilenmelidir.

Önerilen sırlar:

- SMTP uygulama parolası
- Google OAuth client secret
- JWT signing key
- CollectAPI/FMP API anahtarları

### 2. Refresh tokenların kalıcı ve hashli saklanması

Şu an refresh tokenlar memory cache içinde. Bu development için kabul edilebilir, production için eksiktir.

Önerilen çözüm:

- `UserRefreshTokens` tablosu
- Refresh token hash saklama
- Logout sırasında revoke
- Token rotation kayıtları

### 3. AI duyarlılık servisinin dürüst ürünleştirilmesi

`PiyasaDuyarliligiAIServisi` hâlâ sentetik veriyle model eğitiyor. Bu teknik olarak çalışan ama ürün iddiası açısından riskli bir alan.

Önerilen çözüm:

- Gerçek etiketli veri yoksa modülü “kural tabanlı duyarlılık skoru” olarak adlandırmak
- Gerçek eğitim veri seti geldiğinde ML iddiasını güçlendirmek

### 4. Eğitim modülü dokümantasyon farkı

Yetkilendirme açıldı, fakat dokümantasyonda anlatılan tamamlama, ödül, mastery ve modül bitirme ekranı gibi özellikler hâlâ kodda tam görünmüyor.

Önerilen çözüm:

- Ya dokümantasyonu gerçek koda göre güncellemek
- Ya da eğitim ilerleme sistemini ayrı bir geliştirme işi olarak tamamlamak

### 5. Test projesi eklenmesi

Projede otomatik test altyapısı görünmüyor. Auth, parola geçişi, OTP, migration ve piyasa güncelleme davranışı için test eklenmesi iyi olur.

Önerilen ilk testler:

- Eski SHA-256 kullanıcı login sonrası yeni hash formatına geçiyor mu?
- Yeni kullanıcı parolası `PasswordHasher` ile saklanıyor mu?
- OTP formatı 6 haneli mi?
- Yetkisiz kullanıcı dashboard/training erişiminde login akışına düşüyor mu?
- CollectAPI anahtarı yokken servis uygulamayı düşürmeden devam ediyor mu?

## Özet

Bu çalışmada en kritik güvenlik risklerini kapattım: sırlar kaynak koddan çıkarıldı, auth challenge akışı düzeltildi, parola saklama modernleştirildi, OTP üretimi güvenli hale getirildi, manuel şema yönetimi migration’a taşındı ve piyasa API çağrıları kontrol altına alındı.

Kod derleniyor. Production’a geçmeden önce özellikle secret rotation ve refresh tokenların veritabanı tabanlı hale getirilmesi tamamlanmalıdır.
