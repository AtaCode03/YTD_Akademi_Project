# 🔐 YTD Akademi - Kimliklendirme ve Yetkilendirme Stratejisi

Bu rapor, platformun güvenliğini sağlayan kimlik doğrulama (Authentication) ve yetkilendirme (Authorization) mekanizmalarını ve gelecek vizyonunu belgeler.

---

## ✅ Bölüm 1: Şu Ana Kadar Yapılanlar (Mevcut Durum)

### 1. Hibrit Kimlik Doğrulama (Hybrid Auth)
*   **Yerel Kayıt (Local Auth):** Kullanıcı adı/şifre tabanlı kayıt sistemi. Şifreler SHA256 + Salt algoritması ile güvenli hale getirilmiştir.
*   **Google OAuth 2.0:** Google ile tek tıkla giriş ve kayıt entegrasyonu tamamlandı. Mevcut hesaplarla Google hesaplarını bağlayan (Account Linking) akıllı kontrol mekanizması eklendi.

### 2. Akıllı OTP ve Ön-Onay Mantığı (Pre-Verification)
*   Hesaplar veritabanına doğrudan yazılmadan önce e-posta doğrulaması (`IMemoryCache` üzerinden 5 dakika) zorunlu tutulmuştur. Bu sayede "Ghost Account" (gereksiz/geçersiz kayıtlar) sorunu kökten çözülmüştür.

### 3. Oturum Yönetimi (Session Management)
*   **Cookie Authentication:** Tarayıcı tabanlı oturum yönetimi için `Microsoft.AspNetCore.Authentication.Cookies` kullanılmıştır.
*   Sistem, kullanıcıyı e-posta adresi üzerinden tanır ve Dashboard/Terminal erişimini bu çerez (Cookie) üzerinden yönetir.

### 4. Güvenlik Denetimi (Security Logging)
*   Her başarılı/başarısız giriş, kayıt talebi ve hesap bağlama işlemi `SecurityLog` tablosuna IP adresi ve User-Agent bilgileriyle kaydedilir.

---

## 🛠️ Bölüm 2: Neler Yapılabilir? (Gelecek Vizyonu - JWT Derin Bakış)

### 🚀 1. JWT (JSON Web Token) Entegrasyonu
Mevcut Cookie tabanlı sistemden JWT mimarisine geçiş, platformun bir "Terminal" (API-driven app) olarak büyümesi için en kritik adımdır.

#### ❓ JWT Olmadan Neler Olur? (Zorluklar)
*   **Bağımlılık (Stateful):** Sunucunun her istekte kullanıcıyı tanıması için oturum çerezlerini sürekli kontrol etmesi gerekir. Bu, sunucu üzerinde ek bir hafıza yükü oluşturur.
*   **Ölçeklenebilirlik Engeli:** Uygulama birden fazla sunucuya (Load balancer) çıktığında, çerezler her sunucuda aynı şekilde çalışmayabilir (Sticky Session veya paylaşımlı Redis ihtiyacı).
*   **Platform Kısıtlılığı:** Mevcut çerez yapısı tarayıcılar için uygundur; ancak projenin ileride mobil uygulama veya otomatik "Trading Bot" API'ları geliştirmesini zorlaştırır.
*   **CSRF Riski:** Çerez tabanlı sistemlerde Cross-Site Request Forgery saldırılarına karşı ek korumalar gerekir.

#### 🔑 2. Refresh Token Mekanizması
JWT'nin tek başına dezavantajı olan "oturum bitince hemen atma" sorununu çözmek için `Refresh Token` yapısı kullanılacaktır.

*   **Nasıl Çalışır?** Kullanıcı giriş yaptığında kısa süreli bir `Access Token` (60 dk) ve uzun süreli bir `Refresh Token` (7 gün) alır. Access Token bittiğinde, kullanıcı fark etmeden arka planda Refresh Token ile yeni bir erişim anahtarı istenir.
*   **Güvenlik:** Refresh Token veritabanında saklanır. Eğer bir şüpheli durum oluşursa (hırsızlık vb.), sunucu taraflı bu token iptal edilip kullanıcının oturumu anında sonlandırılabilir.
*   **Kesintisiz Deneyim:** Kullanıcı her saat başı şifre girmek zorunda kalmaz, terminal akışı bozulmaz.

### 🍪 3. Kalıcı Oturumlar (Remember Me)
Kullanıcının her seferinde giriş yapmaması için `IsPersistent = true` seçeneği ile 30 günlük "Beni Hatırla" çerezleri devreye alınabilir.

---

## 🛠️ Bölüm 3: Uygulama Detayları (JWT Implementasyonu)

Platformun kimlik doğrulama altyapısı, modern bir hibrit mimariye kavuşturulmuştur. İşte adım adım yapılan teknik geliştirmeler:

### 1. Kütüphane ve Bağımlılıklar
*   `.NET 9` uyumlu `Microsoft.AspNetCore.Authentication.JwtBearer` kütüphanesi projeye dahil edildi.
*   Token üretimi için gereken `System.IdentityModel.Tokens.Jwt` altyapısı kuruldu.

