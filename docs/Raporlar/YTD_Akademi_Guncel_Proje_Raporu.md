# T.C.
# SELÇUK ÜNİVERSİTESİ
# TEKNOLOJİ FAKÜLTESİ
# BİLGİSAYAR MÜHENDİSLİĞİ BÖLÜMÜ

## SANAL BORSA EĞİTİM SİMÜLATÖRÜ

**Atakan ARSLAN**

**MÜHENDİSLİK TASARIMI PROJE RAPORU**

Konya, 2026

Her Hakkı Saklıdır

---

## PROJE KABUL VE ONAYI

Atakan ARSLAN tarafından hazırlanan "Sanal Borsa Eğitim Simülatörü" adlı proje çalışması, Selçuk Üniversitesi Teknoloji Fakültesi Bilgisayar Mühendisliği Bölümü Mühendislik Tasarımı Projesi kapsamında değerlendirilmek üzere hazırlanmıştır.

Danışman: Prof. Dr. Fatih BAŞÇİFTÇİ

---

## PROJE BİLDİRİMİ

Bu projedeki bütün bilgilerin etik davranış ve akademik kurallar çerçevesinde elde edildiğini ve proje yazım kurallarına uygun olarak hazırlanan bu çalışmada bana ait olmayan her türlü ifade ve bilginin kaynağına eksiksiz atıf yapıldığını bildiririm.

**Atakan ARSLAN**

Tarih: .... / .... / 2026

---

## ÖZET

Bu çalışma, kullanıcıların finansal piyasa davranışlarını gerçek sermaye riski almadan deneyimleyebilecekleri, eğitim odaklı ve yapay zeka destekli bir sanal borsa simülatörü geliştirmeyi amaçlamaktadır. YTD Akademi adıyla geliştirilen sistem, C# dili ve ASP.NET Core MVC mimarisi üzerine kurulmuş, veritabanı işlemlerinde Entity Framework Core kullanılmıştır. Uygulama; kullanıcı yönetimi, profil ayarları, eğitim içerikleri, cüzdan yönetimi, portföy takibi, hisse alım-satım işlemleri, bekleyen emirler ve yapay zeka destekli piyasa duyarlılığı analizlerini bütünleşik bir yapı içinde sunmaktadır.

Projenin güncel sürümünde finansal doğruluk temel tasarım ilkelerinden biri olarak ele alınmıştır. Para, fiyat, maliyet ve kâr/zarar hesaplamalarında kayan noktalı veri tipleri yerine `decimal` veri tipi kullanılmış; böylece kuruş düzeyinde hassasiyet korunmuştur. Cüzdan altyapısı; nakit bakiye, kredili bakiye (Margin), bloke tutar ve işlem sonrası anlık bakiye güncelleme mantığıyla genişletilmiştir. Portföy modülünde ağırlıklı ortalama maliyet, gerçekleşen kâr/zarar ve anlık portföy değeri hesaplanmaktadır. Kritik finansal işlemler ACID prensiplerine uygun veritabanı transaction yapıları içinde yürütülerek sistem hatası veya eşzamanlı istek durumlarında veri tutarlılığı güvence altına alınmıştır.

Sistemde ayrıca C# Native ML.NET kullanılarak BIST100 hisseleri için on yıllık tarihsel veriye dayalı yapay zeka analiz motoru entegre edilmiştir. Bu motor; tarihsel fiyat hareketleri, piyasa yönü, volatilite ve haber duyarlılığı gibi sinyalleri birlikte değerlendirerek eğitim amaçlı piyasa yorumları üretmektedir. YTD Akademi eğitim modülü ise kullanıcıların finansal okuryazarlığını artırmak üzere dersleri, içerikleri ve öğrenme ilerlemesini merkezi bir yapıda sunmaktadır.

**Anahtar Kelimeler:** Sanal Borsa, Finansal Okuryazarlık, ASP.NET Core MVC, Entity Framework Core, ML.NET, Portföy Yönetimi, Yapay Zeka, Duyarlılık Analizi

---

## ABSTRACT

This study aims to develop an educational and artificial intelligence supported virtual stock market simulator where users can experience financial market behavior without risking real capital. The system, developed under the name YTD Akademi, is implemented with C# and ASP.NET Core MVC, while Entity Framework Core is used for database operations. The application provides an integrated structure including user management, profile settings, educational content, wallet management, portfolio tracking, stock trading, pending orders, and AI-supported market sentiment analysis.

