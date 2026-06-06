# Hisseler Fiyat Güncelleme ve Sistem Tasarımı

Tarih: 26 Nisan 2026  
Kapsam: `Hisseler` sayfası, fiyat güncelleme akışı, portföy/işlem kalıcılığı ve BIST100 kaynak tasarımı.

## Kısa Özet

`Hisseler` sayfasını web uygulamasının dashboard düzenine uygun hale getirirken kullanıcıya ait işlemleri tarayıcıda değil veritabanında saklayacak şekilde tasarladım. Bunun nedeni alış/satış, bakiye, portföy ve işlem geçmişinin kullanıcıya bağlı kalıcı finansal simülasyon verisi olmasıdır.

Fiyat tarafında mevcut kodun önemli bir sınırı var: uygulama şu anda tüm BIST100 hisseleri için ayrı bir canlı fiyat tablosu tutmuyor. `PiyasaVeriGuncelleyici` arka plan servisi `PiyasaOzetleri` ve `MarketMovers` tablolarını güncelliyor; `MarketMovers` ise tam hisse evreni değil, en çok yükselen/düşen kısa listedir. `Hisseler` sayfası bu veride sembol bulursa güncel fiyatı kullanıyor, bulamazsa controller içindeki seed/fallback fiyatlara dönüyor.

Verdiğin Uzmanpara sayfası bu eksik parçayı tamamlamak için iyi bir BIST100 evreni ve fiyat kaynağı adayıdır:

Kaynak: https://uzmanpara.milliyet.com.tr/canli-borsa/bist-100-hisseleri/  
Sayfa yapısı: BIST100 satırlarında `Menkul`, `Fiyat`, `%`, `Zaman` alanları bulunuyor.

## Mevcut Kodda Fiyat Güncelleme Nasıl Çalışıyor?

### 1. Servis Uygulama Açılırken Kaydediliyor

Dosya: `Program.cs`

```csharp
builder.Services.AddHostedService<PiyasaVeriGuncelleyici>();
builder.Services.AddHostedService<Bist100HistoricalDataHostedService>();
```

Ne yapıyor?  
ASP.NET Core uygulaması ayağa kalkınca iki arka plan servisini başlatıyor.

Neden?  
Piyasa verisini kullanıcı sayfa açtığı anda çekmek yerine, arka planda hazırlayıp veritabanından hızlı okumak daha güvenli ve daha performanslıdır.

### 2. Piyasa Özeti Seed Ediliyor

Dosya: `Services/PiyasaVeriGuncelleyici.cs`  
Metot: `SeedVerileriniKontrolEtAsync`

Ne yapıyor?  
`PiyasaOzetleri` boşsa BIST100, USDTRY, EURTRY ve ALTIN için başlangıç kayıtları oluşturuyor.

Neden?  
İlk kurulumda dashboard boş görünmesin diye güvenli fallback veri sağlıyor.

Sınır:  
Bu seed veriler gerçek zamanlı veri değildir. Sadece ilk çalışma ve kaynak hatası durumunda boş ekranı engellemek için vardır.

### 3. Güncelleme Döngüsü 15 Dakikada Bir Kontrol Ediyor

Dosya: `Services/PiyasaVeriGuncelleyici.cs`  
Alan: `_guncellemeAraligi = TimeSpan.FromMinutes(15)`

Ne yapıyor?  
Servis her 15 dakikada bir “güncelleme zamanı geldi mi?” diye kontrol ediyor.

Neden?  
Sürekli istek atmak yerine kontrollü aralıklarla denetim yapmak kaynakları korur.

Önemli not:  
Kod seans açıkken 15 dakikalık aralığı takip ediyor. Son başarılı veri güncellemesi 15 dakikadan daha yeniyse aynı aralık tekrar yazılmıyor.

### 4. Piyasa Günü ve Seans Kontrolü Yapılıyor

Dosya: `Services/PiyasaVeriGuncelleyici.cs`  
Metotlar: `IsBistTradingDay`, `GetDueMarketDataSlotAsync`

Ne yapıyor?  
Hafta sonu işlem yapılmıyor. Hafta içi Türkiye saatine göre:

- Saat 10:00 dahil: seans açık
- Saat 18:00 ve sonrası: seans kapalı
- Seans açıkken fiyatlar 15 dakikada bir yenilenir

