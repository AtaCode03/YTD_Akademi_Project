# 🚀 YTD Akademi - Geliştirme Yol Haritası (YAPILACAKLAR)

## 📌 Bugün Tamamlananlar (Done)
- [x] **OTP Süre Uzatımı:** Kayıt aşamasında 3 dakikalık sürenin dolması durumunda verilerin silinmesi sorunu 30 dakikalık cache ile çözüldü.
- [x] **Başlangıç Bakiyesi:** Yeni hesaplar artık 0 yerine **25.000 TL** bakiye ile açılıyor.
- [x] **Akademi Altyapısı (DB):** `EgitimDersleri` ve `KullaniciDersTamamlama` tabloları SQL üzerinden kuruldu.
- [x] **Dev Müfredat Entegrasyonu:** 4 modüllük (36 Ders) konu başlıkları ve sıralamaları veritabanına işlendi.
- [x] **Ödül Sistemi:** Modülün son dersini bitiren kullanıcıya otomatik **+10.000 TL** bakiye ekleyen logic `TrainingController`'a eklendi.
- [x] **Premium Tasarım (Stock Academy):** Bento Grid, Timeline ve modern Sidebar içeren ders sayfası (`Lesson.cshtml`) yayına alındı.
- [x] **Dashboard Entegrasyonu:** Dashboard üzerinden en son kalınan derse dinamik yönlendirme ve modül listesi eklendi.

---

- [x] **Dinamik Sidebar İlerlemesi:** Sidebar'daki "Mastery" değerinin kullanıcının bitirdiği ders sayısına oranlanması.
- [x] **Eğitim Tamamlama Efektleri:** Bir ders bittiğinde ekranda beliren animasyonlar ve bakiye artış bildirimleri.

## 🏆 Oyunlaştırma & İleri Özellikler (Phase: Gamification Plus)
- [ ] **Modül Quizi:** Her modülün sonunda, ödülü almadan önce geçilmesi gereken 5 soruluk testlerin eklenmesi.
- [ ] **Sertifika Sistemi:** 36 dersin tamamını bitiren kullanıcılara dijital "YTD Akademi Finans Uzmanı" sertifikası üretilmesi.

## 📊 Terminal & Simülasyon (Phase: Trading Frontier)
- [ ] **Canlı Halka Arz:** Dashboard'daki statik halka arz widget'ının dinamik hale getirilmesi.
- [ ] **Hisse Düellosu:** Yapay zeka tahminlerini gösteren karşılaştırma ekranının veritabanı ile bağlanması.
- [ ] **Portföy Görünümü:** Kullanıcının sahip olduğu varlıkları ve kar/zarar durumunu dashboard'da canlı izlemesi.

şuna benze rolacak 
-- ==========================================
-- MODÜL 3: Temel Analiz (10 Ders) - HTML İçerik Güncellemeleri
-- ==========================================

-- Ders 1: Temel Analize Giriş
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">troubleshoot</span>
            </span>
            Temel Analize Giriş
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Bir hisseyi alırken aslında bir şirkete ortak olursunuz. Şirketin içsel değerini bulmak için yukarıdan aşağıya (Makro) ve aşağıdan yukarıya (Mikro) analiz yaklaşımlarını öğrenin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">public</span>
                <h3 class="font-bold mb-2">Yukarıdan Aşağıya Analiz</h3>
                <p class="text-xs text-on-surface-variant">Önce dünya ve ülke ekonomisi, sonra sektör, en son şirket seçimi.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">zoom_in</span>
                <h3 class="font-bold mb-2">Aşağıdan Yukarıya Analiz</h3>
                <p class="text-xs text-on-surface-variant">Doğrudan ucuz veya kaliteli şirketi bulup makro şartlara uydurma.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">diamond</span>
                <h3 class="font-bold mb-2">İçsel Değer (Intrinsic Value)</h3>
                <p class="text-xs text-on-surface-variant">Fiyatın piyasada ne olduğu değil, şirketin gerçekte ne kadar ettiği.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 3 AND DersNo = 1;

