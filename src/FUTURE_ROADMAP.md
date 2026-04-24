# 📋 YTD Akademi - Resmi Proje Geliştirme Planı (Resmi PDF Bazlı)

Bu dosya, `Mühendislik_Tasarımı_Ön_Değerlendirme_233301033.pdf` dosyasındaki resmi haftalık plana (1.4.1) göre düzenlenmiştir.

---

## 🏛️ Mevcut Durum (1-6. Haftalar)
*   **Tamamlandı:** Veritabanı şeması, Kullanıcı/Portföy/Emir tabloları, Register/Login/OTP mimarisi.
*   **Tamamlandı:** Dashboard temel tasarımı ve dinamik kullanıcı verisi.

---

## 🚀 Gelecek Geliştirme Adımları

### 🏗️ 7-8. Hafta: Temel Alım-Satım Motoru (Core Matching Engine)
Projenin beyni olan emir eşleme ve portföy yönetim mantığının kurulması.
*   **OrderService:** Alım ve satım emirlerini karşılaştıran (matching) temel mantık.
*   **Balance & Stock Management:** İşlem sonrası bakiyenin ve hisse adetlerinin atomik olarak güncellenmesi.
*   **Database Integration:** İşlemlerin `Islemler` tablosuna tarihsel olarak kaydedilmesi.

### ⚡ 9-10. Hafta: Yüksek Performans Mimari (LMAX Disruptor)
Sisteme profesyonel borsa terminali hızı kazandırılması.
*   **LMAX Disruptor Entegrasyonu:** Emirlerin milisaniye (1ms altı) seviyesinde işlenmesi için bellek içi (in-memory) kuyruk yapısının kurulması.
*   **Concurrency:** Çoklu kullanıcı desteği için thread-safe işlem yönetimi.

### 📊 11-12. Hafta: Temel Analiz & Bilgi Akışı
Yatırımcıyı eğiten "veri odaklı" katmanların eklenmesi.
*   **Analiz Servisleri:** Şirketlerin F/K (P/E) ve PD/DD (P/B) rasyolarını hesaplayan motorlar.
*   **Haber Modülü (KAP):** Gerçek dünyadan gelen haberlerin (ihale, ortaklık vb.) fiyat üzerindeki etkisini simüle eden haber akış paneli.
*   **Teknik Analiz (Mum Grafikleri):** TradingView Lightweight Charts kullanılarak canlı mum grafiklerinin terminale eklenmesi.

---

## 🔒 Güvenlik & Sertleştirme (Hardening)
1.  **BCrypt:** Şifre hash'leme sisteminin en güncel standartlara yükseltilmesi.
2.  **Rate Limiting:** API uç noktalarına brute-force saldırılarından korunmak için limitler konulması.

---

> [!IMPORTANT]
> **Sıradaki Somut Adım:** `OrderService` oluşturularak, veritabanındaki hisse fiyatları üzerinden sanal emirlerin (Limit/Market) gerçekleştirilmesi sağlanacaktır.

**Resmi Kaynak:** [Mühendislik Tasarımı Ön Değerlendirme Formu](file:///C:/Users/ataka/OneDrive/Desktop/M%C3%BChendislikTasar%C4%B1m%C4%B12/Raporlar%20ve%20Kaynaklar/M%C3%BChendislik_Tasar%C4%B1m%C4%B1_%C3%96n_De%C4%9Ferlendirme_233301033.pdf)  
**Hazırlayan:** Antigravity (AI Architect)  
**Tarih:** 29 Mart 2026