Neden?  
BIST verisini piyasanın açık olduğu saatlerde almak ve aynı 15 dakikalık aralığı tekrar tekrar yazmamak için.

Sınır:  
Bu yaklaşım milisaniyelik canlı fiyat akışı değildir; 15 dakika gecikmeli/periodik simülasyon fiyat akışıdır.

### 5. Döviz ve Altın Truncgil Kaynağından Alınıyor

Dosya: `Services/PiyasaVeriGuncelleyici.cs`  
Kaynak: `https://finans.truncgil.com/v3/today.json`

Ne yapıyor?  
USD, EUR ve gram altın verisini JSON olarak çekiyor. Türkçe sayı formatını `tr-TR` kültürüyle parse ediyor.

Neden?  
Bu veriler dashboard özet kartlarında kullanılıyor. JSON kaynak parse etmek HTML kazımaya göre daha stabil olduğu için burada tercih edilmiş.

### 6. BIST100 Endeksi Yahoo Finance Üzerinden Alınıyor

Dosya: `Services/PiyasaVeriGuncelleyici.cs`  
Metot: `YahooChartOkuAsync`  
Sembol: `XU100.IS`

Ne yapıyor?  
Yahoo Finance chart endpointinden BIST100 endeks fiyatını alıyor.

Neden?  
BIST100 endeksi dashboard ve AI duyarlılık tarafında ana piyasa göstergesi olarak kullanılıyor.

Nasıl hesaplıyor?  
Endpointten güncel fiyat ve önceki kapanış okunuyor:

```text
değişim = güncel fiyat - önceki kapanış
yüzde değişim = değişim / önceki kapanış * 100
```

Neden bu hesap?  
Fiyat kaynağı her zaman yüzde değişimi doğrudan güvenilir formatta vermeyebilir. Güncel fiyat ve önceki kapanıştan hesaplamak daha kontrol edilebilir.

### 7. Hisse Verileri İçin CollectAPI Deneniyor

Dosya: `Services/PiyasaVeriGuncelleyici.cs`  
Kaynak: `https://api.collectapi.com/economy/hisseSenedi`

Ne yapıyor?  
Eğer `CollectApi:ApiKey` tanımlıysa CollectAPI üzerinden hisse listesi çekiliyor.

Neden?  
API anahtarı varsa yapılandırılmış JSON veri kaynağı HTML kazımaya göre daha temizdir.

Sınır:  
API anahtarı yoksa bu yol çalışmaz ve sistem Yahoo fallback yoluna döner.

### 8. Hisse Evreni Şu Anda Kod İçinde Sabit

Dosya: `Services/PiyasaVeriGuncelleyici.cs`  
Alan: `YahooBistMoverSymbols`

Ne yapıyor?  
Yahoo fallback için takip edilecek hisse sembolleri kod içinde sabit dizi olarak tutuluyor.

Neden?  
İlk çalışan sürümde dış kaynak bağımlılığını azaltmak ve hızlı fiyat denemesi yapmak için basit bir yaklaşım.

Sınır:  
Bu liste tüm BIST100 değildir ve zamanla BIST100 kompozisyonu değişebilir. Verdiğin Uzmanpara sayfası bu noktada kullanılmalı.

### 9. Fiyatlar Filtreleniyor

Dosya: `Services/PiyasaVeriGuncelleyici.cs`  
Metot: `IsPlausibleBistDailyChange`

Ne yapıyor?  
Günlük değişim mutlak değeri `%10` üzerinde olan kayıtlar eleniyor.

Neden?  
Hatalı kaynak verisi, yanlış parse veya anlık uç değerler dashboard’u bozmasın diye güvenlik filtresi var.

Sınır:  
BIST’te tavan/taban hareketleri olabilir. Bu filtre pratik güvenlik sağlar ama gerçek piyasa koşullarında bazı geçerli uç hareketleri de eleyebilir.

### 10. Sadece En Çok Yükselen/Düşenler Yazılıyor

Dosya: `Services/PiyasaVeriGuncelleyici.cs`  
Tablo: `MarketMovers`

Ne yapıyor?  
Okunan hisselerden en çok yükselen 3 ve en çok düşen 3 hisse seçiliyor. Eski `MarketMovers` kayıtları silinip yeni 6 kayıt yazılıyor.

Neden?  
Dashboard’daki “günün öne çıkan hisseleri” paneli için kısa ve hızlı okunabilir liste üretiliyor.