-- Ders 2: Makroekonomi ve Sektör Analizi
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">language</span>
            </span>
            Makroekonomi ve Sektör Analizi
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Ekonomik göstergeler borsayı nasıl etkiler? Faiz oranları, enflasyon ve GSYH büyümesi gibi makro verileri okuyarak doğru sektörü seçin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">percent</span>
                <h3 class="font-bold mb-2">Faiz ve Enflasyon Etkisi</h3>
                <p class="text-xs text-on-surface-variant">Merkez bankası kararlarının hisse senedi piyasasına doğrudan etkisi.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">domain</span>
                <h3 class="font-bold mb-2">Sektör Döngüleri</h3>
                <p class="text-xs text-on-surface-variant">Ekonomik daralma veya büyüme evrelerinde hangi sektörlerin öne çıktığı.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">account_balance</span>
                <h3 class="font-bold mb-2">Büyüme (GSYH) Verileri</h3>
                <p class="text-xs text-on-surface-variant">Ülkenin genel üretim hacminin şirket karlılıklarına yansıması.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 3 AND DersNo = 2;

-- Ders 3: Finansal Tablolara Giriş
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">receipt_long</span>
            </span>
            Finansal Tablolara Giriş
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Şirketlerin röntgenini çekmeye başlıyoruz. Bilanço, Gelir Tablosu ve Nakit Akış Tablosunun birbirleriyle olan bağlantısını ve ne işe yaradıklarını genel hatlarıyla kavrayın.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">account_balance_wallet</span>
                <h3 class="font-bold mb-2">Bilanço (Fotoğraf)</h3>
                <p class="text-xs text-on-surface-variant">Şirketin belirli bir andaki varlıklarını ve borçlarını gösteren tablo.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">trending_up</span>
                <h3 class="font-bold mb-2">Gelir Tablosu (Video)</h3>
                <p class="text-xs text-on-surface-variant">Belirli bir dönem içindeki satış, maliyet ve kar-zarar durumu.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">payments</span>
                <h3 class="font-bold mb-2">Nakit Akış (Gerçeklik)</h3>
                <p class="text-xs text-on-surface-variant">Kasaya gerçekten giren ve çıkan paranın izlendiği en şeffaf tablo.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 3 AND DersNo = 3;

-- Ders 4: Gelir Tablosu Analizi
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">point_of_sale</span>
            </span>
            Gelir Tablosu Analizi
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Şirket para kazanıyor mu? Satışlardan başlayıp, maliyetleri düşerek net kâra ulaşan yolculuğu ve FAVÖK (EBITDA) gibi kritik metrikleri nasıl yorumlayacağınızı öğrenin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">shopping_cart</span>
                <h3 class="font-bold mb-2">Satışlar ve Brüt Kar</h3>
                <p class="text-xs text-on-surface-variant">Şirketin ana işinden ettiği ciro ve doğrudan maliyetlerin düşülmesi.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">insert_chart</span>
                <h3 class="font-bold mb-2">FAVÖK (EBITDA)</h3>
                <p class="text-xs text-on-surface-variant">Faiz, Amortisman ve Vergi öncesi operasyonel karlılığın altın kuralı.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">price_check</span>
                <h3 class="font-bold mb-2">Net Kar</h3>
                <p class="text-xs text-on-surface-variant">Tüm giderler ve vergiler ödendikten sonra şirketin kasasında kalan son tutar.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 3 AND DersNo = 4;

-- Ders 5: Bilanço Analizi
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">balance</span>
            </span>
            Bilanço Analizi
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Şirketin sahip oldukları (Varlıklar) ve borçlu oldukları (Yükümlülükler) arasındaki dengeyi kurun. Özkaynak büyümesinin neden en önemli metrik olduğunu keşfedin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">inventory</span>
                <h3 class="font-bold mb-2">Dönen ve Duran Varlıklar</h3>
                <p class="text-xs text-on-surface-variant">Nakit ve stoklar ile fabrika ve gayrimenkul gibi uzun vadeli varlıklar.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">credit_card_off</span>
                <h3 class="font-bold mb-2">Yükümlülükler (Borçlar)</h3>
                <p class="text-xs text-on-surface-variant">1 yıldan kısa ve 1 yıldan uzun süreli ödenmesi gereken borç yapısı.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">savings</span>
                <h3 class="font-bold mb-2">Özkaynaklar</h3>
                <p class="text-xs text-on-surface-variant">Varlıklardan borçlar çıkarıldığında hissedarlara ait olan net servet.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 3 AND DersNo = 5;