Financial accuracy is one of the main design principles of the current version. The `decimal` data type is used for money, price, cost, and profit/loss calculations instead of floating-point data types, preserving precision at the smallest currency unit. The wallet infrastructure has been extended with cash balance, margin balance, blocked amount, and instant balance update mechanisms after transactions. The portfolio module calculates weighted average cost, realized profit/loss, and current portfolio value. Critical financial operations are executed within ACID-compliant database transactions to ensure consistency in case of system failures or concurrent requests.

The project also integrates an AI analysis engine developed entirely with C# Native ML.NET, using ten years of historical BIST100 data. This engine evaluates historical price movements, market direction, volatility, and news sentiment to generate educational market interpretations. The YTD Akademi education module supports users' financial literacy by providing lessons, learning content, and progress tracking in a centralized structure.

**Keywords:** Virtual Stock Market, Financial Literacy, ASP.NET Core MVC, Entity Framework Core, ML.NET, Portfolio Management, Artificial Intelligence, Sentiment Analysis

---

## ÖNSÖZ

Bu çalışma, finansal okuryazarlığı yalnızca teorik bilgi olarak değil, deneyimlenebilir bir öğrenme süreci olarak ele alma düşüncesiyle hazırlanmıştır. Projenin geliştirme sürecinde kullanıcıların güvenli, anlaşılır ve teknik açıdan tutarlı bir simülasyon ortamında finansal kararları gözlemleyebilmesi hedeflenmiştir.

Çalışmalarım boyunca değerli bilgi ve tecrübeleriyle yol gösteren proje danışmanım Sayın Prof. Dr. Fatih BAŞÇİFTÇİ'ye teşekkürlerimi sunarım.

Atakan ARSLAN

Konya, 2026

---

## İÇİNDEKİLER

ÖZET

ABSTRACT

ÖNSÖZ

SİMGELER VE KISALTMALAR

1. GİRİŞ

2. KAYNAK ARAŞTIRMASI

3. MATERYAL VE YÖNTEM

4. SİSTEM MODÜLLERİ

5. VERİ GÜVENLİĞİ VE İŞLEM TUTARLILIĞI

6. TEST VE DOĞRULAMA YAKLAŞIMI

7. SONUÇ

KAYNAKÇA

---

## SİMGELER VE KISALTMALAR

**Simgeler**

₺: Türk Lirası

α: Risk düzeyine göre beklenen getirinin üzerinde oluşan ek getiri

β: Bir varlığın piyasa hareketlerine duyarlılığını gösteren katsayı

μ: Aritmetik ortalama

σ: Standart sapma

Σ: Toplam

**Kısaltmalar**

ACID: Atomicity, Consistency, Isolation, Durability

AI: Artificial Intelligence

API: Application Programming Interface

ASP.NET Core MVC: Model-View-Controller tabanlı web uygulama mimarisi

BIST: Borsa İstanbul

BIST100: Borsa İstanbul 100 Endeksi

CRUD: Create, Read, Update, Delete

CSS: Cascading Style Sheets

DB: Database

EF Core: Entity Framework Core

HTML: HyperText Markup Language

HTTP: HyperText Transfer Protocol

JWT: JSON Web Token

ML.NET: Microsoft Machine Learning for .NET

MVC: Model-View-Controller

ORM: Object Relational Mapping

OTP: One Time Password

P/L: Profit/Loss

SQL: Structured Query Language

UI/UX: User Interface / User Experience

YTD: Yatırım Tavsiyesi Değildir

---

# 1. GİRİŞ

Finansal piyasalara erişimin dijital platformlar aracılığıyla kolaylaşması, bireysel yatırımcı sayısında önemli bir artış meydana getirmiştir. Ancak finansal ürünlerin yapısı, fiyat hareketlerinin nedenleri, risk yönetimi, psikolojik etkiler ve portföy oluşturma kararları yeterince anlaşılmadan yapılan işlemler kullanıcılar açısından ciddi öğrenme ve sermaye kaybı riskleri doğurabilmektedir. Bu nedenle finansal piyasa kavramlarını yalnızca metinsel içeriklerle değil, uygulamalı simülasyonlarla destekleyen sistemlere ihtiyaç duyulmaktadır.