### 2. Veri Modeli ve Veritabanı Entegrasyonu
*   **`UserRefreshToken` Modeli:** Veritabanındaki `UserRefreshTokens` tablosuyla haberleşen C# sınıfı oluşturuldu.
*   **`KullaniciGiris` İlişkisi:** Bir kullanıcının birden fazla cihazdan (Web, Mobil, Bot) giriş yapabilmesi için `1:N` (Birden Çok) ilişki tanımlandı.
*   **`ApplicationDbContext`:** Yeni tablo sistemin merkezine (DbSet) eklendi.

### 3. Kimlik Doğrulama Servisi (`JwtService.cs`)
*   **Kısa Süreli Access Token (60 dk):** Kullanıcının ID, Email ve Rol bilgilerini içeren, sahtesi üretilemez (HMAC-SHA256) anahtarlar üreten servis yazıldı.
*   **Kriptografik Refresh Token:** `RandomNumberGenerator` kullanılarak tahmin edilemez ve benzersiz yenileme anahtarları üretilmesi sağlandı.

### 4. Sistem Yapılandırması (`Program.cs`)
*   **Hybrid Auth Altyapısı:** Uygulamanın hem mevcut MVC arayüzleri için **Cookie**, hem de yeni Terminal API'ları için **JWT Bearer** doğrulaması yapabilmesi sağlandı.
*   **Doğrulama Parametreleri:** Sunucunun sadece kendi ürettiği ve süresi geçmemiş (Lifetime Validation) tokenları kabul etmesi için katı güvenlik kuralları (ValidationParameters) tanımlandı.

### 5. API Uç Noktaları (`AccountController.cs`)
*   **Gelişmiş Login:** Başarılı girişte artık sadece yönlendirme değil, `accessToken` ve `refreshToken` nesneleri JSON olarak dönülüyor.
*   **Refresh Token Endpoint (`/api/account/refresh-token`):** Frontend'in kullanıcıyı logout etmeden arka planda yeni token almasını sağlayan yeni bir API servisi devreye alındı.

---

## 🛠️ Bölüm 4: Frontend Entegrasyonu ve Terminal Koruması

Sunucu tarafında kurulan JWT mimarisi, kullanıcı arayüzüne (Frontend) entegre edilerek "Terminal Koruma" kalkanı devreye alınmıştır.

### 1. Token Kalıcılığı (JWT Persistence)
*   **`localStorage` Yönetimi:** Başarılı giriş (`Login`) sonrası sunucudan dönen `accessToken` ve `refreshToken` değerleri tarayıcının yerel hafızasına (Local Storage) kaydedilir.
*   Bu anahtarlar, terminal içindeki tüm API çağrılarında (Alım-satım, veri çekme vb.) kimlik kanıtı olarak kullanılacaktır.

### 2. Terminal Güvenlik Muhafızı (JWT Guard)
*   **Sayfa Öncesi Kontrol:** `Dashboard/Index` sayfasının `<head>` bölümüne eklenen özel bir script, sayfa içeriği yüklenmeden önce JWT kontrolü yapar.
*   **Oturum Yenileme (Silent Refresh):** Eğer `accessToken` eksik veya süresi dolmuşsa; script otomatik olarak arka planda `refreshToken` ile sunucuya gider ve kullanıcıyı sistemden düşürmeden yeni bir anahtar alır.
*   **Kritik Engelleme:** Geçerli bir anahtar (Token) bulunamazsa, kullanıcıya uyarı gösterilir ve anında Giriş ekranına yönlendirilir.

### 3. Güvenli Çıkış (Logout)
*   Frontend tarafında yapılan "Çıkış Yap" işlemiyle birlikte hem sunucu tarafındaki Cookie hem de tarayıcıdaki tüm JWT anahtarları imha edilir. Bu, oturumun her iki kanaldan da tamamen temizlenmesini sağlar.

### 4. Hibrit Kimlik Köprüsü (Google Login Desteği)
Google gibi üçüncü taraf sağlayıcılar üzerinden yapılan girişlerde (Redirect-based) `localStorage` değerlerine doğrudan erişilemediği için sisteme bir "Köprü" mekanizması eklenmiştir:

*   **`get-token-from-session` Endpoint:** Eğer kullanıcı Google ile giriş yapıp Dashboard'a ulaştığında henüz bir JWT'si yoksa ama sunucuda aktif bir "Çerez (Session Cookie)" oturumu varsa; bu servis üzerinden kullanıcıya o anki kimliği için yeni dijital anahtarlar (JWT + Refresh Token) istenir.
*   **Akıllı Guard:** Dashboard'daki koruma scripti, artık sadece "hata" vermez; önce bu köprü üzerinden anahtar almayı dener. Bu sayede Google Login kullanıcıları sisteme kesintisiz bir deneyimle dahil edilir.

---

## 🏁 Sonuç
YTD Akademi, artık hem sunucu seviyesinde hem de istemci (Browser) seviyesinde korunan, kesintisiz ve güvenli bir terminal altyapısına sahiptir. Bu mimari, projenin büyüdüğünde mobil uygulamalar ve API entegrasyonlarıyla %100 uyumlu çalışmasını garanti eder.