Sınır:  
Bu tablo tüm hisse fiyatlarını saklamak için tasarlanmamış. Hisseler sayfasında tüm BIST100 fiyatları için ayrı tablo gerekir.

## Hisseler Sayfası Şu An Fiyatı Nasıl Kullanıyor?

Dosya: `Controllers/HisselerController.cs`  
Metot: `BuildStockCardsAsync`

Ne yapıyor?  
Önce `MarketMovers` içindeki son kayıtları sembole göre eşliyor. Hisse kartındaki sembol `MarketMovers` içinde varsa fiyatı oradan alıyor. Yoksa controller içindeki `StockUniverse()` seed fiyatına dönüyor.

Neden?  
Sayfanın her koşulda çalışması için fallback mantığı kuruldu.

Sınır:  
Bu, tam canlı BIST100 fiyat sistemi değildir. Sadece mevcut veri varsa onu kullanan, yoksa seed fiyat gösteren bir ara tasarımdır.

## Hisse Evreni ve Varsayılan BIST 30 Görünümü

Dosya: `Controllers/HisselerController.cs`  
Metot: `StockUniverse()`

Ne yapıldı?  
Hisse evreni 100 benzersiz sembole sabitlendi. BIST 30 ise aynı listenin içinde ayrı bir `bist30Symbols` setiyle işaretleniyor.

Not:  
Uzmanpara ekranında/görselde dönemsel olarak 100'den fazla satır görünebildiği için uygulama tarafında aktif evreni 100 sembolde tuttum. Bu sayede üst özet kartındaki toplam sayı kullanıcı beklentisiyle aynı kalıyor.

Neden?  
Kullanıcı sayfaya ilk girdiğinde sadece BIST 30 görmeli; ancak `Tümü`, sektör veya arama filtresi kullanıldığında BIST 100 havuzundaki diğer hisseler de erişilebilir olmalı. Bu yüzden BIST 30'u ayrı liste gibi değil, BIST 100 evreninin üstünde bir işaret olarak tuttum.

Nasıl çalışıyor?  
Sayfa ilk açıldığında frontend filtresi `bist30` durumuyla başlıyor. Kartların üzerinde `data-bist30="true/false"` bilgisi var. `BIST 30` filtresi sadece `true` olanları, `Tümü` filtresi ise 100 hissenin tamamını gösteriyor. Sektör filtresinde BIST 30 kısıtı kalkıyor ve örneğin `Bankacılık` seçildiğinde BIST 30 içinde olmayan bankalar da listeleniyor.

Neden veritabanı yerine şimdilik seed?  
Bu adımda amaç önce sayfa davranışını doğru hale getirmekti: 30 varsayılan görünüm, 100 toplam evren, kategoriyle genişleyen liste. Kalıcı ve periyodik fiyat altyapısı için sonraki doğru adım `HisseFiyatlari` tablosu ve Uzmanpara parser servisidir.

## Kullanıcı İşlemleri Nerede Saklanıyor?

### Alış/Satış

Tablolar:

- `KullaniciPortfoy`
- `IslemGecmisi`
- `KullaniciBilgileri.SimulationBalance`

Ne yapıyor?  
Kullanıcı alış yaptığında bakiye düşüyor, portföy lotu artıyor, ortalama maliyet hesaplanıyor ve işlem geçmişi yazılıyor. Satış yaptığında bakiye artıyor, portföy lotu azalıyor, işlem geçmişi yine yazılıyor.

Neden veritabanı?  
Bu veri kullanıcı hesabına aittir. Cihaz değişince de kalmalıdır. Cookie veya localStorage silinirse kaybolmamalıdır. Ayrıca sunucu tarafında doğrulanmalıdır.

### Takip ve Alarm

Tablo: `KullaniciHisseTercihleri`

Ne yapıyor?  
Kullanıcının takip ettiği hisseleri ve alarm fiyatını kullanıcıya bağlı olarak saklıyor.

Neden veritabanı?  
Takip/alarm tercihleri kullanıcı hesabının parçasıdır. Aynı kullanıcı farklı cihazdan girdiğinde de görünmelidir.

### Tarayıcı Storage

Kullanılan alanlar:

- seçili kategori
- arama metni
- seçili hisse
- emir yönü

Neden localStorage?  
Bunlar finansal veri değil, sadece arayüz rahatlığıdır. Kaybolmaları sistem tutarlılığını bozmaz.