-- Ders 6: Nakit Akış Tablosu
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">water_drop</span>
            </span>
            Nakit Akış Tablosu
        </h2>
        <p class="text-on-surface-variant leading-relaxed">"Kar bir rüyadır, nakit ise gerçektir." Muhasebe hilelerinin işlemediği tek tablo olan nakit akışını analiz ederek şirketin kriz anlarında nasıl ayakta kalacağını ölçün.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">work</span>
                <h3 class="font-bold mb-2">İşletme Faaliyetleri</h3>
                <p class="text-xs text-on-surface-variant">Ana faaliyetlerinden (örneğin ürün satışından) yaratılan sıcak para.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">factory</span>
                <h3 class="font-bold mb-2">Yatırım Faaliyetleri</h3>
                <p class="text-xs text-on-surface-variant">Yeni fabrika almak veya eldeki arsayı satmak gibi varlık yatırımları.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">credit_score</span>
                <h3 class="font-bold mb-2">Finansman Faaliyetleri</h3>
                <p class="text-xs text-on-surface-variant">Kredi kullanımı, borç ödeme ve hissedarlara temettü dağıtımı.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 3 AND DersNo = 6;

-- Ders 7: Karlılık ve Marj Rasyoları
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">trending_up</span>
            </span>
            Karlılık ve Marj Rasyoları
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Sadece çok satmak yetmez, kârlı satmak gerekir. Şirketin elindeki sermayeyi ne kadar verimli kullanarak kâr ürettiğini ölçen rasyolar.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">monetization_on</span>
                <h3 class="font-bold mb-2">ROE (Özkaynak Karlılığı)</h3>
                <p class="text-xs text-on-surface-variant">Hissedarların koyduğu her 1 TL için şirketin ne kadar kar ürettiği.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">business_center</span>
                <h3 class="font-bold mb-2">ROA (Aktif Karlılığı)</h3>
                <p class="text-xs text-on-surface-variant">Şirketin sahip olduğu toplam varlıklarla kar elde etme verimliliği.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">percent</span>
                <h3 class="font-bold mb-2">Kar Marjları</h3>
                <p class="text-xs text-on-surface-variant">Brüt, Esas Faaliyet ve Net Kar marjlarının yıllar içindeki gelişimi.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 3 AND DersNo = 7;

-- Ders 8: Likidite, Borçluluk ve Verimlilik Rasyoları
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">health_and_safety</span>
            </span>
            Likidite ve Borçluluk Rasyoları
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Şirket iflas riskine ne kadar uzak? Kısa vadeli borç ödeme kapasitesini (likidite) ve uzun vadeli borç yönetimini ölçerek riskli şirketlerden uzak durun.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">waves</span>
                <h3 class="font-bold mb-2">Cari Oran</h3>
                <p class="text-xs text-on-surface-variant">Dönen varlıkların, kısa vadeli borçları ne ölçüde karşılayabildiği (İdeal > 1.5).</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">water</span>
                <h3 class="font-bold mb-2">Asit Test (Likidite) Oranı</h3>
                <p class="text-xs text-on-surface-variant">Stoklar hesaba katılmadan, sadece hazır nakitle borç ödeme gücü.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">money_off</span>
                <h3 class="font-bold mb-2">Kaldıraç Oranları</h3>
                <p class="text-xs text-on-surface-variant">Şirketin toplam varlıklarının yüzde kaçının borçla finanse edildiği.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 3 AND DersNo = 8;

-- Ders 9: Piyasa Çarpanları
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">calculate</span>
            </span>
            Piyasa Çarpanları (Değerleme Rasyoları)
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Bir hisse ucuz mu yoksa pahalı mı? Rakipleriyle veya sektör ortalamasıyla kıyaslama yapmak için en çok kullanılan değerleme metriklerini (çarpanları) öğrenin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">shopping_basket</span>
                <h3 class="font-bold mb-2">F/K (Fiyat/Kazanç)</h3>
                <p class="text-xs text-on-surface-variant">Yatırımınızın, şirketin mevcut karı ile kendini kaç yılda amorti edeceği.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">book</span>
                <h3 class="font-bold mb-2">PD/DD</h3>
                <p class="text-xs text-on-surface-variant">Şirketin piyasa değerinin, muhasebesel defter değerine (özkaynağına) oranı.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">assessment</span>
                <h3 class="font-bold mb-2">FD/FAVÖK</h3>
                <p class="text-xs text-on-surface-variant">Firma Değerinin, operasyonel kara oranı. Küresel yatırımcıların gözdesi.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 3 AND DersNo = 9;