YTD Akademi Sanal Borsa Eğitim Simülatörü, bu ihtiyaca yanıt vermek üzere geliştirilmiş bir web tabanlı eğitim ve işlem simülasyonu platformudur. Uygulama, kullanıcıların sanal bakiye ile hisse alım-satım işlemleri yapmasına, portföyünü takip etmesine, bekleyen emirler oluşturmasına, piyasa haberlerinden türetilen duyarlılık sinyallerini incelemesine ve eğitim dersleri üzerinden finansal okuryazarlığını artırmasına olanak sağlar.

## 1.1. Projenin Amacı

Projenin temel amacı, kullanıcıların finansal piyasa mekaniklerini güvenli bir simülasyon ortamında deneyimleyebilecekleri, akademik ve teknik açıdan tutarlı bir eğitim platformu geliştirmektir. Bu kapsamda kullanıcıların hisse fiyat hareketlerini, portföy maliyetlerini, işlem sonrası bakiye değişimini, gerçekleşen kâr/zarar durumunu ve piyasa duyarlılığı sinyallerini uygulamalı şekilde gözlemlemesi hedeflenmiştir.

Proje aynı zamanda finansal işlemlerin yazılım tarafında nasıl güvenli biçimde modellenebileceğini göstermektedir. Para hesaplamalarında `decimal` veri tipi, veritabanı tarafında transaction yönetimi, kullanıcı ve portföy ilişkilerinde ilişkisel veri modeli, kimlik doğrulamada modern güvenlik yaklaşımları ve yapay zeka analizlerinde ML.NET tabanlı C# çözümleri kullanılmıştır.

## 1.2. Problem Tanımı

Bireysel yatırımcıların önemli bir bölümü finansal piyasalara temel kavramları öğrenmeden giriş yapmaktadır. Bu durum; yanlış risk algısı, portföy çeşitlendirme eksikliği, anlık piyasa haberlerine aşırı tepki verme, maliyet hesabını doğru yapamama ve işlem disiplinini sürdürememe gibi sorunlara yol açmaktadır. Mevcut eğitim içerikleri çoğunlukla pasif okuma veya izleme deneyimi sunarken, kullanıcıya kararlarının sonuçlarını finansal hesaplarla gösteren etkileşimli bir ortam sağlamamaktadır.

Bu proje, eğitim içeriği ile işlem simülasyonunu aynı sistemde birleştirerek bu eksikliği gidermeyi amaçlamaktadır. Kullanıcı hem dersler aracılığıyla finansal kavramları öğrenmekte hem de sanal işlem ekranları üzerinden bu kavramların portföy ve cüzdan üzerindeki etkisini deneyimlemektedir.

## 1.3. Projenin Özgün Değeri

YTD Akademi'nin özgün değeri, finansal eğitim ile güvenli işlem simülasyonunu tek bir ASP.NET Core MVC uygulaması içinde bütünleştirmesidir. Sistem yalnızca hisse alım-satımı yapılabilen basit bir simülasyon değildir; cüzdan yönetimi, kredili bakiye mantığı, bekleyen emirler, işlem geçmişi, ağırlıklı ortalama maliyet, gerçekleşen kâr/zarar, yapay zeka destekli piyasa analizi ve eğitim modülü birlikte çalışmaktadır.

Projede kullanılan finansal veri modeli, para ve fiyat hesaplamalarında `decimal` hassasiyetine dayanır. Bu tercih, finansal uygulamalarda önemli olan kuruş düzeyindeki doğruluğu korumaktadır. Ayrıca kritik alım-satım işlemleri transaction sınırları içinde yürütülerek kullanıcının bakiyesi, portföyü ve işlem geçmişi tek bir tutarlı işlem bütünü olarak güncellenir.

---

# 2. KAYNAK ARAŞTIRMASI

## 2.1. Finansal Okuryazarlık ve Simülasyon Tabanlı Öğrenme

Finansal okuryazarlık; bireyin gelir, gider, risk, getiri, yatırım aracı, portföy ve piyasa davranışı gibi konularda bilinçli karar verebilme yeterliliğini ifade eder. Finansal eğitimde simülasyon tabanlı öğrenme, kullanıcının kararlarının sonuçlarını risksiz biçimde görmesini sağladığı için önemli bir yöntemdir. Sanal işlem ortamları, kullanıcının fiyat değişimi, alım-satım zamanlaması, işlem maliyeti ve portföy değeri gibi konuları doğrudan deneyimlemesine olanak tanır.

