# AI Piyasa Duyarlılığı Güven Skoru Raporu

Bu rapor, Dashboard üzerindeki `#piyasa-duyarliligi` kartında görülen güven yüzdesinin, örneğin `%83`, nasıl hesaplandığını ve sistemin hangi veri setlerini kullandığını açıklar.

## Kısa Sonuç

Mevcut kodda çalışan yapı klasik anlamda eğitilmiş bir ML.NET modelini yükleyip tahmin yapan bir model değildir. Aktif servis, BIST100 tarihsel fiyatları, güncel piyasa özeti ve haber sentiment analizlerini birleştiren kural tabanlı / skor tabanlı bir karar motorudur.

Bu nedenle ekrandaki `%83`, "modelin kesin doğruluk oranı" değildir. Veri yeterliliği, haber sayısı, teknik sinyal netliği ve risk cezalarından oluşan bir güven skorudur.

## Veri Setleri Nerede Tutuluyor?

Veriler SQL Server tarafında Entity Framework tablolarında tutulur.

| Tablo | Model | Amaç |
| --- | --- | --- |
| `Bist100HistoricalPrices` | `Bist100HistoricalPrice` | BIST100 için 10 yıllık OHLCV veri seti. Açılış, kapanış, en yüksek, en düşük, hacim, günlük getiri ve volatilite alanlarını taşır. |
| `PiyasaOzetleri` | `PiyasaOzeti` | Güncel BIST100 ve diğer piyasa özetlerini tutar. AI skorunda güncel BIST100 yüzdesel değişimi kullanılır. |
| `PiyasaHaberleri` | `PiyasaHaberi` | RSS kaynaklarından gelen ekonomi ve piyasa haberlerini tutar. |
| `HaberAnalizleri` | `HaberAnalizi` | Haberlerin sentiment skoru, önem derecesi, manipülasyon ve kalite filtrelerini tutar. |
| `AIDuyarlilik` | `AIDuyarlilik` | Üretilen nihai analiz sonucunu, güven skorunu, teknik özeti, haber etkisini ve risk faktörlerini saklar. |

## Veri Kaynakları

- BIST100 tarihsel veri: `HistoricalMarketDataService.FetchFromYahooAsync` içinde Yahoo Finance `XU100.IS` grafiğinden çekilir.
- Güncel BIST100: `PiyasaVeriGuncelleyici.PiyasaVerileriniGuncelleAsync` içinde Yahoo Finance grafiğinden okunur.
- Market movers: önce CollectAPI hisse verisi, başarısızsa Yahoo Finance quote/chart fallback kullanılır.
- Haber akışı: `HaberGuncelleyici` içinde TRT Haber Ekonomi, Bloomberg HT ve Investing TR RSS kaynakları okunur.

Hafta sonu BIST kapalı olduğu için BIST veri istekleri atlanır. Cuma kapanış slotu son güncelleme kabul edilir; pazartesi açılışla veri akışı tekrar başlar.

## Kullanılan Algoritma

Aktif algoritma üç ana skor üretir:

1. Teknik skor
2. Haber skoru
3. Güncel BIST100 trend skoru

Nihai skor şu şekilde hesaplanır:

```text
toplamSkor = teknikSkor + haberSkoru + güncelTrendSkoru
```

Karar eşikleri:

```text
toplamSkor >= 2.2   => EVET
toplamSkor <= -1.5  => HAYIR
diğer durumlar      => RISKLI
```

UI tarafında bu karar sadeleştirilerek gösterilir:

```text
EVET   => Analiz sonucu: Yatırım yapılabilir
HAYIR  => Analiz sonucu: Yatırım yapılamaz
RISKLI => Analiz sonucu: Nötr
```

## Teknik Skor Nasıl Hesaplanıyor?

Fonksiyon: `PiyasaDuyarliligiAIServisi.BuildTechnicalContext`

Kullanılan metrikler:

- Son BIST100 kapanışı
- 20 günlük hareketli ortalama
- 50 günlük hareketli ortalama
- Son 1 yıllık getiri
- 20 günlük ortalama volatilite

Skor mantığı:

```text
Son kapanış >= MA20       => +0.8
Son kapanış < MA20        => -0.8

MA20 >= MA50              => +0.8
MA20 < MA50               => -0.8

Son 1 yıl getiri >= 0     => +0.6
Son 1 yıl getiri < 0      => -0.6

20 günlük volatilite <= 3 => +0.4
20 günlük volatilite > 3  => -0.5
```

Bu skor, piyasanın teknik olarak yukarı mı aşağı mı eğilim gösterdiğini ölçer.

## Haber Skoru Nasıl Hesaplanıyor?

Fonksiyonlar:

- `NewsAnalysisService.Analyze`
- `PiyasaDuyarliligiAIServisi.BuildNewsContext`

Haber analizi önce haber başlığı ve özetini normalize eder. Sonra pozitif, negatif, önemli ve manipülatif kelime kümelerine bakar.

Pozitif örnek terimler:

```text
artti, yukseldi, rekor, kar, buyume, ihracat, yatirim, temettu
```

Negatif örnek terimler:

```text
dustu, zarar, kriz, risk, belirsizlik, enflasyon, faiz artisi, ceza
```

Her haber için:

```text
rawScore = pozitifTerimSayisi - negatifTerimSayisi
sentimentScore = clamp(rawScore / 5, -1, 1)
```