Neden cookie değil?  
Cookie her HTTP isteğine taşınır. Arayüz filtresi gibi küçük istemci tercihleri için gereksiz ağ yükü oluşturur. Cookie oturum bilgisi gibi sunucuya taşınması gereken veriler için daha uygundur.

## Uzmanpara ile Önerilen Tam BIST100 Fiyat Tasarımı

Verdiğin kaynak şu iş için kullanılmalı:

Kaynak: https://uzmanpara.milliyet.com.tr/canli-borsa/bist-100-hisseleri/

Bu sayfa BIST100 hisselerini ve fiyat satırlarını aynı yerde verdiği için iki amaca hizmet eder:

1. Güncel BIST100 sembol evrenini bulmak.
2. Her sembol için son fiyat, yüzde değişim ve zaman bilgisini almak.

### Önerilen Yeni Tablo

`MarketMovers` tüm hisse fiyatları için doğru yer değil. Yeni tablo önerisi:

```text
HisseFiyatlari
- Id
- Sembol
- Baslik
- Fiyat
- YuzdelikDegisim
- MiktarDegisim
- Kaynak
- KaynakZamani
- SonGuncelleme
- IsStale
```

Neden yeni tablo?  
`MarketMovers` sadece “en çok yükselen/düşen” liste için anlamlı. Tüm BIST100 fiyatları ayrı ve doğrudan sorgulanabilir olmalı.

### Önerilen Akış

```mermaid
flowchart TD
    A["PiyasaVeriGuncelleyici"] --> B["BIST işlem günü mü?"]
    B -->|Hayır| C["Güncelleme atlanır"]
    B -->|Evet| D["Uzmanpara BIST100 sayfası çekilir"]
    D --> E["HTML tablo satırları parse edilir"]
    E --> F["Sembol, fiyat, yüzde, zaman normalize edilir"]
    F --> G["Geçerlilik kontrolleri uygulanır"]
    G --> H["HisseFiyatlari tablosuna upsert edilir"]
    H --> I["MarketMovers ayrıca hesaplanır"]
    I --> J["Dashboard ve Hisseler veritabanından okur"]
```

### Adım 1: Kaynağı Çek

Ne yapılır?  
`HttpClient` ile Uzmanpara BIST100 sayfası alınır.

Neden?  
Sayfada BIST100 kapsamındaki hisseler ve fiyat satırları listeleniyor.

Nasıl dikkat edilir?

- User-Agent eklenir.
- Timeout kısa tutulur.
- Kaynak başarısızsa son geçerli veri korunur.
- Sayfaya gereksiz yoğun istek atılmaz.

### Adım 2: HTML Parse Et

Ne yapılır?  
HTML içinden hisse satırları okunur. Her satırda şu alanlar çıkarılır:

- `Sembol`
- `Fiyat`
- `YuzdelikDegisim`
- `KaynakZamani`

Neden?  
Hisseler sayfasında gösterilecek ana veri bu dört alandır.

Nasıl dikkat edilir?  
String parçalama yerine mümkünse HTML parser kullanılmalı. Sayfa yapısı değişirse parser daha kolay güncellenir.

### Adım 3: Türkçe Sayı Formatını Normalize Et

Ne yapılır?  
`77,90` gibi değerler `tr-TR` kültürüyle decimal’e çevrilir.

Neden?  
Türkçe finans sitelerinde virgül ondalık ayracıdır. Invariant parse kullanılırsa fiyat yanlış okunabilir.

### Adım 4: Veriyi Doğrula

Ne yapılır?

- Sembol boş mu?
- Fiyat sıfırdan büyük mü?
- Yüzde değişim makul aralıkta mı?
- Aynı sembol birden fazla geldiyse son/temiz kayıt hangisi?
- Kaynak zamanı bugün mü?

Neden?  
HTML kaynaklar değişebilir, reklam veya ara başlık satırları parse’a karışabilir. Veritabanına kirli veri yazmamak gerekir.

### Adım 5: Veritabanına Upsert Et

Ne yapılır?  
Sembol varsa kayıt güncellenir, yoksa yeni kayıt eklenir.

Neden?  
Her güncellemede tabloyu silip yeniden oluşturmak yerine sembol bazlı güncelleme yapmak geçmiş bütünlüğünü ve performansı korur.

### Adım 6: Son Geçerli Veriyi Koru