Bu yaklaşım, YTD Akademi'nin eğitim modülü ile işlem simülasyonu arasındaki ilişkinin temelini oluşturmaktadır. Kullanıcıların ders içeriklerinden edindikleri bilgiyi işlem ekranlarında uygulayabilmesi, öğrenme sürecini ölçülebilir ve etkileşimli hale getirir.

## 2.2. Piyasa Mikro Yapısı ve Emir Yönetimi

Piyasa mikro yapısı literatürü, emir akışlarının fiyat oluşumu üzerindeki etkisini, likiditeyi ve işlem davranışlarını incelemektedir. Bir finansal varlığın fiyatı yalnızca temel değeriyle değil, alım-satım talepleri, piyasa derinliği, yatırımcı davranışları ve haber akışı gibi değişkenlerle de şekillenmektedir. Bu nedenle sanal borsa simülatörlerinde emir yönetimi yalnızca miktar ve fiyat bilgisinin kaydedilmesinden ibaret görülmemelidir.

YTD Akademi'de emir yönetimi, piyasa açıkken anlık işlem ve piyasa kapalıyken bekleyen emir mantığıyla tasarlanmıştır. Alım emirlerinde gerekli tutar bloke edilmekte, satış emirlerinde ise ilgili lotlar tekrar kullanılmayacak şekilde ayrılmaktadır. Bu yapı, kullanıcıların gerçekçi bir işlem disiplini kazanmasına katkı sağlamaktadır.

## 2.3. Yapay Zeka Destekli Finansal Analiz

Finansal piyasalarda yapay zeka uygulamaları; tarihsel fiyat serilerinden örüntü çıkarma, haber metinlerinden duyarlılık analizi yapma, volatiliteyi değerlendirme ve karar destek mekanizmaları üretme amacıyla kullanılmaktadır. YTD Akademi'de bu yaklaşım eğitim amaçlı olarak ele alınmış ve C# Native ML.NET altyapısı ile BIST100 hisselerine yönelik bir analiz motoru geliştirilmiştir.

ML.NET tabanlı yapı, uygulamanın ana C# kod tabanı içinde çalıştığı için veri akışı, modelleme ve sonuç üretimi aynı platform üzerinde yönetilebilmektedir. Böylece ek arka plan işlem servislerine ihtiyaç duyulmadan, ASP.NET Core uygulaması içinde sürdürülebilir bir yapay zeka analiz katmanı elde edilmiştir.

## 2.4. Web Uygulama Mimarisi ve Veri Tutarlılığı

Modern web tabanlı finansal simülasyon sistemlerinde kullanıcı deneyimi kadar veri tutarlılığı da kritik öneme sahiptir. Hatalı bakiye güncellemeleri, yarım kalmış işlemler, eşzamanlı isteklerin çakışması veya işlem geçmişi ile portföyün farklı değerler göstermesi kullanıcı güvenini doğrudan zedeler. Bu nedenle finansal sistemlerde ACID prensipleri, transaction yönetimi, ilişkisel bütünlük ve hassas veri tipleri temel mühendislik kararları arasında yer alır.

Bu projede ASP.NET Core MVC, Entity Framework Core ve SQL Server birlikte kullanılarak katmanlı, sürdürülebilir ve doğrulanabilir bir mimari kurulmuştur. Controller katmanı kullanıcı isteklerini yönetirken, servis katmanı iş kurallarını yürütmekte, DbContext ise veritabanı nesneleri ile uygulama modelleri arasındaki ilişkiyi sağlamaktadır.

---

# 3. MATERYAL VE YÖNTEM

## 3.1. Kullanılan Teknolojiler

Proje C# programlama dili ile geliştirilmiştir. Web uygulama çatısı olarak ASP.NET Core MVC kullanılmıştır. Bu mimari, uygulamanın veri modeli, kullanıcı arayüzü ve kontrol akışını ayrıştırarak bakım yapılabilir bir yapı sunmaktadır. Veritabanı işlemleri Entity Framework Core üzerinden yürütülmüş, ilişkisel veri saklama için SQL Server tercih edilmiştir.