Sonra haber önem derecesiyle ağırlıklandırılır:

```text
agirlikliSkor = Sum(sentimentScore * onemDerecesi) / Sum(onemDerecesi)
haberSkoru = agirlikliSkor * 2
```

Yüksek önemli negatif haber varsa ayrıca ceza uygulanır:

```text
yüksek önemli negatif haber sayısı > 0 => haberSkoru - 0.7
```

## Güncel Trend Skoru Nasıl Hesaplanıyor?

Fonksiyon: `PiyasaDuyarliligiAIServisi.BuildCurrentTrendScore`

Güncel BIST100 yüzdesel değişimi kullanılır:

```text
BIST100 günlük değişim >= +1% => +0.8
BIST100 günlük değişim <= -1% => -0.8
diğer durumlar               => 0
```

## `%83` Güven Skoru Nasıl Bulunuyor?

Fonksiyon: `PiyasaDuyarliligiAIServisi.CalculateConfidence`

Güven skoru şu mantıkla hesaplanır:

```text
guven = 55
guven += min(20, (historyCount - 2400) / 30)
guven += min(15, newsCount * 2)
guven += abs(toplamSkor) >= 2 ? 10 : 0
guven -= 20 günlük volatilite > 4 ? 10 : 0
guven -= yüksek önemli negatif haber sayısı > 1 ? 8 : 0
guven = clamp(guven, 0, 95)
```

Örnek olarak ekranda `%83` görülüyorsa, sistem o analiz anında yaklaşık olarak şu yorumu yapmıştır:

- 10 yıllık tarihsel BIST100 verisi yeterlidir.
- Son 72 saat içinde yeterli sayıda kaliteli haber sinyali vardır.
- Teknik / haber / trend toplam skoru belli ölçüde netleşmiştir.
- Buna rağmen volatilite veya önemli negatif haber gibi riskler güven skorunu aşağı çekmiş olabilir.

Yani `%83`, "bu karar %83 kesin doğrudur" anlamına gelmez. "Bu analizi üretmek için kullanılan veri seti ve sinyal kalitesi göreli olarak güçlü" anlamına gelir.

## Fonksiyonların Görevleri

### `PiyasaDuyarliligiAIServisi.DegerlendirVeKaydetAsync`

AI analizini başlatır. Gerekirse BIST100 tarihsel verisini senkronize eder. Aynı gün ve aynı slot için eski analizi silip yeni sonucu `AIDuyarlilik` tablosuna kaydeder.

### `PiyasaDuyarliligiAIServisi.BuildAnalysisAsync`

Analizin ana orkestrasyon fonksiyonudur. Tarihsel veri, güncel BIST100 özeti ve son 72 saatlik haber analizlerini toplar. Veri yeterli değilse "Yeterli Veri Yok" sonucu üretir.

### `PiyasaDuyarliligiAIServisi.BuildTechnicalContext`

20/50 günlük ortalamalar, yıllık getiri ve volatilite üzerinden teknik skor üretir.

### `PiyasaDuyarliligiAIServisi.BuildNewsContext`

Son haberleri sentiment ve önem derecesine göre ağırlıklandırır. Negatif önemli haber cezasını uygular.

### `PiyasaDuyarliligiAIServisi.BuildCurrentTrendScore`

Güncel BIST100 günlük değişimini pozitif, negatif veya nötr trend katkısına çevirir.

### `PiyasaDuyarliligiAIServisi.BuildRiskFactors`

Volatilite, negatif yıllık trend, önemli negatif haber ve negatif BIST100 hareketlerinden okunabilir risk metni üretir.

### `PiyasaDuyarliligiAIServisi.CalculateConfidence`

Ekrandaki güven yüzdesini hesaplar. Bu yüzde veri kalitesi ve sinyal netliği skorudur.

### `NewsAnalysisService.Analyze`

Haber başlık/özetlerinden pozitif-negatif terimleri sayar, sentiment skoru çıkarır, haber önemini hesaplar ve manipülatif/düşük kaliteli haberleri işaretler.

### `HistoricalMarketDataService.EnsureBist100HistoryAsync`

BIST100 için 10 yıllık tarihsel veri setinin veritabanında yeterli olup olmadığını kontrol eder. Eksikse Yahoo Finance üzerinden tamamlar.

### `PiyasaVeriGuncelleyici.ShouldRefreshMarketDataAsync`

BIST veri güncellemesinin yapılıp yapılmayacağını belirler. Hafta sonu ve seans dışı borsa veri isteğini engeller.

### `PiyasaVeriGuncelleyici.GetDueAiSlotAsync`

AI analizinin açılış ve kapanış slotlarında çalışmasını sağlar. Hafta sonu slot üretmez.

## Sınırlamalar

- Sistem kesin yatırım tavsiyesi üretmez; eğitim ve simülasyon amaçlıdır.
- Haber sentiment analizi kelime sözlüğü ve önem derecesi ağırlıklarına dayanır; derin NLP modeli değildir.
- `ModelDuyarlilik.zip` dosyası projede bulunsa da aktif analiz servisi şu anda bu dosyayı yüklememektedir.
- Haber ve fiyat hareketi birlikte yorumlanır, fakat bu her zaman nedensellik anlamına gelmez.
- BIST resmi tatil takvimi henüz ayrı bir takvim servisiyle kontrol edilmemektedir; hafta sonu filtresi vardır.
