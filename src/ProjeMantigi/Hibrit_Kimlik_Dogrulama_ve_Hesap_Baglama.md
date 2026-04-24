# 🛡️ Hibrit Kimlik Doğrulama ve Otomatik Hesap Bağlama Analizi

Bu rapor, YTD Akademi sistemindeki "Yerel Kayıt (Local Register)" ve "Google OAuth 2.0" giriş yöntemlerinin nasıl bir arada çalıştığını ve veritabanındaki `AuthProvider` değişim mantığını açıklar.

---

## 🏗️ 1. Kimlik Doğrulama Akışı

Sistem, kullanıcı deneyimini kesintisiz tutmak için **Hibrit (Hybrid)** bir yapı kullanır. Kullanıcı iki şekilde giriş yapabilir:
1.  **Yerel Giriş (Local):** E-posta ve şifre kombinasyonu ile (SHA256 Hash + Salt).
2.  **Sosyal Giriş (Google):** Google tarafından doğrulanan kimlik (OAuth 2.0).

---

## 🔗 2. Otomatik Hesap Bağlama (Account Linking) Mantığı

Kullanıcı önce e-posta ile kayıt olup (`Local`), daha sonra aynı e-posta ile Google üzerinden giriş yaparsa sistem şu adımları izler:

### ⚙️ Çalışma Prensibi (AccountController > GoogleResponse)
```csharp
// 1. Veritabanında e-posta ile kullanıcı taranır
var user = await _context.Kullanicilar.FirstOrDefaultAsync(u => u.Email == email);

// 2. Eğer kullanıcı varsa ve ExternalId (Google ID) boşsa:
else if (string.IsNullOrEmpty(user.ExternalId))
{
    user.ExternalId = externalId; // Google kimliği kaydedilir
    user.AuthProvider = "Google"; // Sağlayıcı güncellenir
    // Hesap artık "Bağlı Hesap" statüsündedir.
}
```

### ❓ Neden `AuthProvider` "Google" Olarak Güncelleniyor?
*   **Doğrulama Güveni:** Google ile giriş yapıldığında, e-posta adresi Google tarafından "doğrulanmış" kabul edilir.
*   **Esneklik:** Kullanıcıya "Artık bu hesaba Google ile de girebilirsin" onayı verilmiş olur.
*   **Mükerrer Kaydı Önleme:** Eğer sistem bu bağlamayı yapmasaydı, aynı e-posta adresi için iki farklı satır oluşur ve Dashboard'da veri tutarsızlığı (bakiye karmaşası vb.) yaşanırdı.

---

## 🛡️ 3. Şifre Güvenliği ve Erişim Durumu

**Soru:** `AuthProvider` sütunu "Google" olsa bile eski şifre çalışır mı?
**Cevap:** **Evet.** 

Sistemin "Login" (Giriş) mantığı sadece `Email` ve `PasswordHash` alanlarına bakar. `AuthProvider` sütunu sadece bir bilgilendirme etiketidir ve kullanıcının şifreli giriş yapmasını teknik olarak engellemez. Kullanıcı şu andan itibaren şu iki yöntemi de kullanabilir:
1.  Eski e-posta + Şifre kombinasyonu.
2.  Google ile Tek Tıkla Giriş.

---

## ✅ 4. Avantajlar

1.  **Hızlı Onboarding:** Kullanıcı şifresini unutsa bile Google ile anında hesabına erişebilir.
2.  **Veri Bütünlüğü:** Tek bir e-posta = Tek bir bakiye/profil.
3.  **Güvenlik:** Google 2FA (İki Faktörlü Doğrulama) kullanan kullanıcılar, sistemimize de dolaylı yoldan daha güvenli bir girişe sahip olur.

---

> [!NOTE]
> Bu mantık, modern "SaaS" (Software as a Service) platformlarında standart kabul edilen bir kullanıcı deneyimi (UX) tasarımıdır.

**Hazırlayan:** Antigravity (AI Architect)  
**Tarih:** 29 Mart 2026