Yapay zeka katmanında ML.NET kullanılmıştır. Sistem, BIST100 hisselerine ilişkin on yıllık tarihsel veri ve güncel piyasa sinyallerini analiz ederek eğitim amaçlı karar destek çıktıları üretmektedir. Kullanıcı kimlik doğrulaması, oturum yönetimi, profil işlemleri, portföy servisleri, piyasa veri servisleri ve eğitim modülü ASP.NET Core uygulaması içinde yapılandırılmıştır.

## 3.2. Genel Sistem Mimarisi

YTD Akademi, tek uygulama içinde birden fazla işlevsel modülü bir araya getiren MVC tabanlı bir web platformudur. Kullanıcı arayüzleri View katmanında sunulur; kullanıcıdan gelen istekler Controller sınıfları tarafından karşılanır; iş kuralları servis sınıfları içinde yürütülür; veritabanı erişimi ise ApplicationDbContext üzerinden sağlanır.

Sistemin ana bileşenleri şunlardır:

- Kullanıcı giriş, çıkış ve profil yönetimi
- YTD Akademi eğitim dersleri
- Cüzdan ve kredili bakiye yönetimi
- Portföy ve işlem geçmişi yönetimi
- Anlık alım-satım işlemleri
- Piyasa kapalıyken bekleyen emir yönetimi
- BIST100 tarihsel veri altyapısı
- ML.NET tabanlı yapay zeka analiz motoru
- Haber duyarlılığı ve piyasa yönü değerlendirme servisi

## 3.3. Veritabanı Tasarımı

Veritabanı tasarımında kullanıcı, profil, cüzdan, portföy, işlem geçmişi, bekleyen emir, eğitim dersleri, piyasa özeti, piyasa haberi, haber analizi, BIST100 tarihsel fiyat verisi ve yapay zeka duyarlılık çıktıları ayrı tablolar halinde modellenmiştir. Bu ayrım, sistemdeki her modülün kendi veri sorumluluğunu korumasını sağlamaktadır.

Cüzdan tablosunda kullanıcıya ait nakit bakiye tutulur. Portföy tablosunda kullanıcının sahip olduğu hisse sembolü, miktar ve ortalama maliyet bilgileri saklanır. İşlem geçmişi tablosunda her işlem için sembol, işlem tipi, miktar, fiyat, toplam tutar, tarih ve gerçekleşen kâr/zarar bilgileri bulunur. Bekleyen emir tablosunda piyasa kapalıyken alınan emirlerin tahmini fiyatı, bloke tutarı, emir durumu ve emir tarihi korunur.

Finansal alanlarda hassasiyet açıkça tanımlanmıştır. Nakit bakiye ve toplam tutar için `decimal(18,2)`, işlem fiyatı için `decimal(18,4)`, ortalama maliyet için `decimal(18,6)` kullanılması, hem kuruş hassasiyetini hem de maliyet hesaplarında yeterli duyarlılığı sağlamaktadır.

## 3.4. Yapay Zeka Analiz Motoru

Projede C# Native ML.NET ile geliştirilen yapay zeka analiz motoru, BIST100 hisseleri ve endeks hareketleri için on yıllık tarihsel veriden yararlanmaktadır. Analiz sürecinde tarihsel kapanış değerleri, günlük getiri, volatilite, hareketli ortalamalar, güncel piyasa yönü ve haber duyarlılığı birlikte değerlendirilir.

Yapay zeka katmanı, veriye dayalı olmayan yorum üretmemek üzere yeterlilik kontrolü yapar. On yıllık veri aralığında yeterli işlem günü bulunmadığında veya güncel piyasa özeti alınamadığında sistem analiz çıktısını düşük güvenle sınırlamakta ve kullanıcıya veri yetersizliği bilgisini sunmaktadır. Bu yaklaşım, eğitim amaçlı karar destek üretiminde güvenilirliği artırmaktadır.

ML.NET tabanlı analiz çıktıları yatırım tavsiyesi olarak değil, finansal okuryazarlığı geliştiren açıklayıcı sinyaller olarak tasarlanmıştır. Kullanıcı; piyasa yönü, haber etkisi, teknik görünüm ve güven skoru gibi sonuçları inceleyerek karar verme sürecinde hangi değişkenlerin etkili olabileceğini öğrenmektedir.