Ne yapılır?  
Kaynak hata verirse mevcut `HisseFiyatlari` kayıtları silinmez. Sadece `IsStale = true` veya `SonGuncelleme` üzerinden bayat veri durumu gösterilir.

Neden?  
Kısa süreli kaynak kesintisinde kullanıcıya boş ekran göstermek yerine son bilinen veri ve “son güncelleme” bilgisi gösterilir.

### Adım 7: Hisseler Sayfasını Bu Tablodan Besle

Ne yapılır?  
`HisselerController.BuildStockCardsAsync` `MarketMovers` yerine `HisseFiyatlari` tablosundan fiyat okur.

Neden?  
Hisseler sayfası tüm BIST100 hisselerini göstermeli. `MarketMovers` bu iş için eksik kalır.

### Adım 8: MarketMovers Ayrı Hesaplanır

Ne yapılır?  
`HisseFiyatlari` tablosu güncellendikten sonra en çok yükselen/düşen hisseler bu tablodan hesaplanıp `MarketMovers` tablosuna yazılır.

Neden?  
Tek kaynak tablosu olur. Dashboard ve Hisseler aynı fiyat gerçekliğini kullanır.

### Adım 9: Güncelleme Periyodu Netleştirilir

Öneri:

- Hafta içi 10:00-18:00 arası: 15 dakikada bir fiyat güncelle.
- Hafta içi 18:00 sonrası: fiyat güncellemesini durdur ve son kapanış verisini göster.
- Hafta sonu: son kapanış göster.

Neden?  
15 dakikalık aralık eğitim/simülasyon uygulaması için kaynak kullanımı ile güncellik arasında kontrollü bir denge kurar.

### Adım 10: Kullanıcı İşlem Fiyatı Hangi Veriden Gelmeli?

Öneri:

1. Önce `HisseFiyatlari` içindeki son geçerli fiyat.
2. Veri bayatsa kullanıcıya “son kapanış” etiketi.
3. Fiyat hiç yoksa işlem yaptırma veya açıkça seed/simülasyon fiyatı etiketi göster.

Neden?  
Simülasyon işleminde kullanılan fiyat ile ekranda görünen fiyat aynı olmalı. Bu hem güven hem de hesap tutarlılığı sağlar.

## Nihai Tasarım Kararı

Kullanıcıya ait kalıcı veriler:

- Veritabanı
- Sunucu tarafı doğrulama
- Kullanıcı kimliği ile ilişkilendirme

Piyasa verileri:

- Arka plan servisinde çekilir
- Veritabanına yazılır
- Sayfalar veritabanından okur
- Kaynak hatasında son geçerli veri korunur

Tarayıcı tarafı:

- Sadece arayüz konforu için localStorage
- Finansal veri veya portföy doğrusu burada tutulmaz

Cookie:

- Oturum/auth gibi sunucuya taşınması gereken bilgiler için uygundur
- Portföy, işlem, fiyat veya alarm verisi için doğru yer değildir

## Yapılacak Teknik İyileştirme Listesi

1. `HisseFiyatlari` modelini ve migration dosyasını ekle.
2. Uzmanpara BIST100 parser servisini yaz.
3. `PiyasaVeriGuncelleyici` içinde Uzmanpara kaynağını tam BIST100 fiyat güncellemesi için kullan.
4. `MarketMovers` hesaplamasını `HisseFiyatlari` üzerinden üret.
5. `HisselerController` fiyat kaynağını `MarketMovers` yerine `HisseFiyatlari` yap.
6. Sayfada veri etiketi göster: `Güncel`, `Son kapanış`, `Kaynak gecikti`.
7. Kaynak başarısız olduğunda son fiyatı silme; sadece stale olarak işaretle.
8. Log ve hata metriklerini ekle.
9. Kaynak kullanımını kontrollü yap; gereksiz sık istek atma.
10. İşlem emrinde kullanılan fiyatı response içinde kullanıcıya açıkça döndür.

## Sonuç

Mevcut sistem portföy ve işlem kalıcılığı açısından doğru yönde: kullanıcı işlemleri veritabanında tutuluyor. Ancak fiyat tarafı şu an tam BIST100 canlı fiyat altyapısı değil. Verdiğin Uzmanpara sayfası ile bir sonraki doğru adım, tüm BIST100 fiyatlarını ayrı bir `HisseFiyatlari` tablosunda saklamak ve hem dashboard hem `Hisseler` sayfasını buradan beslemek.
