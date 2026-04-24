# 📋 YTD Akademi - Test Senaryoları ve Adımları

Bu belge, kimlik doğrulama ve oturum yönetimi süreçlerinin test edilmesi için hazırlanan resmi test planıdır.

| ID | Kategori | Senaryo | Test Adımları | Beklenen Sonuç | Öncelik |
|---|---|---|---|---|---|
| **1** | Kayıt | Yeni Kullanıcı Kaydı | 1. Ana sayfada 'Hemen Başla' butonuna bas.<br/>2. Kayıt formunu doldur (Ad, E-posta, Şifre).<br/>3. KVKK onayı ver ve 'Hesap Oluştur'a bas. | E-posta doğrulama modalı açılmalı ve OTP kodu gitmeli. | **Kritik** |
| **2** | Doğrulama | E-posta Doğrulama (OTP) | 1. E-postaya gelen 6 haneli kodu gir.<br/>2. 'Doğrula ve Başla' butonuna bas. | Doğrulama başarılı uyarısı alınmalı ve Login penceresine geçmeli. | **Kritik** |
| **3** | Giriş | Başarılı Giriş | 1. E-posta ve şifrenle giriş yap.<br/>2. 'Beni Hatırla'yı işaretleme.<br/>3. 'Giriş Yap'a bas. | Dashboard sayfasına yönlendirilmeli, veriler doğru yüklenmeli. | **Kritik** |
| **4** | Oturum | Beni Hatırla (Persistent) | 1. 'Beni Hatırla' işaretli şekilde giriş yap.<br/>2. Tarayıcıyı tamamen kapat.<br/>3. Tarayıcıyı aç ve adrese git. | Login sormadan direkt Dashboard'a yönlendirilmeli. | **Kritik** |
| **5** | Çıkış | Güvenli Çıkış | 1. Dashboard'da 'Çıkış Yap'a tıkla.<br/>2. Tarayıcıyı kapat/aç ve ana sayfaya git. | Ana sayfada kalınmalı, otomatik yönlendirme yapmamalı. | **Kritik** |
| **6** | Giriş | Google OAuth Giriş | 1. Giriş penceresinde 'Google ile Devam Et'e bas.<br/>2. Google hesabını seç. | Sisteme başarıyla giriş yapmalı ve Dashboard'a gitmeli. | **Normal** |
| **7** | Güvenlik | Şifre Kriterleri | 1. Kayıt olurken zayıf bir şifre gir (örn: 12345).<br/>2. Kaydet'e bas. | 'En az 8 karakter, büyük harf, sembol...' uyarısı vermeli. | **Normal** |
| **8** | Güvenlik | OTP Süre Aşımı | 1. Kayıt olduktan sonra 3 dakika bekle.<br/>2. Kodu girip doğrula. | 'Kodun süresi doldu' uyarısı alınmalı. | **Düşük** |

---
**Not:** Bu test planı, projenin en kararlı (stable) haline göre hazırlanmıştır.
