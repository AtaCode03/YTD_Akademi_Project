# 🔒 Oturum Yönetimi: Güvenli Çıkış vs. Tarayıcı Kapatma Analizi

Bu rapor, YTD Akademi platformundaki iki farklı oturum sonlandırma senaryosunun (Güvenli Çıkış ve Tarayıcı Kapatma) teknik farklarını ve güvenlik etkilerini açıklar.

---

## 🏗️ 1. Senaryo: Güvenli Çıkış (Logout İşlemi)
Kullanıcı Dashboard içindeki "Çıkış Yap" butonuna tıkladığında gerçekleşen işlemler dizisidir.

### Teknik Olarak Ne Olur?
1.  **LocalStorage Temizliği:** Tarayıcıdaki `accessToken` ve `refreshToken` anında silinir.
2.  **Cookie İmhası:** Sunucuya gönderilen taleple `AuthCookie` (Oturum Çerezi) geçersiz kılınır.
3.  **Yönlendirme:** Kullanıcı ana sayfaya atılır ve yetkisi tamamen sıfırlanır.

### Sonuç ve Güvenlik:
*   **Tam Güvenlik:** Kullanıcı bilgisayar başından kalktığında başka biri aynı tarayıcıyı açsa bile terminale erişemez.
*   **Profesyonel Standart:** Finansal bir terminalde (Trading platformu) yapılması gereken en doğru ve güvenli yöntem budur.

---

## 🚪 2. Senaryo: Tarayıcıyı Direkt Kapatma
Kullanıcı çıkış yapmadan sekmeyi veya tarayıcıyı kapattığında ne olduğu, konfigürasyona göre değişir.

### Teknik Olarak Ne Olur? (Mevcut Durum)
1.  **Cookie (Çerez):** Eğer "Beni Hatırla" seçilmediyse, ASP.NET Core varsayılan olarak tarayıcı kapandığında bu çerezi siler.
2.  **JWT (LocalStorage):** **BU ÇOK ÖNEMLİ!** Tarayıcıyı kapatmak `localStorage` içindeki verileri **SİLMEZ**. Yani JWT anahtarların tarayıcı hafızasında kalmaya devam eder.

### Sonuç ve Risk Analizi:
*   **Yarım Korumalı:** Tarayıcı tekrar açıldığında kullanıcı `/Dashboard` (MVC) sayfasına gitmeye çalışırsa sunucu çerez silindiği için onu Giriş sayfasına yönlendirir.
*   **Risk Noktası:** Eğer bir saldırgan `localStorage` hafızasına erişebilecek bir yöntem bulursa (XSS vb.), tarayıcı kapalı olsa bile o anahtar hala oradadır.

---

## 📊 Karşılaştırma Tablosu

| Özellik | Güvenli Çıkış (Logout) | Tarayıcı Kapatma |
| :--- | :--- | :--- |
| **LocalStorage (JWT)** | ✅ Anında Silinir | ❌ Silinmez (Hafızada Kalır) |
| **Session Cookie** | ✅ Anında Silinir | ✅ Genellikle Silinir |
| **Tekrar Giriş** | Tekrar Şifre/Google İster | Çerez silindiyse tekrar ister |
| **Güvenlik Derecesi** | 🟢 Maksimum Güvenlik | 🟡 Orta Seviye Güvenlik |

---

## 🛠️ Gelecek İyileştirme (Öneri)
Oturum yönetimini daha da profesyonelleştirmek için şu adımlar atılabilir:
1.  **SessionStorage:** Eğer JWT'lerin tarayıcı kapandığında silinmesini istiyorsak, verileri `localStorage` yerine `sessionStorage` içinde tutabiliriz. (Bunu yaparsak tarayıcı kapandığında terminal anahtarları %100 silinir).
2.  **Automatic Revocation:** Logout sırasında veritabanındaki `UserRefreshToken` kaydını `IsRevoked=1` olarak işaretlemek. (Şu an logout sadece istemci tarafını temizliyor).

---

## 📱 Bölüm 3: Çoklu Refresh Token (Multi-Device) Mantığı

Veritabanında aynı kullanıcı (`UserId`) için birden fazla Refresh Token kaydı bulunması normaldir ve profesyonel bir çoklu cihaz desteğinin kanıtıdır.

### Neden Aynı Kullanıcıda Birden Fazla Kayıt Var?
1.  **Çoklu Cihaz Desteği:** Kullanıcı aynı anda hem dizüstü bilgisayarından, hem tabletinden hem de telefonundan giriş yaptığında her cihaz için ayrı bir "Yenileme Anahtarı" (Refresh Token) üretilir.
2.  **Bağımsız Oturumlar:** Bir cihazdaki oturumun süresi dolduğunda veya o cihazdan çıkış yapıldığında diğer cihazlardaki oturumlar bundan etkilenmez.
3.  **Oturum Yenileme Geçmişi:** Kullanıcı her yeni `accessToken` talebinde bulunduğunda (veya Google ile her yeni `Bridge` kurduğunda) sisteme yeni bir güvenlik anahtarı eklenir.

### Güvenlik Faydaları:
*   **Seçici İptal:** Şüpheli bir durumda (örneğin telefonun çalınması), sadece o cihaza ait `Token` veritabanından silinerek diğer cihazların erişimi korunabilir.
*   **İzlenebilirlik:** Hangi terminal anahtarının ne zaman üretildiği (`CreatedAt`) ve ne zaman biteceği (`ExpiresAt`) her cihaz bazında takip edilebilir.

---

## 🏁 Sonuç
Mevcut mimaride **Güvenli Çıkış** yapmak, tüm terminal anahtarlarını hem hafızadan hem de oturumdan temizlediği için tek güvenli yoldur. Tarayıcıyı sadece kapatmak, anahtarların tarayıcı hafızasında uyumasına neden olur. Çoklu token yapısı ise ytd-akademi'ye modern bir "Multi-Device" (Çoklu Cihaz) deneyimi kazandırır.