-- Ders 10: Şirket Değerleme Metotlarına Giriş
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">attach_money</span>
            </span>
            Şirket Değerleme Metotlarına Giriş
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Profesyoneller bir şirkete nasıl değer biçer? Gelecekteki kazançları bugüne indirgeyerek (DCF) şirketin "Adil Değerini" hesaplama mantığını kavrayın.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">fast_forward</span>
                <h3 class="font-bold mb-2">Geleceği Öngörmek</h3>
                <p class="text-xs text-on-surface-variant">Şirketin 5-10 yıl boyunca üreteceği Serbest Nakit Akışını tahmin etme.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">south_west</span>
                <h3 class="font-bold mb-2">İndirgenmiş Nakit (DCF)</h3>
                <p class="text-xs text-on-surface-variant">Gelecekteki o paranın bugünkü değere bir iskonto oranı ile çekilmesi.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">gavel</span>
                <h3 class="font-bold mb-2">Güvenlik Marjı</h3>
                <p class="text-xs text-on-surface-variant">Bulunan adil değer ile mevcut piyasa fiyatı arasındaki avantajlı farkı gözetme.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 3 AND DersNo = 10;

-- ==========================================
-- MODÜL 4: Risk Yönetimi (6 Ders) - HTML İçerik Güncellemeleri
-- ==========================================

-- Ders 1: Risk ve Getiri Kavramı
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">security</span>
            </span>
            Risk ve Getiri Kavramı
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Borsada ilk kural para kazanmak değil, parayı kaybetmemektir (Sermaye Koruma). Yatırımcı profilinizi belirleyerek ne kadar risk alabileceğinizi hesaplayın.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">fingerprint</span>
                <h3 class="font-bold mb-2">Yatırımcı Profili</h3>
                <p class="text-xs text-on-surface-variant">Muhafazakar, dengeli veya agresif: Hangi risk profiline aitsiniz?</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">shield</span>
                <h3 class="font-bold mb-2">Sermaye Koruma</h3>
                <p class="text-xs text-on-surface-variant">Ana parayı korumanın, yüksek getiri kovalamaktan neden daha önemli olduğu.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">swap_calls</span>
                <h3 class="font-bold mb-2">Risk/Ödül Oranı</h3>
                <p class="text-xs text-on-surface-variant">Göze alınan 1 birim zarara karşılık en az 2-3 birim kar hedefleme mantığı.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 4 AND DersNo = 1;

-- Ders 2: Pozisyon Büyüklüğü Ayarlama
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">pie_chart</span>
            </span>
            Pozisyon Büyüklüğü Ayarlama
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Bir hisseye ne kadarlık bakiye ile girmeliyiz? Tek bir işlem yüzünden tüm kasanızı kaybetmemek için matematiksel pozisyon büyüklüğü stratejilerini öğrenin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">rule</span>
                <h3 class="font-bold mb-2">%1 - %2 Kuralı</h3>
                <p class="text-xs text-on-surface-variant">Tek bir işlem stop olursa toplam kasanın en fazla %1 veya %2''sini kaybetme prensibi.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">calculate</span>
                <h3 class="font-bold mb-2">Lot Hesaplama</h3>
                <p class="text-xs text-on-surface-variant">Stop mesafesine göre alınacak doğru hisse senedi adetini (lot) belirleme.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">scale</span>
                <h3 class="font-bold mb-2">Piramitleme</h3>
                <p class="text-xs text-on-surface-variant">İşlem kara geçtikçe güvenli noktalardan pozisyon büyüklüğünü artırma stratejisi.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 4 AND DersNo = 2;

-- Ders 3: Stop-Loss ve Take-Profit Stratejileri
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">do_not_disturb_on</span>
            </span>
            Stop-Loss ve Take-Profit Stratejileri
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Zarar eden hisseyle evlenilmez! Zararı nerede keseceğinize (Stop-loss) ve kazancı nerede cebe indireceğinize (Take-profit) duygusal değil, teknik olarak karar verin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">gpp_bad</span>
                <h3 class="font-bold mb-2">Zarar Kes (Stop-Loss)</h3>
                <p class="text-xs text-on-surface-variant">Teknik destek kırılımlarının hemen altına yerleştirilen hayati sigorta.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">outbound</span>
                <h3 class="font-bold mb-2">İzleyen Stop (Trailing Stop)</h3>
                <p class="text-xs text-on-surface-variant">Fiyat yükseldikçe stop seviyesini yukarı taşıyarak kârı garantiye alma.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">task_alt</span>
                <h3 class="font-bold mb-2">Kar Al (Take-Profit)</h3>
                <p class="text-xs text-on-surface-variant">Direnç bölgelerinde pozisyonun bir kısmını veya tamamını kapatıp nakte geçme.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 4 AND DersNo = 3;

