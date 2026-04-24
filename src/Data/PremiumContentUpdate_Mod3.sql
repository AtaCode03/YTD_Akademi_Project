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