## 3.5. Cüzdan ve Portföy Yönetimi

Cüzdan modülü, kullanıcının sanal finansal varlığını yöneten temel bileşendir. Güncel yapıda nakit bakiye ve kredili bakiye (Margin) mantığı birlikte ele alınmıştır. Alım işlemlerinde kullanılabilir bakiye kontrol edilir, gerekli tutar işlem anında düşülür veya piyasa kapalıysa bloke edilir. Satış işlemlerinde portföyde yeterli lot bulunması zorunludur ve satıştan elde edilen tutar kullanıcının bakiyesine yansıtılır.

Portföy yönetiminde ağırlıklı ortalama maliyet formülü uygulanmaktadır. Kullanıcı aynı hisseden farklı fiyatlarla alım yaptığında yeni ortalama maliyet şu mantıkla hesaplanır:

Yeni Ortalama Maliyet = ((Eski Miktar × Eski Ortalama Maliyet) + (Yeni Miktar × İşlem Fiyatı)) / (Eski Miktar + Yeni Miktar)

Satış işlemlerinde gerçekleşen kâr/zarar, satış fiyatı ile ortalama maliyet arasındaki farkın satılan miktar ile çarpılmasıyla hesaplanır. Böylece kullanıcı yalnızca güncel portföy değerini değil, işlemler sonucunda oluşan gerçekleşmiş finansal sonucu da izleyebilir.

## 3.6. Bekleyen Emirler

Bekleyen emir sistemi, BIST işlem saatleri dışında kullanıcı emirlerinin sistemde kontrollü biçimde saklanmasını sağlar. Piyasa açıkken emirler anlık fiyat kontrolü sonrası gerçekleştirilirken, piyasa kapalı olduğunda emirler bekleyen emir tablosuna alınır.

Alım emirlerinde tahmini fiyat üzerinden gerekli tutar bloke edilir. Bu sayede kullanıcı aynı sanal bakiyeyi birden fazla bekleyen alım emri için kullanamaz. Satış emirlerinde ise satılmak istenen lotlar portföyden ayrılır ve tekrar satışa konu edilemez. Piyasa açıldığında arka plan servisi bekleyen emirleri güncel fiyatla değerlendirir. Fiyat verisi güncel ve geçerliyse emir gerçekleştirilir; bakiye, portföy ve işlem geçmişi tek bir transaction içinde güncellenir.

## 3.7. Eğitim Modülü

YTD Akademi eğitim modülü, kullanıcıların finansal okuryazarlığını artırmak amacıyla hazırlanmıştır. Bu modülde finansal piyasa kavramları, yatırım davranışı, risk yönetimi, portföy oluşturma, emir türleri ve piyasa psikolojisi gibi konular ders yapısı içinde sunulur. Kullanıcıların derslere erişimi ve ilerleme durumları sistem tarafından takip edilir.

Eğitim modülünün amacı, işlem simülasyonu ile öğrenme sürecini birbirine bağlamaktır. Kullanıcı, derslerde öğrendiği kavramları sanal işlem ekranlarında gözlemleyebilir; alım-satım kararlarının cüzdan, portföy ve kâr/zarar üzerindeki etkisini deneyimleyebilir.

## 3.8. Piyasa Duyarlılığı AI Servisi

Piyasa duyarlılığı servisi, piyasadan gelen haberleri analiz ederek olumlu, olumsuz veya nötr duyarlılık sınıflandırması üretir. Haber metinleri önem derecesi, duyarlılık skoru, düşük kalite kontrolü ve manipülatif ifade kontrolü gibi ölçütler üzerinden değerlendirilir. Elde edilen haber sinyalleri, BIST100 tarihsel veri analizi ve güncel piyasa yönü ile birleştirilerek kullanıcıya eğitim amaçlı piyasa görünümü sunulur.

Servis, güven skoru üretirken veri miktarını, haber sayısını, volatiliteyi ve sinyal gücünü dikkate alır. Böylece kullanıcı yalnızca karar etiketini değil, bu kararın ne kadar güvenilir kabul edildiğini de görebilir. Bu yaklaşım, finansal karar süreçlerinde belirsizlik kavramının anlaşılmasına katkı sağlar.

## 3.9. Kimlik Doğrulama ve Profil Yönetimi