-- Ders 4: Portföy Çeşitlendirmesi
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">category</span>
            </span>
            Portföy Çeşitlendirmesi (Diversification)
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Tüm yumurtaları aynı sepete koymayın! Farklı varlık sınıflarına, sektörlere ve coğrafyalara yatırım yaparak riski nasıl dağıtacağınızı öğrenin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">view_comfy</span>
                <h3 class="font-bold mb-2">Varlık Dağılımı</h3>
                <p class="text-xs text-on-surface-variant">Sadece hisse değil; altın, tahvil veya döviz gibi farklı araçlarla sepet yapma.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">domain</span>
                <h3 class="font-bold mb-2">Sektörel Dağılım</h3>
                <p class="text-xs text-on-surface-variant">Hem teknoloji, hem gıda, hem enerji sektörlerinden şirketler barındırma.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">public</span>
                <h3 class="font-bold mb-2">Coğrafi Çeşitlendirme</h3>
                <p class="text-xs text-on-surface-variant">Yerel piyasa risklerine karşı ABD veya Avrupa fonlarına portföyde yer verme.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 4 AND DersNo = 4;

-- Ders 5: Korelasyon ve Hedging (Riskten Korunma)
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">compare_arrows</span>
            </span>
            Korelasyon ve Hedging (Riskten Korunma)
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Piyasa çökerken bile portföyünüzü koruyabilirsiniz. Zıt hareket eden varlıkları (korelasyon) bulmayı ve portföyü düşüşlere karşı sigortalamayı (hedging) kavrayın.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">mediation</span>
                <h3 class="font-bold mb-2">Korelasyon Analizi</h3>
                <p class="text-xs text-on-surface-variant">Biri düşerken diğeri yükselen (negatif korelasyon) yatırım araçlarını eşleştirme.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">admin_panel_settings</span>
                <h3 class="font-bold mb-2">Hedging (Sigortalama) Mantığı</h3>
                <p class="text-xs text-on-surface-variant">Spot piyasada uzun, vadeli piyasada kısa pozisyon açarak riski sıfırlama.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">contract</span>
                <h3 class="font-bold mb-2">VİOP ve Opsiyonlar</h3>
                <p class="text-xs text-on-surface-variant">Düşüş yönlü işlem açabileceğiniz türev piyasa araçlarının korunma amaçlı kullanımı.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 4 AND DersNo = 5;

-- Ders 6: Yatırım Psikolojisi
UPDATE EgitimDersleri 
SET Icerik = '
<div class="grid grid-cols-1 md:grid-cols-12 gap-8">
    <div class="md:col-span-5 bg-primary-container p-8 rounded-2xl relative overflow-hidden group">
        <h2 class="font-headline text-2xl font-bold mb-6 flex items-center gap-3">
            <span class="w-8 h-8 rounded bg-secondary/20 flex items-center justify-center text-secondary">
                <span class="material-symbols-outlined text-sm">psychology</span>
            </span>
            Yatırım Psikolojisi (Trading Psychology)
        </h2>
        <p class="text-on-surface-variant leading-relaxed">Borsadaki en büyük düşmanınız ekran değil, kendi zihninizdir! Korku, açgözlülük, FOMO gibi duygusal tuzakları aşarak çelik gibi bir disiplin inşa edin.</p>
    </div>
    
    <div class="md:col-span-12 mt-8">
        <div class="grid grid-cols-1 md:grid-cols-3 gap-6">
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">run_circle</span>
                <h3 class="font-bold mb-2">FOMO Tuzakları</h3>
                <p class="text-xs text-on-surface-variant">Fırsatı kaçırma korkusuyla (Fear Of Missing Out) zirveden hisse almanın tehlikeleri.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">mood_bad</span>
                <h3 class="font-bold mb-2">Panik ve Açgözlülük</h3>
                <p class="text-xs text-on-surface-variant">Düşüşlerde korkup dipte satmak veya yükselişlerde kar almayı unutmak.</p>
            </div>
            <div class="glass-card p-8 rounded-xl border border-outline-variant/10 text-center">
                <span class="material-symbols-outlined text-4xl text-secondary mb-4">self_improvement</span>
                <h3 class="font-bold mb-2">İşlem Disiplini</h3>
                <p class="text-xs text-on-surface-variant">Duygularla değil, oluşturduğunuz strateji planına sadık kalarak mekanik robot gibi hareket etmek.</p>
            </div>
        </div>
    </div>
</div>
'
WHERE ModulNo = 4 AND DersNo = 6;
