# YTD Akademi: Altyapı, Güvenlik ve Durum Yönetimi (State Management) Raporu

Bu rapor, YTD Akademi projesinin "Eğitim Odaklı" yapıdan "Finansal Simülasyon Odaklı" (Trade) yapıya geçişi sırasında uygulanan modern güvenlik standartlarını ve mimari kararları özetlemektedir.

---

## 1. Neden Local Storage ve Session Storage Boş Bırakıldı?

Geçmişte birçok uygulama, kullanıcıların giriş yaptıktan sonra aldıkları anahtarları (Örn: JWT Token) tarayıcının **Local Storage** veya **Session Storage** bölümlerinde saklıyordu. Ancak modern siber güvenlik standartlarında bu bir zaafiyet olarak kabul edilir.

*   **XSS (Cross-Site Scripting) Tehlikesi:** Local Storage ve Session Storage, tarayıcıdaki JavaScript kodları tarafından okunabilir ve yazılabilir alanlardır. Eğer siteye dışarıdan zararlı bir JavaScript kodu sızarsa, kullanıcının Local Storage'ındaki oturum anahtarını anında kopyalayabilir ve hesabı ele geçirebilir.
*   **Bizim Kararımız:** Finansal bir simülasyon yazdığımız için güvenliği en üst düzeye çıkardık. Kullanıcının oturum bilgilerini JavaScript'in okuyamayacağı bir alana taşıdık ve bu iki depolama alanını şimdilik **bilerek boş bıraktık**. (İleride sadece "Karanlık/Aydınlık Tema" gibi önemsiz görsel ayarları kaydetmek için kullanılacaklar).

---

## 2. Neden "HTTP-Only Cookie" Sistemine Geçtik?

Local Storage'ın güvenlik zafiyetini kapatmak için Microsoft ASP.NET Core'un yerleşik **HTTP-Only Cookie (Şifreli Çerez)** mimarisini devreye aldık.

*   **Kırılamaz ve Okunamaz:** HTTP-Only bayrağına sahip bir çerez, tarayıcıdaki hiçbir JavaScript (veya eklenti) tarafından okunamaz. Anahtar sadece arka planda, tarayıcıdan sunucuya giden ağ isteklerinin içine otomatik olarak gömülür.
*   **Şifreleme:** Çerezin içi (Kullanıcı Adı, ID vs.) sunucunun gizli anahtarı ile şifrelenmiştir. Kullanıcı veya bir başkası bu çerezin içeriğini değiştirmeye çalışırsa, sunucu bunu anında reddeder.

---

## 3. Veri Dağılımı: Çerez (Cookie) ve Veritabanı (DB) Ayrımı

Performansı artırmak ve sunucuyu gereksiz yormamak için "Neyi nerede tutmalıyız?" kuralını aşağıdaki gibi uyguladık:

### 🍪 Sadece Çerezde (Cookie) Tutulanlar (Geçici Kimlik Kartı)
Bu veriler her sayfa yenilendiğinde sunucuya hızlıca kimlik kanıtlamak ve arayüzü çizmek için kullanılır. **Asla bakiye veya değişen veriler buraya konulmaz.**
*   **`UserId` (Guid):** Veritabanında hızlı arama (Index) yapabilmek için.
*   **`Email`:** Kullanıcının iletişim ve eşleştirme adresi.
*   **`FullName`:** Sayfanın sağ üst köşesinde "Hoş Geldin Atakan" yazabilmek için veritabanını yormamak adına çerezde taşınır.
*   **`Role`:** ("User" / "Admin") Sayfalara giriş yetkisi kontrolü için.

### 🗄️ Veritabanında (SQL Server) Tutulanlar (Source of Truth)
Değişken, kritik ve finansal veriler **sadece veritabanında** yaşar. Çerezden okunmaz.
*   **`SimulationBalance` (100.000 TL):** Kullanıcı hisse aldığında/sattığında anında değişeceği için her zaman canlı olarak veritabanından çekilir.
*   **Kullanıcı Şifreleri (Hashlenmiş):** Asla tarayıcıya gönderilmez.
*   **Portföy ve İşlem Geçmişi:** Simülasyonun kalbi olan hisse envanteri.
*   **Hesap Geçerliliği:** Hesabın aktif/banlı olma durumu.

*(Geriye Dönük Uyumluluk Yaması: Sistem, eski cookie'ye sahip olan bir kullanıcı geldiğinde onu zorla dışarı atmamak için, önce Cookie'de UserId arar, bulamazsa Email ile veritabanından güvenli eşleşme yapar. Yeni girişlerde ise doğrudan hızlı UserId sistemine geçer.)*

