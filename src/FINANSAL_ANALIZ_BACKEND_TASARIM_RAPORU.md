# Finansal Analiz ve Backend Tasarım Raporu

Tarih: 24 Nisan 2026

Bu rapor, istenen finansal analiz ve backend güvenlik gereksinimlerine göre yapılan tasarım ve kod değişikliklerini açıklar.

## 1. Authentication ve Refresh Token Yönetimi

### Ne değişti?

Refresh tokenlar memory cache yerine veritabanına taşındı.

Yeni tablo:

- `UserRefreshTokens`

Yeni model:

- `Models/UserRefreshToken.cs`

Yeni servis:

- `Services/RefreshTokenService.cs`

Controller entegrasyonu:

- `Controllers/AccountController.cs`

### Nasıl çalışıyor?

Login başarılı olduğunda sistem:

- Access token üretir.
- Refresh token üretir.
- Refresh tokenın plain text halini veritabanına yazmaz.
- Refresh tokenı `SHA256` ile hashler.
- Sadece hash değerini `UserRefreshTokens.TokenHash` alanına kaydeder.

Refresh endpointi çağrıldığında:

- Gelen refresh token hashlenir.
- DB’de hash karşılığı aranır.
- Token aktif ve süresi dolmamışsa rotation uygulanır.
- Eski token `RevokedAt` ile invalid edilir.
- Yeni refresh token üretilir.
- Yeni tokenın hash’i DB’ye yazılır.
- Kullanıcıya yeni access token ve yeni refresh token döner.

### Token reuse attack kontrolü

Revoked edilmiş bir refresh token tekrar kullanılırsa sistem bunu reuse attack olarak değerlendirir.

Bu durumda:

- Eski tokena `ReuseDetectedAt` yazılır.
- Aynı kullanıcıya ait aktif refresh tokenlar revoke edilir.
- API `Unauthorized` döner.

### Neden böyle yapıldı?

Memory cache restart ile silinir. Bu yüzden uygulama restart olduğunda kullanıcıların refresh tokenları geçersiz oluyordu. DB tabanlı token saklama bu problemi çözer.

Plain text token saklamak ise veritabanı sızıntısında hesap ele geçirme riskidir. Bu yüzden sadece hash saklanır.

## 2. Yapay Zeka Veri Kaynağı Kuralı

### Ne değişti?

Eski AI servisi:

- Veri yoksa CSV üretiyordu.
- Yahoo verisi çekilemezse random veri oluşturuyordu.
- ML modeli bu sentetik/random veriyle eğitilebiliyordu.

Bu davranış tamamen kaldırıldı.

Yeni servis:

- `Services/PiyasaDuyarliligiAIServisi.cs`

### Yeni kural

AI artık veri yoksa tahmin üretmez.

Gerekli veri koşulları:

- En az 10 yıllık BIST100 günlük teknik veri
- Güncel BIST100 piyasa özeti
- En az 3 adet kaliteli ve analiz edilmiş güncel haber

Bu koşullar sağlanmazsa sistem:

- `YatirimKarari = "Yeterli Veri Yok"` üretir.
- `HasEnoughData = false` yazar.
- `GuvenSkoru = 0` yazar.
- Hangi verinin eksik olduğunu açıklayan özet döner.

### Neden böyle yapıldı?

Finansal analizde verisiz tahmin manipülatif ve yanıltıcıdır. Sistem artık sadece gerçek veriye dayanarak analiz üretir.

## 3. 10 Yıllık BIST100 Veri Entegrasyonu

### Ne eklendi?

Yeni tablo:

- `Bist100HistoricalPrices`

Yeni model:

- `Models/Bist100HistoricalPrice.cs`

Yeni servis:

- `Services/HistoricalMarketDataService.cs`

Yeni arka plan servisi:

- `Services/Bist100HistoricalDataHostedService.cs`

### Hangi veri çekiliyor?

Yahoo Finance chart endpointi üzerinden `XU100.IS` sembolü için son 10 yıllık günlük veri çekiliyor.

Kaydedilen alanlar:

- Tarih
- Açılış
- Kapanış
- En yüksek
- En düşük
- Hacim
- Günlük getiri yüzdesi
- Günlük volatilite yüzdesi
- Veri kaynağı

### Neden böyle yapıldı?

AI karar mekanizması yalnızca güncel fiyatla çalışmamalı. 10 yıllık veri, trend, oynaklık ve tarihsel bağlam sağlar.

## 4. Haber Analizi ve NLP Katmanı

### Ne eklendi?

Yeni tablo:

- `HaberAnalizleri`

Yeni model:

- `Models/HaberAnalizi.cs`

Yeni servis:

- `Services/NewsAnalysisService.cs`

Güncellenen servis:

- `Services/HaberGuncelleyici.cs`

### Haber kaynakları

RSS kaynakları şu kategorileri kapsayacak şekilde genişletildi:

- Türkiye ekonomisi
- BIST ve şirket haberleri
- Makro gelişmeler

Kullanılan kaynaklar:

- TRT Haber Ekonomi
- Bloomberg HT RSS
- Investing TR RSS

### NLP analizi ne yapıyor?

Her haber için:

- Sentiment belirler: `Pozitif`, `Negatif`, `Notr`
- Sentiment skoru üretir
- Önem derecesi verir
- Manipülatif ifade kontrolü yapar
- Düşük kaliteli haber kontrolü yapar

Manipülatif veya düşük kaliteli haberler AI karar mekanizmasına dahil edilmez.

### Neden böyle yapıldı?

Finans haberleri ham haliyle doğrudan modele verilirse düşük kaliteli, kısa, yönlendirici veya manipülatif metinler analizi bozabilir. Bu yüzden haberler önce kalite ve sentiment katmanından geçer.

## 5. AI Karar Mekanizması

### Çıktı formatı

Sistem artık şu soruya veri tabanlı cevap üretir:

`Bugün yatırım yapılır mı?`

Olası kararlar:

- `EVET`
- `HAYIR`
- `RİSKLİ`
- `Yeterli Veri Yok`

### Karar kaynakları

AI karar motoru üç kaynağı birlikte değerlendirir:

- 10 yıllık BIST100 teknik verisi
- Güncel BIST100 piyasa trendi
- Haber sentiment analizi

### Üretilen alanlar

`AIDuyarlilik` tablosuna şu alanlar eklendi:

- `YatirimKarari`
- `TeknikAnalizOzeti`
- `HaberEtkisi`
- `RiskFaktorleri`
- `GuvenSkoru`
- `HasEnoughData`

### Karar mantığı

Teknik tarafta:

- Son kapanış
- 20 günlük ortalama
- 50 günlük ortalama
- Son 1 yıllık getiri
- 20 günlük ortalama volatilite

Haber tarafında:

- Kaliteli haber sayısı
- Ağırlıklı sentiment skoru
- Makro haber sayısı
- Şirket haberi sayısı
- Yüksek önem dereceli negatif haber sayısı

Güncel trend tarafında:

- BIST100 günlük yüzdesel değişimi

Bu üç kaynak bir skor üretir. Skora göre `EVET`, `HAYIR` veya `RİSKLİ` kararı verilir.

### Güvenlik kuralı

Üretilen çıktı kesin yatırım tavsiyesi değildir. API çıktısında ve AI özetinde bu açıkça belirtilir.

## 6. API Çıktısı

Yeni endpoint:

- `GET /api/financial-analysis/latest`

Controller:

- `Controllers/FinancialAnalysisController.cs`

Örnek çıktı alanları:

- `question`
- `decision`
- `reason`
- `technicalSummary`
- `newsImpact`
- `riskFactors`
- `confidenceScore`
- `hasEnoughData`
- `disclaimer`

## 7. Migration

Yeni migration:

- `Migrations/20260424191048_AddPersistentRefreshTokensAndFinancialAnalysis.cs`

Bu migration şunları ekler:

- `UserRefreshTokens`
- `Bist100HistoricalPrices`
- `HaberAnalizleri`
- `AIDuyarlilik` için karar ve açıklama alanları

Eklenen önemli indexler:

- `UserRefreshTokens.TokenHash` unique
- `Bist100HistoricalPrices.Date` unique
- `HaberAnalizleri.PiyasaHaberiId` unique

## 8. Doğrulama

Çalıştırılan komut:

```powershell
dotnet build
```

Sonuç:

- Build başarılı
- 0 hata
- 0 uyarı

## 9. Bilinmesi Gerekenler

### Veritabanı migrationı

Uygulama açılırken `Program.cs` içindeki `Database.Migrate()` bekleyen migrationları otomatik uygular.

### Dış veri bağımlılıkları

BIST100 tarihsel veri ve haber kaynakları dış servislere bağlıdır. Servis geçici olarak cevap vermezse sistem verisiz tahmin üretmez; mevcut DB verisi yetersizse `Yeterli Veri Yok` döner.

### NLP seviyesi

Eklenen NLP katmanı deterministic ve kural tabanlıdır. Production seviyesinde daha güçlü bir model istenirse ileride etiketli Türkçe finans haberleriyle eğitilmiş özel bir model eklenebilir.

## 10. Özet

Bu geliştirmeyle sistem:

- Refresh tokenları DB’de hashli saklar.
- Token rotation uygular.
- Reuse attack durumunda aktif oturumları kapatır.
- Uygulama restartında refresh tokenları kaybetmez.
- 10 yıllık BIST100 verisini ayrı tabloda tutar.
- Haberleri sentiment, önem ve kalite filtresinden geçirir.
- Veri yoksa AI tahmini üretmez.
- Analiz çıktısını `EVET / HAYIR / RİSKLİ / Yeterli Veri Yok` formatında verir.
- Kesin yatırım tavsiyesi üretmez.