Sistemde kullanıcı kayıt, giriş, çıkış ve profil ayarları modülleri bulunmaktadır. Kullanıcı hesapları veritabanında benzersiz e-posta kuralı ile korunur. Oturum güvenliğinde çerez tabanlı kimlik doğrulama, JWT tabanlı yetkilendirme seçenekleri ve yenileme anahtarı yapısı birlikte kullanılmaktadır. Profil modülü, kullanıcının kişisel bilgilerini, risk profilini, simülasyon bakiyesini ve işlem davranışına ilişkin özet bilgileri yönetir.

Güvenlik açısından OTP ön onay mantığı, parola saklama mekanizmaları, oturum süresi yönetimi ve yetkilendirme politikaları uygulanmaktadır. Bu yapı, eğitim amaçlı bir sistemde dahi kullanıcı verilerinin güvenli şekilde yönetilmesini sağlamaktadır.

---

# 4. SİSTEM MODÜLLERİ

## 4.1. Kullanıcı Modülü

Kullanıcı modülü, kayıt, giriş, çıkış, oturum doğrulama ve profil bilgilerinin yönetilmesinden sorumludur. Kullanıcının sisteme güvenli biçimde erişmesini sağlar ve diğer modüllerin kullanıcı kimliği üzerinden çalışmasına temel oluşturur.

## 4.2. Cüzdan Modülü

Cüzdan modülü, kullanıcıya ait nakit bakiye, kredili bakiye, bloke tutar ve işlem sonrası güncel bakiye bilgisini yönetir. Tüm parasal işlemler `decimal` veri tipiyle hesaplanır. Alım işlemlerinde bakiye azaltılır, satış işlemlerinde bakiye artırılır, bekleyen emirlerde ise ilgili tutar geçici olarak ayrılır.

## 4.3. Portföy Modülü

Portföy modülü, kullanıcının sahip olduğu hisse miktarlarını, ağırlıklı ortalama maliyetini ve anlık piyasa değerini takip eder. Satış işlemleri sonucunda gerçekleşen kâr/zarar işlem geçmişine kaydedilir. Kullanıcı, portföy ekranında nakit bakiyesini, toplam portföy değerini, maliyetini ve performansını görebilir.

## 4.4. İşlem ve Emir Modülü

İşlem modülü, kullanıcının hisse alım-satım taleplerini doğrular ve piyasa durumuna göre anlık işlem ya da bekleyen emir akışına yönlendirir. Piyasa açıkken canlı fiyat kontrolü yapılır. Fiyat verisi bayat veya geçersizse işlem reddedilir. Piyasa kapalıyken emir güvenli biçimde saklanır ve açılışta yeniden değerlendirilir.

## 4.5. YTD Akademi Modülü

YTD Akademi modülü, finansal okuryazarlık derslerini kullanıcıya sunar. Derslerin amacı, kullanıcıların işlem yapmadan önce piyasa kavramlarını, riskleri ve portföy yönetimini anlamasını sağlamaktır. Bu modül, simülasyon deneyiminin eğitim değerini artıran temel bileşendir.

## 4.6. Yapay Zeka ve Duyarlılık Modülü

Yapay zeka ve duyarlılık modülü, ML.NET tabanlı analiz motoru ile piyasa verilerini ve haber sinyallerini değerlendirir. Sistem; olumlu, olumsuz ve nötr duyarlılık sınıflandırması, teknik görünüm özeti, risk faktörleri, güven skoru ve eğitim amaçlı genel değerlendirme üretir.

---

# 5. VERİ GÜVENLİĞİ VE İŞLEM TUTARLILIĞI

Finansal simülasyon sistemlerinde kullanıcı güveni, doğru hesaplama ve tutarlı veri saklama ile doğrudan ilişkilidir. Bu nedenle projede para ve portföy işlemleri tekil güncellemeler olarak değil, transaction sınırları içinde yürütülen bütünleşik işlemler olarak ele alınmıştır.

Alım işleminde bakiye düşülür, portföy miktarı artırılır, ağırlıklı ortalama maliyet güncellenir ve işlem geçmişi oluşturulur. Satış işleminde portföy miktarı azaltılır, satış tutarı bakiyeye eklenir, gerçekleşen kâr/zarar hesaplanır ve işlem geçmişi kaydedilir. Bu adımların herhangi birinde hata oluşursa transaction geri alınır ve sistem önceki tutarlı durumuna döner.