---

## 4. Bugün Yapılan Diğer Geliştirmeler (Sistem Temizliği)

Eğitim odaklı platformdan Borsa Simülasyonu odaklı platforma geçiş için bugün büyük çaplı bir kod temizliği ve veritabanı "detoksu" yapılmıştır:

1.  **Gereksiz Tablolar Yok Edildi:**
    *   Eğitim sisteminden kalan ilerleme verileri (`CompletedTrainingsCount`).
    *   Gereksiz takvim yükleri (`EkonomikTakvimEtkinlikleri`).
    *   İşlevini yitirmiş giriş logları (`SecurityLog`).
    *   JWT sisteminin kalıntıları olan karmaşık token tabloları (`UserRefreshTokens`).
2.  **JWT Altyapısı Söküldü:** Karmaşık ve yavaş olan, ayrıca finansal güvenliğe uymayan Token üretme ve yenileme algoritması tamamen sökülüp, yerine yukarıda bahsedilen Modern Cookie mimarisi entegre edildi.
3.  **Başlangıç Bakiyesi Tanımlandı:** Simülasyon gereği sisteme yeni kayıt olan ve önceden kayıt olmuş herkese varsayılan **100.000 TL** bakiye tanımlaması yapıldı.
4.  **EF Core & SQL Senkronizasyonu:** Kod silme işlemlerinden sonra patlayan Entity Framework yapısı, mevcut kullanıcıların hiçbir verisi silinmeden, manuel SQL müdahaleleri ile `InitialCreate` snapshot'ı alınarak tamamen pürüzsüz ve hatasız bir şekilde senkronize edildi.

**Sonuç:** Proje, sırtındaki tüm eğitim/akademi yüklerinden ve gereksiz güvenlik kodlarından kurtulmuş; tamamen hisse senedi alım-satımına (Trade Engine) odaklanmaya hazır, yüksek performanslı ve güvenli bir altyapıya kavuşmuştur.

---

## 5. Yapay Zeka (AI) ve Veri Hattı (Data Pipeline) Mimarisi

Kullanıcıların sanal bakiyeleriyle işlem yaparken piyasa hissini anlamaları için sisteme entegre edilen "Piyasa Duyarlılığı Yapay Zekası", manuel veya statik veriler yerine tamamen **dinamik, otonom ve gerçek zamanlı** bir mimari üzerine kurgulanmış ve **başarıyla kodlanarak sisteme entegre edilmiştir**.

1.  **Dinamik Veri Kaynağı (Yahoo Finance):** Makine öğrenmesi algoritmasına (ML.NET) dışarıdan elle CSV yüklemek veya sahte veri vermek yerine, C# içerisinden doğrudan Yahoo Finance (`XU100.IS`) uç noktasına bağlanan bir veri hattı inşa edilmiştir.
2.  **10 Yıllık Tarihsel Derinlik:** Makine öğrenmesi modelinin piyasa döngülerini (boğa piyasaları, ayı piyasaları, ani ekonomik krizler) doğru kavrayabilmesi için, veri çekme algoritmasındaki zaman ufku **10 yıla** çıkartılmıştır (`AddYears(-10)`). Bu sayede model 2016'dan günümüze yaklaşık ~2500 günlük OHLCV (Açılış/Kapanış) verisini sentezleyebilmektedir.
3.  **Otonom "Retrain" (Kendi Kendine Eğitim) Mekanizması:** Arka planda sürekli çalışan `PiyasaVeriGuncelleyici` servisi, her gün piyasa açılış (11:00) ve kapanışında (18:00) uyanır. Projedeki eski AI modeli bilerek imha edilmiştir. Servis, modelin eksikliğini algıladığı ilk anda internete çıkar, son 10 yıllık en taze veriyi saniyeler içinde çeker ve makine öğrenmesi modelini bu yeni verilerle **sıfırdan kendi kendine eğitir**.
4.  **Uygulama Durumu (Tamamlandı):** Bu sistem sadece plan veya fikir aşamasında kalmamış, projedeki `PiyasaDuyarliligiAIServisi.cs` dosyasına birebir işlenmiş, test edilmiş ve arka planda aktif olarak çalışmaya bırakılmıştır. Artık Trade ekranına geçtiğimizde yapay zekanın sağladığı "Coşku/Panik" tahminleri bu 10 yıllık gerçek Borsa İstanbul verilerine dayalı olacaktır.
