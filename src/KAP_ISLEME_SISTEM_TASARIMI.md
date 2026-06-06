# KAP Bildirim Yakalama ve Anlamlandırma Tasarımı

Tarih: 26 Nisan 2026

## Amaç

KAP'a düşen şirket bildirimlerini uygulama arka planında yakalayıp sadece BIST100 havuzundaki hisseler için işlemek. Kullanıcıya ham ve uzun KAP metni göstermek yerine; kısa özet, etki yönü, kilit rakamlar ve grafiklenebilir JSON üretmek.

## 1. Veri Yakalama Katmanı

Dosyalar:

- `Services/KapBildirimGuncelleyici.cs`
- `Models/BistStock.cs`
- `Models/ProcessedKap.cs`

Ne yapıyor?  
`KapBildirimGuncelleyici` bir `BackgroundService` olarak çalışır. Varsayılan olarak 2 dakikada bir KAP public liste endpointini kontrol eder.

Neden?  
KAP bildirimleri piyasa açısından zamana duyarlı olabilir. Sayfa açıldığında veri çekmek yerine arka planda periyodik izleme yapmak hem kullanıcı deneyimini hızlandırır hem de aynı verinin tekrar tekrar işlenmesini engeller.

## 2. BIST100 Eşleştirme Katmanı

Dosya: `Services/BistStockSeedService.cs`

Ne yapıyor?  
Uygulama açılışında `BistStocks` tablosunu 100 aktif BIST100 sembolüyle senkronize eder. `KapBildirimGuncelleyici`, KAP bildirimindeki sembolü bu tabloyla eşleştirir.

Neden?  
KAP'ta BIST100 dışı çok sayıda şirket/fon bildirimi bulunur. Kullanıcının hisse evreni BIST100 olduğu için küçük yan tahta veya fon bildirimleri uygulamaya alınmaz.

## 3. NLP / Anlamlandırma Katmanı

Dosya: `Services/KapAnalysisService.cs`

Ne yapıyor?  
KAP başlığı ve özet metni üzerinden kategori, duygu yönü, etki vadesi ve kilit rakamları çıkarır.

Üretilen alanlar:

- `Category`: Yatırım, İş İlişkisi / İhale, Kar Payı, Finansal Rapor vb.
- `Sentiment`: Pozitif, Negatif, Notr
- `SentimentScore`: -1 ile +1 arası skor
- `ImpactDirection`: Pozitif etki, Negatif etki, Notr etki
- `ImpactHorizon`: Kısa vade, Orta vade, Uzun vade
- `KeyMetricsJson`: TL/USD/EUR gibi kilit rakamlar
- `ChartDataJson`: mobil tarafta grafik çizmek için hazır veri

Neden şimdilik kural tabanlı?  
Projede şu an OpenAI/Gemini API anahtarı ve dış LLM istemcisi yok. Bu yüzden sistemin iskeletini çalışan, deterministik ve maliyetsiz bir analiz servisiyle kurdum. Sonraki adımda aynı `IKapAnalysisService` arayüzünün içine LLM sağlayıcısı eklenebilir.

## 4. Kalıcı Veri Katmanı

Migration: `20260426174500_AddKapProcessing`

Tablolar:

- `BistStocks`
- `ProcessedKaps`

Neden veritabanı?  
KAP bildirimi kullanıcı cihazına ait geçici tercih değildir. Tüm kullanıcıların göreceği ortak piyasa verisidir. Bu yüzden cookie veya localStorage yerine SQL Server'da saklanır.

## 5. Sunum / Mobil API Katmanı

Dosya: `Controllers/KapController.cs`

Endpointler:

```text
GET /api/kap/latest?symbol=TUPRS&take=20
GET /api/kap/latest?take=20
GET /api/kap/{id}
```

React Native tarafı ne yapacak?  
Ana sayfa veya hisse detay ekranı bu endpointten son KAP kartlarını çeker. `keyMetrics` büyük rakam olarak, `chartData` ise pasta/çubuk grafik olarak çizilebilir.

## TUPRS Örneği

Ham bildirim:

```text
Tüpraş, 50 Milyon Dolar tutarında modernizasyon yatırımı kararı almıştır.
```

Sistem çıktısı:

- `Symbol`: TUPRS
- `Category`: Yatırım
- `Sentiment`: Pozitif
- `ImpactHorizon`: Uzun vade
- `KeyMetricsJson`: 50.000.000 USD
- `ProcessedSummary`: TUPRS için yatırım bildirimi yakalandı. Model bu bildirimi uzun vade için pozitif etki olarak sınıflandırdı.

## Operasyon Notu

KAP yeni arayüzü MKK tarafından işletilen public disclosure platformudur. Public endpoint değişirse `Kap:BaseUrl` veya `KapBildirimGuncelleyici` içindeki endpoint yolu güncellenmelidir. Servis hata aldığında uygulamayı düşürmez; uyarı loglar ve bir sonraki döngüde tekrar dener.
