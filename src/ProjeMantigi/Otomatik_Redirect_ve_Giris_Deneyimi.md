# 🔄 Otomatik Giriş ve Token Analizi Raporu

Bu rapor, kullanıcıların ana sayfada neden her seferinde giriş yapmak zorunda kalmadıklarını (Otomatik Yönlendirme) ve tarayıcıda gördükleri anahtar (Token) farklılıklarını açıklar.

---

## 🏗️ 1. Otomatik Yönlendirme (Sunucu Seviyesinde)

Kullanıcı siteye girdiğinde ana sayfayı (Landing Page) görmeden direkt terminale (Dashboard) ulaşmasını sağlayan mekanizmadır.

### Nasıl Çalışır?
1.  **Sunucu Kontrolü:** Kullanıcı ana sayfaya (`/`) istek attığında, sunucu (`HomeController`) kullanıcın bir "Oturum Çerezi" olup olmadığına bakar.
2.  **Beni Hatırla (Persistent Cookie):** Eğer kullanıcı giriş yaparken "Beni Hatırla" seçeneğini işaretlediyse, bu çerez 30 gün boyunca tarayıcıda kalır.
3.  **Hızlı Yönlendirme:** Sunucu aktif bir oturum bulursa, henüz sayfa yüklenmeden kullanıcıyı direkt `/Dashboard`'a yönlendirir. Bu yöntem Javascript tabanlı yönlendirmelerden çok daha hızlıdır ve "ekran kırpışması" yapmaz.

### Avantajı:
*   **Maksimum Stabilite:** Javascript devre dışı olsa bile çalışır ve "Sonsuz Döngü" riskini ortadan kaldırır.
*   **Hız:** Gereksiz sayfa yüklemelerini ve "Giriş Yap" butonunun bir anlık görünmesini engeller.

---

## 🔑 2. Token Türleri ve Aralarındaki Farklar

Tarayıcıdaki `Application -> Local Storage` kısmında görülen iki anahtarın (anahtar ve bilet) neden farklı göründüğünün teknik açıklamasıdır.

### A. Access Token (`eyJ...` ile başlayan)
*   **Format:** JWT (JSON Web Token).
*   **İçerik:** Bu bir "akıllı pakettir". İçinde kullanıcının adı, e-postası, yetki süresi ve bu verilerin değişmediğini kanıtlayan bir imza bulunur. 
*   **Neden `eyJ`?** JWT standart olarak base64 ile kodlanır ve başlığı her zaman bu harflerle başlar.
*   **Amacı:** Her saniye veri alırken sunucuya "Ben buyum ve bu yetkiye sahibim" demek için kullanılır.

### B. Refresh Token (`VWD...` vb. gibi görünen)
*   **Format:** Opaque (Opak - Rastgele String).
*   **İçerik:** Bu sadece bir "bilet numarasıdır". İçinde kullanıcı verisi tutmaz; sadece sunucudaki havuzda bir karşılığı vardır.
*   **Neden Farklı?** Güvenlik için. Eğer biri anahtarı (Access Token) çalarsa sadece 60 dakika kullanabilir. Yeni anahtar almak için bu özel bilete (Refresh Token) ihtiyacı vardır ve bu bilet sadece bir kez yeni bir anahtar üretmek için kullanılır.

---

## 📂 3. Veritabanı ile Eşleşme Notu
Veritabanındaki `UserRefreshTokens` tablosunda gördüğümüz 2 kayıt olması, her yeni "giriş denemesi" veya "cihaz" için yeni bir bilet üretildiğini gösterir. Bu bir hata değil, **mükerrer oturum desteği** özelliğidir.

---

## 🏁 Sonuç
Artık YTD Akademi, kullanıcı dostu bir "Otomatik Giriş" mekanizmasına ve profesyonel "Çift Katmanlı Token" güvenliğine sahiptir. Bu yapı, hem kullanıcıyı yormaz hem de en üst düzey finansal güvenliği sağlar.