Veritabanında kullanıcı-portföy ilişkisinde benzersiz sembol kuralı uygulanarak aynı kullanıcı için aynı hissenin birden fazla portföy satırına dağılması engellenir. Bekleyen emirlerde durum ve kullanıcı bazlı indeksler kullanılarak sorgu performansı artırılır. Kullanıcı e-postalarında benzersizlik kuralı uygulanarak hesap bütünlüğü korunur.

---

# 6. TEST VE DOĞRULAMA YAKLAŞIMI

Projenin doğrulama sürecinde öncelik finansal hesapların doğruluğuna verilmiştir. Bu nedenle alım, satış, bekleyen emir, bakiye düşme, bakiye artma, bloke tutar, ortalama maliyet ve gerçekleşen kâr/zarar senaryoları ayrı ayrı değerlendirilmelidir.

Doğrulama kapsamında ele alınan başlıca senaryolar şunlardır:

- Yetersiz bakiye ile alım yapılmasının engellenmesi
- Portföyde yeterli lot yokken satış yapılmasının engellenmesi
- Alım sonrası nakit bakiyenin doğru azalması
- Satış sonrası nakit bakiyenin doğru artması
- Aynı hisseden farklı fiyatlarla alım yapıldığında ortalama maliyetin doğru hesaplanması
- Satış sonrası gerçekleşen kâr/zararın doğru hesaplanması
- Piyasa kapalıyken alım tutarının bloke edilmesi
- Piyasa kapalıyken satış lotlarının tekrar kullanılamaması
- Piyasa açılışında bekleyen emirlerin güncel fiyatla değerlendirilmesi
- Fiyat verisi bayat olduğunda işlemin gerçekleştirilmemesi
- Yeterli tarihsel veri yoksa yapay zeka analizinin güvenli şekilde sınırlandırılması

Bu senaryolar, sistemin hem kullanıcı deneyimi hem de veri bütünlüğü açısından güvenilir çalışmasını sağlamaya yöneliktir.

---

# 7. SONUÇ

YTD Akademi Sanal Borsa Eğitim Simülatörü, finansal okuryazarlık eğitimini işlem simülasyonu ve yapay zeka destekli piyasa analiziyle birleştiren kapsamlı bir web uygulamasıdır. Proje, C# ve ASP.NET Core MVC mimarisi ile geliştirilmiş; veritabanı katmanında Entity Framework Core, yapay zeka katmanında ise ML.NET kullanılmıştır.

Güncel sürümde finansal doğruluk, veri tutarlılığı ve eğitim değeri merkeze alınmıştır. `decimal` tabanlı para hesaplamaları, kredili bakiye destekli cüzdan yapısı, ağırlıklı ortalama maliyet hesaplayan portföy modülü, gerçekleşen kâr/zarar takibi, bekleyen emirler ve ACID uyumlu transaction yönetimi sistemin temel teknik kazanımlarını oluşturmaktadır.

Yapay zeka analiz motoru, BIST100 hisselerine ilişkin on yıllık tarihsel veri ve haber duyarlılığı sinyallerini birlikte değerlendirerek kullanıcıya eğitim amaçlı piyasa görünümü sunmaktadır. YTD Akademi eğitim modülü ise bu teknik yapıyı finansal okuryazarlık hedefiyle bütünleştirir. Sonuç olarak proje, kullanıcıların finansal karar süreçlerini risksiz bir ortamda öğrenmesini sağlayan profesyonel, sürdürülebilir ve geliştirilebilir bir eğitim simülasyonu ortaya koymaktadır.

---

# KAYNAKÇA

Madhavan, A. (2000). Market microstructure: A survey. Journal of Financial Markets, 3(3), 205-258.

Kyle, A. S. (1985). Continuous auctions and insider trading. Econometrica, 53(6), 1315-1335.

Microsoft. (2026). ASP.NET Core MVC Documentation. Microsoft Learn.

Microsoft. (2026). Entity Framework Core Documentation. Microsoft Learn.

Microsoft. (2026). ML.NET Documentation. Microsoft Learn.

Borsa İstanbul. (2026). Pay Piyasası ve BIST100 Endeksi Genel Bilgilendirme Dokümanları.
